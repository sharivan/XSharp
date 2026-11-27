"""Build consecutive native navigation goldens; keep CPU state separate from video."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import runpy


def build(root):
    metadata = json.loads((root / 'manifest.json').read_text())
    if not metadata['accurateVideoRequested']:
        raise ValueError('Consecutive menu goldens require accurate native video')
    game = metadata['game']
    x1, x3 = game == 'X1', game == 'X3'
    def checked(name):
        data = (root / name).read_bytes()
        if hashlib.sha256(data).hexdigest().upper() != metadata['files'][name]:
            raise ValueError('Capture checksum mismatch: ' + name)
        return data
    memory = checked('opened-WRAM.bin')
    weapon, tank, count = (0x1F88,0x1F83,8) if x1 else (0x1FBC,0x1FB7,9) if x3 else (0x1FBB,0x1FB6,10)
    initial = dict(Health=memory[0xBCF if x1 else 0x9FF]&127,
        HealthCapacity=memory[0x1F9A if x1 else 0x1FD2 if x3 else 0x1FD1],
        Lives=memory[0x1F80 if x1 else 0x1FB4 if x3 else 0x1FB3],
        ArmorMask=memory[0x1F99 if x1 else 0x1FD1 if x3 else 0x1FD0]&15,
        Cursor=memory[0x1ED2] if x1 else memory[0x1EE2]//2, PreviewWeapon=0,
        WeaponEnergy=[memory[weapon+i*2]&31 if memory[weapon+i*2]&64 else -1 for i in range(count)],
        TankEnergy=[memory[tank+i]&15 if memory[tank+i]&128 else -1 for i in range(4)])
    if x1: initial['NativeTankBytes'] = list(memory[tank:tank+4])
    elif x3: initial['RideArmorMask'] = memory[0x1FD7]&15
    else: initial['ZeroPartsMask'] = sum(1<<i for i in range(3) if memory[0x1FD6+i]&128)
    if initial['Cursor'] != 0: raise ValueError('Navigation reference must start at the buster')
    trace = root / 'navigation-video.csv'
    trace_hash = hashlib.sha256(trace.read_bytes()).hexdigest().upper()
    if trace_hash != metadata['traces'][trace.name]: raise ValueError('Input trace checksum mismatch')
    read_png = runpy.run_path(str(Path(__file__).resolve().parents[1]/'Compare-NativeSpritePixels.py'))['read_png']
    def images(trace, prefix):
        frames=[]
        if hashlib.sha256(trace.read_bytes()).hexdigest().upper()!=metadata['traces'][trace.name]:
            raise ValueError('Input trace checksum mismatch')
        for row in csv.DictReader(trace.read_text().splitlines()):
            index = int(row['index']); label = f'{prefix}-{index:02d}'
            checked(label+'-WRAM.bin')
            width,height,pixels = read_png(root/(label+'.png'))
            if (width,height)!=(256,224): raise ValueError('Expected native video geometry')
            bgra = bytes(channel for r,g,b,a in pixels for channel in (b,g,r,a))
            frames.append(dict(Index=index,Pressed=int(row['pressed']),CpuCursor=int(row['cursor']),
                ExpectedBgraSha256=hashlib.sha256(bgra).hexdigest().upper(),
                OriginalPngSha256=hashlib.sha256((root/(label+'.png')).read_bytes()).hexdigest().upper()))
        return frames
    frames=images(trace,'navigation-video')
    if [row['Index'] for row in frames] != list(range(1,16)): raise ValueError('Missing consecutive frames')
    result=dict(Schema=1,Game=game,RomSha1=metadata['romSha1'],CaptureScriptSha256=metadata['scriptSha256'],
        InputTraceSha256=trace_hash,Scope='Five native directional inputs and fifteen consecutive NMI frames, full controlled inventory; no stage traversal.',
        InitialView=initial,Frames=frames)
    if (root/'navigation-close.csv').exists():
        result['ClosingFrames']=images(root/'navigation-close.csv','navigation-close')
        result['ClosingInputTraceSha256']=metadata['traces']['navigation-close.csv']
        if len(result['ClosingFrames'])!=6: raise ValueError('Missing immediate-close frames')
    return result


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--capture',type=Path,required=True)
    parser.add_argument('--output',type=Path,required=True)
    args=parser.parse_args()
    result=build(args.capture)
    args.output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
    print(result['Game'], 'consecutive navigation frames:',len(result['Frames']))
