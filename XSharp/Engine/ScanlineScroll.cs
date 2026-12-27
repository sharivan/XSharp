using System;
using XSharp.Graphics;
using XSharp.Gameplay.X2;
namespace XSharp.Engine;

/// <summary>An active stage controller may change the foreground source
/// row of a scanline. Offsets are relative to the centered logical view.</summary>
public interface IForegroundScanlineSource
{
    bool TryCopyForegroundOffsets(int firstWorldRow, Span<short> offsets);
}

public abstract partial class BaseEngine
{
    private ITexture scanlinePass;
    private readonly short[] crystalScrollRows=new short[X2CrystalHunterWarpControl.Scanlines];
    protected virtual bool SupportsScanlineVerticalScroll=>false;
    protected virtual void PrepareScanlineVerticalScroll(int targetHeight) { }
    /// <summary>Offsets are in logical world pixels. The source rows are centered
    /// in the camera viewport; outside their extent the displacement is zero.</summary>
    protected virtual void DrawTextureWithVerticalScroll(ITexture texture,ReadOnlySpan<short> offsets,float viewHeight)
        =>throw new NotSupportedException();
    private void PrepareScanlineScroll()
    {
        if(!SupportsScanlineVerticalScroll)return;
        scanlinePass=CreateStageTexture();
        PrepareScanlineVerticalScroll(stageTexture.Height);
    }
    private void DisposeScanlineScroll(){DisposeResource(scanlinePass);scanlinePass=null;}
    private X2CrystalHunterWarpControl ActiveCrystalWarp =>
        CrystalHunterTime?.Distortion is { Active: true } playerWarp ? playerWarp :
        Boss is { Alive: true, MarkedToRemove: false } and Entities.ICrystalTimeSource source ? source.Distortion : null;

    internal bool TryStageForegroundOffsets(Span<short> offsets)
    {
        int first = Camera.Top.Floor() + (Camera.Height.Floor() - offsets.Length) / 2;
        foreach (var actor in Entities)
            if (actor is IForegroundScanlineSource source && actor.Alive && !actor.MarkedToRemove &&
                !IsInterfaceEntity(actor) && source.TryCopyForegroundOffsets(first, offsets))
                return true;
        return false;
    }

    private void RenderScrolledForeground(int layer)
    {
        var warp=Editing ? null : ActiveCrystalWarp;
        if (scanlinePass == null || Editing || warp?.Active != true && !TryStageForegroundOffsets(crystalScrollRows))
        {
            World.RenderForeground(layer);
            return;
        }
        var destination=GetRenderTarget(0);
        try
        {
            SetRenderTarget(0,scanlinePass.RenderTarget);Clear(Color.Transparent);
            World.RenderForeground(layer);
            SetRenderTarget(0,destination);
            if (warp?.Active == true) warp.CopyOffsets(crystalScrollRows);
            DrawTextureWithVerticalScroll(scanlinePass,crystalScrollRows,(float)Camera.Height);
        }
        finally{SetRenderTarget(0,destination);}
    }
}
