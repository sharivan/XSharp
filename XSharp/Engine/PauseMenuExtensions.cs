using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<string, IPauseMenuExtension> pauseMenuExtensions = new(StringComparer.Ordinal);
    private PauseMenuPageFlow pauseMenuPages;
    private const int PausePageLeft = 9, PausePageTop = 16, PausePageWidth = 115, PausePageHeight = 192;
    private readonly uint[] pausePageCurrent = new uint[PausePageWidth * PausePageHeight], pausePageTarget = new uint[PausePageWidth * PausePageHeight];
    public string PauseMenuPageId => pauseMenuPages?.CurrentPageId ?? "equipment";
    public bool PauseMenuPageTransitioning => pauseMenuPages?.IsTransitioning == true;

    /// <summary>Bind a declared asset/script page ID to host behavior before level loading.</summary>
    public void RegisterPauseMenuExtension(string id, IPauseMenuExtension extension)
    {
        RequireAssetPrecache(nameof(RegisterPauseMenuExtension));
        ArgumentNullException.ThrowIfNull(extension);
        if (string.IsNullOrWhiteSpace(id) || id != id.Trim() || id is "equipment" or "zero")
            throw new ArgumentException("Invalid pause extension ID.");
        if (!pauseMenuExtensions.TryAdd(id, extension))
            throw new ArgumentException("Pause extension ID is already registered.");
    }
    private void PrecachePauseMenuExtensions()
    {
        if (PauseMenu?.ExtensionPages.Length is not > 0)
        {
            pauseMenuPages = null;
            return;
        }
        if (PauseMenu.SourceGame != OriginalGame.X3)
            throw new NotSupportedException("Live extension panes currently use the X3 equipment layout.");
        foreach (var page in PauseMenu.ExtensionPages)
        {
            if (!pauseMenuExtensions.TryGetValue(page.Id, out var extension))
                throw new InvalidOperationException($"Pause page '{page.Id}' has no registered host controller.");
            extension.Precache(this);
        }
        // Device recreation must retain the current slide and host state.
        if (pauseMenuPages == null)
            pauseMenuPages = new(PauseMenu);
    }
    private bool UpdatePauseMenuExtensions(Keys pressed)
    {
        if (pauseMenuPages == null)
            return false;
        if (pauseMenuPages.IsTransitioning)
        {
            pauseMenuPages.Advance();
            lastNativePauseView = null;
            return true;
        }
        int direction = pressed.HasFlag(Keys.RWS) ? 1 : pressed.HasFlag(Keys.LWS) ? -1 : 0;
        if (direction != 0 && pauseMenuPages.TryMove(direction))
        {
            pauseMenuPages.Advance();
            lastNativePauseView = null;
            return true;
        }
        if (pauseMenuPages.CurrentPageId == "equipment")
            return false;
        if (pressed.HasFlag(Keys.START))
            return false; // Native close commits the equipment selection and follows its clock.
        pauseMenuExtensions[pauseMenuPages.CurrentPageId].Update(this, Player.Keys, pressed);
        return true;
    }
    private void RenderPauseMenuExtensions()
    {
        if (pauseMenuPages == null || !pauseMenuPages.IsTransitioning && pauseMenuPages.CurrentPageId == "equipment")
            return;
        void Paint(string id, uint[] pixels)
        {
            if (id == "equipment")
                for (int y = 0; y < PausePageHeight; y++)
                    Array.Copy(nativePausePixels, (PausePageTop + y) * 256 + PausePageLeft, pixels, y * PausePageWidth, PausePageWidth);
            else
            {
                var color = PauseMenu.Panel;
                Array.Fill(pixels, 0xFF000000u | (uint) color.R << 16 | (uint) color.G << 8 | color.B);
                pauseMenuExtensions[id].Render(pixels, PausePageWidth, PausePageHeight);
            }
        }
        Paint(pauseMenuPages.CurrentPageId, pausePageCurrent);
        if (pauseMenuPages.TargetPageId == pauseMenuPages.CurrentPageId)
            Array.Copy(pausePageCurrent, pausePageTarget, pausePageCurrent.Length);
        else
            Paint(pauseMenuPages.TargetPageId, pausePageTarget);
        PauseMenuPageCompositor.Compose(nativePausePixels, 256, PausePageLeft, PausePageTop, PausePageWidth, PausePageHeight,
            pausePageCurrent, pausePageTarget, pauseMenuPages.Offset);
    }
    private sealed record PausePagesSnapshot(PauseMenuPageFlow.State Flow, Dictionary<string, string> States);
    private PausePagesSnapshot CapturePauseMenuPages()
    {
        if (pauseMenuPages == null)
            return null;
        var states = PauseMenu.ExtensionPages.ToDictionary(page => page.Id, page => pauseMenuExtensions[page.Id].CaptureState(), StringComparer.Ordinal);
        if (states.Values.Any(state => state == null || state.Length > 65536))
            throw new InvalidDataException("Invalid or oversized pause page state.");
        return new(pauseMenuPages.Snapshot, states);
    }
    private void RestorePauseMenuPages(PausePagesSnapshot state)
    {
        pauseMenuPages = null;
        if (PauseMenu.ExtensionPages.Length == 0)
        {
            if (state != null)
                throw new InvalidDataException("Unexpected pause page state.");
            return;
        }
        if (PauseMenu.SourceGame != OriginalGame.X3 || PauseMenu.ExtensionPages.Any(page => !pauseMenuExtensions.ContainsKey(page.Id)))
            throw new InvalidDataException("Saved pause pages require their registered X3 host controllers.");
        var flow = new PauseMenuPageFlow(PauseMenu);
        if (state != null)
        {
            if (state.States == null || state.States.Count != PauseMenu.ExtensionPages.Length || state.States.Any(pair =>
                !PauseMenu.ExtensionPages.Any(page => page.Id == pair.Key) || pair.Value == null || pair.Value.Length > 65536))
                throw new InvalidDataException("Invalid pause extension payload.");
            flow.Restore(state.Flow);
            foreach (var page in state.States)
                pauseMenuExtensions[page.Key].RestoreState(page.Value);
        }
        pauseMenuPages = flow;
    }
}
