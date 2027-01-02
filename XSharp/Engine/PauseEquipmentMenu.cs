using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private bool showSubTanks;
    private int selectedSubTank;

    /// <summary>Optional equipment menu. Set during initialization or level loading.</summary>
    public PauseMenuProfile PauseMenu
    {
        get;
        set
        {
            RequireAssetPrecache(nameof(PauseMenu));
            value?.Validate();
            if (!ReferenceEquals(field, value))
                pauseMenuPages = null;
            field = value;
        }
    }

    internal void UpdatePauseMenu(Keys pressed)
    {
        if (!Paused)
            return;
        nativeSoundPlayback?.BeginPauseFrame();
        if (AdvanceNativeX1ReserveTransfer())
            return;
        if (PlayerInventory is { ActiveSubTank: { } transfer } campaign)
        {
            showSubTanks = true;
            AdvanceSubTankTransfer(campaign, transfer);
            if (campaign.ActiveSubTank == null && PauseMenu?.SourceGame == OriginalGame.X1)
                nativePauseController.ReserveCompleted(CurrentNativeWeaponSlot());
            return;
        }
        if (PauseMenu == null)
            return;
        if (UpdatePauseSettings(pressed))
            return;
        if (UpdatePauseMenuExtensions(pressed))
            return;
        if (UpdateNativePauseMenu(pressed))
            return;
        if (pressed.HasFlag(Keys.START))
        {
            ContinueGame();
            return;
        }

        var tanks = PlayerInventory;
        if ((pressed & (Keys.SELECT | Keys.LEFT | Keys.RIGHT)) != 0 && tanks?.SubTanks.Count > 0)
        {
            showSubTanks = !showSubTanks;
            return;
        }

        int direction = (pressed & (Keys.UP | Keys.LWS)) != 0 ? -1 :
            (pressed & (Keys.DOWN | Keys.RWS)) != 0 ? 1 : 0;
        if (showSubTanks && tanks?.SubTanks.Count > 0)
        {
            var ids = tanks.OrderedSubTanks().ToArray();
            selectedSubTank = System.Math.Clamp(selectedSubTank, 0, ids.Length - 1);
            if (direction != 0)
                selectedSubTank = (selectedSubTank + direction + ids.Length) % ids.Length;
            else if (pressed.HasFlag(Keys.SHOT))
                TryUseSubTank(ids[selectedSubTank]);
        }
        else if (direction != 0)
            CycleSpecialWeapon(direction, fromGameplay: false);
    }

    /// <summary>Advance the paused interface domain without ticking gameplay.
    /// A pause does not require a menu profile or even a gameplay player.</summary>
    private bool AdvancePausedLayouts(Keys keys)
    {
        if (!paused) return false;
        if (Player is { } menuPlayer)
        {
            if (PauseMenu?.SourceGame != null)
            {
                // Gameplay's native restore frame continues through OnFrame.
                if (!AdvanceNativePauseInput(keys)) return false;
            }
            else
            {
                menuPlayer.PushKeys(keys);
                var pressed = menuPlayer.Keys & ~menuPlayer.LastKeys;
                if (PauseMenu != null || SubTankTransferActive) UpdatePauseMenu(pressed);
                else if (pressed.HasFlag(Keys.START)) ContinueGame();
            }
        }
        AdvanceHUDLayouts(keys);
        return true;
    }

    private void RenderPauseEquipmentMenu()
    {
        if (!Paused || PauseMenu is not { } profile || Player == null)
            return;
        if (profile.SourceGame != null)
            return;
        if (highlightMapTextFont == null)
            return;

        var layout = Stage.GetMenuLayout("pause.custom");
        foreach (var element in layout.Elements) element.Visible = false;
        if (SettingsSlideFraction >= 1) return;
        RectangleF viewport = RenderRectangle;
        float width = System.Math.Min(500, viewport.Width - 24);
        float height = System.Math.Min(350, viewport.Height - 24);
        if (width < 180 || height < 150)
            return;

        float left = viewport.Left + (viewport.Width - width) / 2;
        float top = viewport.Top + (viewport.Height - height) / 2;
        var panel = new RectangleF(left, top, width, height);
        SetEquipmentPanel("panel", panel, profile.Panel);

        const int rowHeight = 28;
        int textIndex = 0;
        void Text(string label, float y) => SetEquipmentText($"text_{textIndex++}", label,
            new RectangleF(left + 14, y, width - 28, rowHeight), profile.Text);

        var campaign = PlayerInventory;
        bool hasTanks = campaign?.SubTanks.Count > 0;
        var transfer = campaign?.ActiveSubTank;
        bool tanksVisible = hasTanks && (showSubTanks || transfer != null);
        Text(tanksVisible ? "Sub-Tanks" : profile.Title, top + 10);
        Text($"HP {Player.Health.Floor()}/{HealthCapacity.Floor()}     Lives {Player.Lives}", top + 44);
        Text($"Armor: {PlayerArmorParts}", top + 72);

        string[] rows;
        int selected;
        string footer;
        if (tanksVisible)
        {
            var ids = campaign.OrderedSubTanks().ToArray();
            rows = ids.Select((id, index) =>
                $"Sub-Tank {index + 1}  {campaign.GetSubTankEnergy(id)}/{SessionContext.SubTankCapacity}").ToArray();
            selected = transfer != null ? System.Array.IndexOf(ids, transfer.TankId) :
                System.Math.Clamp(selectedSubTank, 0, ids.Length - 1);
            footer = transfer != null ? "Transferring energy..." : "Left/Right for weapons   Shot to use";
        }
        else
        {
            var weapons = UnlockedSpecialWeapons.Prepend(null).ToArray();
            rows = weapons.Select(weapon => weapon == null ? profile.BusterLabel :
                $"{weapon.Name}  {(double) GetWeaponEnergy(weapon.Id) / weapon.EnergyUnitsPerPoint:0.##}/{(double) weapon.EnergyCapacity / weapon.EnergyUnitsPerPoint:0.##}").ToArray();
            selected = System.Array.FindIndex(weapons, item => item?.Id == SelectedSpecialWeapon?.Id);
            footer = hasTanks ? $"{profile.ResumeLabel}   Left/Right for Sub-Tanks" : profile.ResumeLabel;
        }

        int visibleRows = System.Math.Max(1, (int) (height - 140) / rowHeight);
        int firstRow = System.Math.Max(0, selected - visibleRows + 1);
        for (int i = firstRow; i < rows.Length && i < firstRow + visibleRows; i++)
        {
            float y = top + 104 + (i - firstRow) * rowHeight;
            if (i == selected)
                SetEquipmentPanel("selection", new RectangleF(left + 8, y, width - 16, rowHeight), profile.Selection);
            Text(rows[i], y);
        }
        Text(footer, panel.Bottom - 32);
    }
}
