using System.Linq;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private PauseMenuProfile pauseMenu;

    /// <summary>Optional equipment menu. Set during initialization or level loading.</summary>
    public PauseMenuProfile PauseMenu
    {
        get => pauseMenu;
        set
        {
            RequireAssetPrecache(nameof(PauseMenu));
            value?.Validate();
            pauseMenu = value;
        }
    }

    internal void UpdatePauseMenu(Keys pressed)
    {
        if (!Paused || PauseMenu == null) return;
        if (pressed.HasFlag(Keys.START))
            ContinueGame();
        else if (pressed.HasFlag(Keys.UP) || pressed.HasFlag(Keys.LWS))
            CycleSpecialWeapon(-1);
        else if (pressed.HasFlag(Keys.DOWN) || pressed.HasFlag(Keys.RWS))
            CycleSpecialWeapon(1);
    }

    private void RenderPauseEquipmentMenu()
    {
        if (!Paused || PauseMenu is not { } profile || Player == null || highlightMapTextFont == null)
            return;

        RectangleF viewport = RenderRectangle;
        float width = System.Math.Min(500, viewport.Width - 24);
        float height = System.Math.Min(350, viewport.Height - 24);
        if (width < 180 || height < 150) return;

        float left = viewport.Left + (viewport.Width - width) / 2;
        float top = viewport.Top + (viewport.Height - height) / 2;
        var panel = new RectangleF(left, top, width, height);
        FillRectangle(panel, profile.Panel);

        const int rowHeight = 28;
        void Text(string label, float y) => DrawText(label, highlightMapTextFont,
            new RectangleF(left + 14, y, width - 28, rowHeight),
            FontDrawFlags.Top | FontDrawFlags.Left, profile.Text);

        Text(profile.Title, top + 10);
        Text($"HP {Player.Health.Floor()}/{HealthCapacity.Floor()}     Lives {Player.Lives}", top + 44);
        Text($"Armor: {PlayerArmorParts}", top + 72);

        var weapons = UnlockedSpecialWeapons.Prepend(null).ToArray();
        int selected = System.Array.FindIndex(weapons, item => item?.Id == SelectedSpecialWeapon?.Id);
        int visibleRows = System.Math.Max(1, (int)(height - 140) / rowHeight);
        int firstRow = System.Math.Max(0, selected - visibleRows + 1);
        for (int i = firstRow; i < weapons.Length && i < firstRow + visibleRows; i++)
        {
            var weapon = weapons[i];
            float y = top + 104 + (i - firstRow) * rowHeight;
            if (i == selected)
                FillRectangle(new RectangleF(left + 8, y, width - 16, rowHeight), profile.Selection);
            Text(weapon == null ? profile.BusterLabel : $"{weapon.Name}  {GetWeaponEnergy(weapon.Id)}/{weapon.EnergyCapacity}", y);
        }
        Text(profile.ResumeLabel, panel.Bottom - 32);
    }
}
