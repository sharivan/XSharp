using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<string,SpriteSheet.Frame> weaponHudIcons = new(StringComparer.Ordinal);
    internal SpriteSheet.Frame WeaponHudIcon(SpecialWeaponDefinition weapon)=>weapon==null?null:weaponHudIcons.GetValueOrDefault(weapon.Id);
    private void PrecacheWeaponHudIcons()
    {
        weaponHudIcons.Clear();
        foreach(var group in specialWeapons.Values.Select(w=>w.Definition).Where(w=>w.SourceGame.HasValue).GroupBy(w=>w.SourceGame.Value))
        {
            string stem=$"HUD/{group.Key}/WeaponIcons";
            if(!AssetExistsForPrecache(stem+".json"))continue;
            using var input=OpenAssetForPrecache(stem+".json");
            var atlas=JsonSerializer.Deserialize<WeaponHudIconAtlas>(input,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})
                ?? throw new InvalidDataException("Missing native weapon HUD icon manifest.");
            atlas.Validate(group.Key.ToString());
            string name="Weapon HUD "+group.Key;
            var sheet=GetSpriteSheetByName(name);
            if(sheet==null)
            {
                sheet=CreateSpriteSheet(name,true,true);
                sheet.CurrentTexture=CreateImageTextureFromAsset(stem+".png");
                try
                {
                    foreach(var icon in atlas.Icons)
                    {
                        if(icon.X+icon.Width>sheet.CurrentTexture.Width || icon.Y+icon.Height>sheet.CurrentTexture.Height)
                            throw new InvalidDataException("Weapon HUD icon leaves its atlas.");
                        // The legacy14-pixel meter puts its12x11 letter at(1,6).
                        // A16x16 native symbol is centered over that bottom cap.
                        sheet.AddFrame(new Box(icon.X+2,icon.Y+2,icon.X,icon.Y,icon.Width,icon.Height),Box.EMPTY_BOX);
                    }
                }
                finally { sheet.ReleaseCurrentTexture(); }
            }
            foreach(var weapon in group)
            {
                int index=Array.FindIndex(atlas.Icons,icon=>icon.Weapon==weapon.Id);
                if(index>=0)weaponHudIcons[weapon.Id]=sheet.GetFrame(index);
            }
        }
        foreach(var weapon in specialWeapons.Values.Select(w=>w.Definition).Where(w=>w.HudIconAsset!=null))
        {
            string name="Weapon HUD custom "+weapon.HudIconAsset;
            var sheet=GetSpriteSheetByName(name);
            if(sheet==null)
            {
                sheet=CreateSpriteSheet(name,true,true);sheet.CurrentTexture=CreateImageTextureFromAsset(weapon.HudIconAsset);
                try
                {
                    int width=sheet.CurrentTexture.Width,height=sheet.CurrentTexture.Height;
                    if(width is <1 or >64 || height is <1 or >64)throw new InvalidDataException("Custom weapon HUD icon must fit64x64 pixels.");
                    sheet.AddFrame(new Box((width-12)/2,(height-12)/2,0,0,width,height),Box.EMPTY_BOX);
                }
                finally { sheet.ReleaseCurrentTexture(); }
            }
            weaponHudIcons[weapon.Id]=sheet.GetFrame(0);
        }
    }
}

internal sealed class WeaponHudIconAtlas
{
    public int Schema {get;set;}
    public string Game {get;set;}
    public WeaponHudIconEntry[] Icons {get;set;}
    internal void Validate(string game)
    {
        if(Schema!=1 || Game!=game || Icons==null || Icons.Length is <1 or >64 ||
            Icons.Any(icon=>icon==null || string.IsNullOrWhiteSpace(icon.Weapon) || icon.X is <0 or >4096 || icon.Y is <0 or >4096 || icon.Width!=16 || icon.Height!=16) ||
            Icons.Select(icon=>icon.Weapon).Distinct(StringComparer.Ordinal).Count()!=Icons.Length)
            throw new InvalidDataException("Invalid native weapon HUD icon manifest.");
    }
}
internal sealed class WeaponHudIconEntry
{
    public string Weapon {get;set;}
    public int X {get;set;}
    public int Y {get;set;}
    public int Width {get;set;}
    public int Height {get;set;}
}
