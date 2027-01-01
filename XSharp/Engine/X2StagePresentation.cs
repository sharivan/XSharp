using XSharp.Engine.Demos;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private IX2StageAdmission x2SurfaceOwner;
    private byte x2SurfaceTask;
    private long x2SurfaceFrame;
    private ITexture x2StagePrimary;
    private ITexture x2StageSpare;

    // The NMI displays the previous command before the stage prepares
    // another. A blocked interrupt resumes the same task without uploading.
    // Repainting that task must leave the displayed surface alone.
    internal ITexture PrepareX2StagePresentation(IX2StageAdmission owner)
    {
        if (owner?.TaskCounter is not byte task)
        {
            ReleaseX2StagePresentation();
            return stageTexture;
        }

        bool retained = task == x2SurfaceTask;
        bool next = !owner.Held && task == unchecked((byte)(x2SurfaceTask + 1));
        bool replaced = x2StageSpare != null &&
            !ReferenceEquals(stageTexture, x2StagePrimary) && !ReferenceEquals(stageTexture, x2StageSpare);
        if (replaced || !ReferenceEquals(owner, x2SurfaceOwner) || FrameCounter < x2SurfaceFrame ||
            FrameCounter - x2SurfaceFrame > 1 || !retained && !next)
        {
            // No rendered predecessor survives a restore or skipped draws.
            ReleaseX2StagePresentation();
        }
        else if (next && (x2StageSpare ??= CreateStageTexture()) != null)
        {
            x2StagePrimary ??= stageTexture;
            stageTexture = ReferenceEquals(stageTexture, x2StagePrimary) ? x2StageSpare : x2StagePrimary;
        }

        x2SurfaceOwner = owner;
        x2SurfaceTask = task;
        x2SurfaceFrame = FrameCounter;
        return x2StageSpare == null ? stageTexture :
            ReferenceEquals(stageTexture, x2StagePrimary) ? x2StageSpare : x2StagePrimary;
    }

    internal void ReleaseX2StagePresentation()
    {
        if (x2StageSpare != null && ReferenceEquals(stageTexture, x2StageSpare))
            stageTexture = x2StagePrimary;
        DisposeResource(x2StageSpare);
        x2StagePrimary = x2StageSpare = null;
        x2SurfaceOwner = null;
    }
}
