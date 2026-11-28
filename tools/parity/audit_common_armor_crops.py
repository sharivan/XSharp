"""Audit common player/armor atlas cells by connected-pixel ownership.

This is a packing audit, not proof of original-game art/palette equivalence.
Components are assigned by greatest overlap with registered pose rectangles;
unregistered blue poses are retained as exclusion owners. Never silently split
an arm/boot at a rectangle edge to remove a neighboring frame.
"""
import argparse
import ast
from collections import Counter, defaultdict
import hashlib
import json
from pathlib import Path
import re
import runpy

ROOT=Path(__file__).resolve().parents[2]


def integer_expression(text):
    node=ast.parse(text.strip(),mode="eval").body
    def value(n):
        if isinstance(n,ast.Constant)and type(n.value)is int:return n.value
        if isinstance(n,ast.UnaryOp)and isinstance(n.op,ast.USub):return -value(n.operand)
        if isinstance(n,ast.BinOp)and isinstance(n.op,(ast.Add,ast.Sub,ast.Mult)):
            a,b=value(n.left),value(n.right)
            return a+b if isinstance(n.op,ast.Add)else a-b if isinstance(n.op,ast.Sub)else a*b
        raise ValueError("Nonconstant player frame registration requires review")
    return value(node)


def generate():
    atlas=ROOT/"XSharp/Assets/Sprites/X/X.png"
    reader=runpy.run_path(str(ROOT/"tools/Compare-NativeSpritePixels.py"))["read_png"]
    width,height,pixels=reader(atlas)
    source=(ROOT/"XSharp/Engine/Entities/Player.cs").read_text(encoding="utf-8")
    source=source.split('sequence = spriteSheet.AddFrameSquence("DyingExplosion")')[0]
    poses=sorted(set(tuple(integer_expression(a)for a in m.group(1).split(',')[2:6])
        for m in re.finditer(r"sequence.AddFrame\(([^)]+)\)",source)))
    poses=[b for b in poses if b[0]<473 and b[1]+b[3]<369]
    palette=set(tuple(map(int,m.groups()))for m in re.finditer(r"new Color\((\d+), (\d+), (\d+), 255\)",source))
    if len(poses)!=79 or (width,height)!=(1420,3294):
        raise ValueError("Player registration/atlas layout changed; review the ownership inventory")

    def components(ox,oy):
        points={(x,y)for y in range(369)for x in range(473)
                if tuple(pixels[(y+oy)*width+x+ox][:3])in palette}
        result=[]
        while points:
            queue=[points.pop()]
            for x,y in queue:
                for dx,dy in ((-1,-1),(-1,0),(-1,1),(0,-1),(0,1),(1,-1),(1,0),(1,1)):
                    p=(x+dx,y+dy)
                    if p in points:points.remove(p);queue.append(p)
            result.append(queue)
        return sorted(result,key=lambda c:min((y,x)for x,y in c))

    def owners_map(boxes):
        lookup=defaultdict(list)
        for i,(x,y,w,h)in enumerate(boxes):
            for yy in range(y,y+h):
                for xx in range(x,x+w):lookup[(xx,yy)].append(i)
        return lookup

    def votes(component,lookup):
        return Counter(i for p in component for i in lookup.get(p,()))

    lookup=owners_map(poses);unknown=[]
    for component in components(0,0):
        if max(votes(component,lookup).values(),default=0)<len(component)/2:
            xs,ys=zip(*component);unknown.append((min(xs),min(ys),max(xs)-min(xs)+1,max(ys)-min(ys)+1))
    owners=poses+unknown;lookup=owners_map(owners);entries=[];ambiguous=[];counts=defaultdict(list)
    for family,ox in enumerate((0,473,947)):
        for layer in range(1,5):
            assigned=defaultdict(list)
            for component in components(ox,layer*369):
                score=votes(component,lookup)
                if not score:continue
                ranked=sorted(score,key=lambda i:(-score[i],i));owner=ranked[0]
                if len(ranked)>1 and score[ranked[1]]==score[owner]:
                    ambiguous.append([family,layer,owner,ranked[1],score[owner]])
                assigned[owner]+=component
            for i,box in enumerate(poses):
                points=assigned[i]
                if points:
                    xs,ys=zip(*points);crop=(min(xs),min(ys),max(xs)-min(xs)+1,max(ys)-min(ys)+1)
                else:
                    # Empty armor parts still need a nonzero texture rectangle.
                    # Select a transparent source texel without changing the pivot.
                    x,y,w,h=box
                    blank=next(((xx,yy)for yy in range(y,y+h)for xx in range(x,x+w)
                        if tuple(pixels[(yy+layer*369)*width+xx+ox][:3])not in palette),None)
                    if blank is None:raise ValueError("Missing transparent texel for an empty layer")
                    crop=(*blank,1,1)
                x,y,w,h=crop
                foreign=[p for j,group in assigned.items()if j!=i for p in group if x<=p[0]<x+w and y<=p[1]<y+h]
                if foreign:raise ValueError(f"Interleaved components require an explicit mask: {family}/{layer}/{box}")
                entries.append(dict(family=family,layer=layer,source=box,crop=crop,opaquePixels=len(points)))
                counts[box]+=list(crop)
    if ambiguous:raise ValueError(f"Ambiguous component owners require manual review: {ambiguous}")
    code=["// Generated by tools/parity/audit_common_armor_crops.py; packing ownership only.",
        "using System.Collections.Generic;","using XSharp.Engine.Content;","using XSharp.Engine.Games;",
        "using XSharp.Math.Fixed.Geometry;","namespace XSharp.Engine.Players;",
        "internal static class CommonArmorCrops","{",
        "    private static readonly Dictionary<(int,int,int,int), int[]> crops = new()","    {"]
    for box in poses:code.append("        [("+",".join(map(str,box))+")] = ["+",".join(map(str,counts[box]))+"],")
    code += ["    };", "    internal static bool TryGet(Box source, ArmorParts part, OriginalGame game, out Box result)",
        "    {", "        result=default;", "        if(!crops.TryGetValue((source.Left.Floor(),source.Top.Floor(),source.Width.Floor(),source.Height.Floor()),out var values))return false;",
        "        int layer=part switch {ArmorParts.Helmet=>0,ArmorParts.Arms=>1,ArmorParts.Legs=>2,ArmorParts.Body=>3,_=>-1};",
        "        if(layer<0)return false;", "        int index=(int)game*16+layer*4;",
        "        result=new Box(values[index],values[index+1],values[index+2],values[index+3]);return true;", "    }","}",""]
    receipt=dict(schema=1,atlasSha256=hashlib.sha256(atlas.read_bytes()).hexdigest().upper(),
        method="8-connected palette-visible components; registered pose overlap ownership, unregistered blue pose exclusion, no interleaved foreign pixels. Source pivot is unchanged.",
        scope="79 used common poses, including arithmetic registrations, three families and four parts (948 crops). Special poses and original-game art/palette parity require separate review.",
        excludedBluePoses=unknown,entries=entries)
    return "\n".join(code),json.dumps(receipt,indent=2)+"\n"


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("--check",action="store_true");args=p.parse_args()
    code,receipt=generate()
    for path,content in [(ROOT/"XSharp/Engine/Players/CommonArmorCrops.g.cs",code),
                         (ROOT/"docs/parity/common-armor-crops.json",receipt)]:
        if args.check:
            if path.read_text(encoding="utf-8")!=content:raise ValueError(f"Stale crop audit: {path}")
        else:path.write_text(content,encoding="utf-8")
    print("Verified"if args.check else"Generated","948 common armor crops")


if __name__=="__main__":main()
