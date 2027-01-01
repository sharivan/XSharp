using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public sealed partial class Caterkiller
{
    // $07:A576 allocates a single $27 record. The existing body already
    // advances and draws the belt, so only the small-pool work is separate.
    internal sealed class TreadRecord : Entity, IMovieActorState, IX3TaskActor
    {
        X3TaskActor IX3TaskActor.Visit => new(0x27, (byte)Command, Image,
            Body?.CameraEventSlotAddress ?? 0, (byte)(Submitted ? 1 : 0));

        private EntityReference<Caterkiller> owner;
        private Caterkiller Body => owner;
        internal int Mode { get; private set; }
        internal int Command { get; private set; }
        internal int Image => Body?.treadAnimation?.Frame ?? 0;
        internal int Ticks => Body?.treadAnimation?.Remaining ?? 0;
        internal bool Submitted { get; private set; }

        public override bool InitializeInCurrentUpdate => true;
        public override bool UpdateAfterCamera => true;
        protected override bool ContactsEnabledByDefault => false;
        protected override Box GetHitbox() => Box.EMPTY_BOX;

        internal static void Emit(Caterkiller body, ushort address)
        {
            if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X3 ||
                Engine.Entities.Count >= Consts.MAX_ENTITIES)
                return;
            var effects = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!effects.Pool.HasFree || !Engine.Entities.TryCreate<TreadRecord>(out var reference))
                return;
            var record = reference.Target;
            if (!effects.TryReserveUntilDeath(record, out var slot))
                throw new System.InvalidOperationException("Tread slot changed during allocation.");
            effects.Pool.WriteRetainedWord(record.Index, 0x1A, address);
            record.owner = Engine.Entities.GetReferenceTo(body);
            record.Origin = slot.ApplyFractions(body.PixelOrigin);
            record.DefaultDirection = body.Direction;
            record.KillOnOffscreen = false;
            record.Spawn();
        }

        protected override void OnPostSpawn()
        {
            base.OnPostSpawn();
            // $02:F945 selects the downward script and submits it without
            // reading the owner's hold command until the next dispatch.
            Mode = 2;
            Command = 0;
            Submitted = X3ProjectileSlots.InDrawWindow(Origin);
        }

        protected override void OnThink()
        {
            base.OnThink();
            if (Mode == 4 || Body is not { Alive: true, MarkedToRemove: false } body)
            {
                Submitted = false;
                Kill();
                return;
            }
            // $02:F957 copies just the integer coordinates. An occupied
            // mode-four owner still gets one final submission check.
            Command = body.tread switch { Tread.Down => 0, Tread.Up => 2, _ => 4 };
            Origin = body.PixelOrigin + (Origin - PixelOrigin);
            if (body.exit != Exit.None)
                Mode = 4;
            Submitted = X3ProjectileSlots.InDrawWindow(Origin);
        }

        object IMovieActorState.DescribeMovieActor() => new
        {
            dispatch = 0x27, owner = Body?.Index, ownerSlot = Body?.CameraEventSlotAddress,
            Mode, Command, Image, Ticks, Submitted, group = 6
        };
    }
}
