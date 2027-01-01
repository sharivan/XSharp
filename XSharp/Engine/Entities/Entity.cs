using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

using XSharp.Engine.Collision;
using XSharp.Factories;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities;

/// <summary>Explicit companions to initialize alongside a late spawn, one level deep.</summary>
public interface ILinkedSpawn
{
    IEnumerable<Entity> SpawnCompanions { get; }
}

/// <summary>Reconnect shared runtime objects once every entity reference in a snapshot resolves.</summary>
public interface IEntitySnapshotListener
{
    void OnSnapshotRestored();
}

public enum TouchingKind
{
    VECTOR,
    BOX
}

public delegate void EntityEvent(Entity source);
public delegate void EntityActivatorEvent(Entity source, Entity activator);

[Serializable]
public abstract partial class Entity : IIndexedNamedFactoryItem
{
    public static BaseEngine Engine => BaseEngine.Engine;

    protected virtual long LifecycleFrame => Engine.EntityLifecycleFrame(this);
    internal long LifecycleFrameNumber => LifecycleFrame;
    /// <summary>The owning layout's clock and generator; gameplay actors use the gameplay domain.</summary>
    public long SimulationFrame => LifecycleFrame;
    public RNG Random => Engine.EntityRandom(this);
    /// <summary>Rebind private work that carries layout-local I/O identities.</summary>
    internal virtual void OnLayoutOutputsChanged(IO.EntityOutputSystem source, IO.EntityOutputSystem destination) { }
    /// <summary>Rebase controller deadlines when an entity changes update domains.</summary>
    protected internal virtual void OnLayoutClockChanged(long previousFrame, long nextFrame) { }
    /// <summary>Input owned by the active layout, independent of the entity class.</summary>
    protected virtual void OnLayoutInput(Keys keys, Keys pressed) { }
    // Physical UI input starts its own activation chain; explicit I/O inputs
    // still preserve the caller/activator supplied by their sender.
    internal void ReadLayoutInput(Keys keys, Keys pressed) => Engine.EntityOutputs.RunWithContext(
        new(this, this, this), () => OnLayoutInput(keys, pressed));


    /// <summary>Stable controller phase within the ordinary entity pass; larger values run later.</summary>
    public virtual int ControllerPriority => 0;

    /// <summary>Apply environmental forces before profiles that integrate player motion early.</summary>
    protected internal virtual bool UpdateBeforePlayerMotion => false;

    /// <summary>
    /// Initializes a pending spawn after this update's controllers, without
    /// running its controller until the next update. Ordinary spawns stay deferred.
    /// </summary>
    public virtual bool InitializeInCurrentUpdate => false;

    /// <summary>Runs optional content control after camera movement, independently of visual/audio output.</summary>
    public virtual bool UpdateAfterCamera => false;

    [Output("OnSpawn")] public event EntityEvent SpawnEvent;
    [Output("OnKilled")] public event EntityEvent DeathEvent;
    public event EntityEvent VisibleChangedEvent;
    public event EntityEvent PreThinkEvent;
    public event EntityEvent ThinkEvent;
    public event EntityEvent PostThinkEvent;
    [Output("OnStartTouch")] public event EntityActivatorEvent StartTouchEvent;
    public event EntityActivatorEvent TouchingEvent;
    [Output("OnEndTouch")] public event EntityActivatorEvent EndTouchEvent;

    private Dictionary<string, object> initParams = [];
    // AddOutput can target properties backed by initParams. A live override
    // follows this instance through a save, but expires with the placement.
    [XSharp.Serialization.NamedSnapshotOnly]
    private Dictionary<string, object> runtimeConfiguration;
    [XSharp.Serialization.NotSerializable]
    private string runtimeProperty;
    internal int index = -1;
    internal string name = null;
    internal string targetName = null;
    internal EntityReference parent = null;

    private bool doThink;

    private bool wasOffScreen;
    private bool wasOutOfLiveArea;

    internal EntitySet<Entity> touchingEntities;
    // Reverse lookup derived from the volumes' serialized contact sets.
    [XSharp.Serialization.NotSerializable] internal XSharp.Util.BitSet contactTriggers;
    [XSharp.Serialization.NotSerializable] internal bool releasingTriggerContacts;
    internal EntitySet<Entity> childs;
    private EntitySet<Entity> resultSet;

    internal EntityReference reference;
    internal EntityReference previous;
    internal EntityReference next;

    internal long frameToKill = -1;

    private List<EntityState> states;
    private EntityState[] stateArray;
    private int currentStateID;
    private Box[] lastBox;

    public EntityFactory Factory => Engine.Entities;

    IIndexedNamedFactory IIndexedNamedFactoryItem.Factory => Factory;

    public int Index
    {
        get => index;
        internal set => index = value;
    }

    [Property]
    public string Name
    {
        get => name;
        set => Engine.Entities.UpdateEntityName(this, value);
    }

    [Property]
    public string TargetName
    {
        get => targetName;
        set => Engine.Entities.UpdateEntityTargetName(this, value);
    }

    /// <summary>Optional editor alias when the runtime adapter uses a different class name.</summary>
    public string MapClassName
    {
        get => GetConfigurationValue<string>(nameof(MapClassName), null);
        internal set => SetConfigurationValue(nameof(MapClassName), value);
    }

    [Property(Alias = "parentname")]
    public Entity Parent
    {
        get => parent;

        set
        {
            if ((Entity) parent == value)
                return;

            if (value == this || value != null && value.IsParent(this))
                throw new ArgumentException("Cyclic parenting is not allowed.");

            Parent?.childs.Remove(this);
            parent = value;
            Parent?.childs.Add(this);
        }
    }

    public IEnumerable<Entity> TouchingEntities => touchingEntities;

    public IEnumerable<Entity> Childs => childs;

    [Property]
    public Vector Origin
    {
        get;
        set
        {
            if (this is Sprite { IsWorldGeometry: true }) return;
            value = value.TruncFracPart();
            LastOrigin = field;
            Vector delta = value - field;
            field = value;

            if (delta != Vector.NULL_VECTOR)
            {
                foreach (Entity child in childs)
                    child.Origin += delta;
            }

            UpdatePartition();
        }
    } = Vector.NULL_VECTOR;

    public Vector PixelOrigin => Origin.RoundToFloor();

    public Vector LastOrigin
    {
        get;
        internal set;
    }

    public Direction Direction
    {
        get;

        set
        {
            if (value != field)
            {
                field = value;

                foreach (Entity child in childs)
                {
                    if (child.UpdateOriginFromParentDirection)
                        child.Origin = child.Origin.Mirror(Origin);

                    if (child.UpdateDirectionFromParent)
                        child.Direction = child.Direction.Oposite();
                }

                UpdatePartition();
            }
        }
    } = Direction.RIGHT;

    public bool UpdateDirectionFromParent
    {
        get;
        set;
    } = true;

    public bool UpdateOriginFromParentDirection
    {
        get;
        set;
    } = true;

    public Direction DefaultDirection
    {
        get;
        set;
    } = Direction.RIGHT;

    public virtual Box Hitbox
    {
        get
        {
            Box box = Origin + (!Alive && (Respawnable || SpawnOnNear) ? GetDeadBox() : GetHitbox());
            return Direction != DefaultDirection ? box.Mirror(Origin) : box;
        }

        protected set
        {
            Box hitbox = Direction != DefaultDirection ? value.Mirror(Origin) : value;
            hitbox -= Origin;
            SetHitbox(hitbox);
        }
    }

    public virtual Box TouchingBox
    {
        get
        {
            Box box = Origin + GetTouchingBox();
            return Direction != DefaultDirection ? box.Mirror(Origin) : box;
        }
    }

    /// <summary>World-space components of the hitbox. Hitbox remains their broad
    /// bound for spatial queries; ordinary entities retain one unchanged box.</summary>
    public virtual int HitboxPartCount => 1;
    public virtual Box GetHitboxPart(int index)
        => index==0 ? Hitbox : throw new ArgumentOutOfRangeException(nameof(index));
    public bool IntersectsHitbox(Box box)
    {
        box=box.RoundOriginToFloor();
        for(int i=0;i<HitboxPartCount;i++)
            if(GetHitboxPart(i).RoundOriginToFloor().IsOverlaping(box))return true;
        return false;
    }
    public bool IntersectsHitboxes(Entity other)
    {
        for(int i=0;i<other.HitboxPartCount;i++)
            if(IntersectsHitbox(other.GetHitboxPart(i)))return true;
        return false;
    }

    public bool Alive
    {
        get;
        internal set;
    }

    public bool Dead
    {
        get;
        internal set;
    }

    public bool MarkedToRemove
    {
        get;
        private set;
    }

    public bool Respawnable
    {
        get;
        set;
    } = false;

    public bool SpawnOnNear
    {
        get;
        set;
    } = false;

    private bool? columnActivation;

    /// <summary>Placed entities use entering camera bands by default. Explicit false selects camera touch.</summary>
    public bool SpawnOnCameraColumn
    {
        get => columnActivation ?? SpawnOnNear;
        set
        {
            columnActivation = value;
            if (value && SpawnOnNear && Engine?.Entities != null)
                CameraEventSpawner.Ensure(Engine);
        }
    }
    // A placement can have its own camera dispatcher instead of the default scanner.
    protected internal virtual bool HasProximityPlacement => SpawnOnNear;

    internal Vector ProximitySpawnOrigin => initParams.TryGetValue("Origin", out var value) ? (Vector) value : Origin;
    protected internal ushort CameraEventSlotAddress { get; internal set; }
    // Explicit native placements include controllers such as Axe Max, which
    // owns an enemy slot even though its root is a Sprite. Generic logical
    // placements must not exhaust the optional X1 enemy pool.
    internal bool UseX1CameraEventSlot => SpawnOnCameraColumn && Engine.UseOriginalObjectSlots &&
        Engine.CurrentGame == Content.OriginalGame.X1 &&
        (columnActivation == true || this is Enemies.Enemy or Objects.ArmorCapsule or
            Items.PlacedTankItem { NativeTiming: true } or Items.Item { X1PlacedAmmo: true });
    internal bool UseX2CameraEventSlot => Engine.UseOriginalObjectSlots && IsX2CameraEnemy;
    internal bool IsX2CameraEnemy => SpawnOnCameraColumn &&
        Engine.CurrentGame == Content.OriginalGame.X2 &&
        this is (Enemies.Enemy or ICameraEnemyMarker { HasPendingEnemySlot: true }) &&
        Engine.Content.HasCameraEnemyAdmission(Content.OriginalGame.X2);
    internal bool UseX3CameraEventSlot => SpawnOnCameraColumn && Engine.UseOriginalObjectSlots &&
        Engine.CurrentGame == Content.OriginalGame.X3 &&
        this is Enemies.Enemy or Objects.VerticalLift or Objects.ShaftLift or Objects.X3PropellerTransfer or
            Objects.X3GravityWellPlatform or Objects.X3RideArmorFloor or
            Objects.VileLift or Objects.VileFloor or HUD.VileCountdown or Objects.DopplerPad or
            Items.Item { X3PlacedPickup: true, CameraEventSlotAddress: not 0 };

    public virtual bool CanSpawnFromProximity()
    {
        var direction = Engine.Camera.GetDirection(this);
        return (SpawnOnlyOnDirection & direction) == direction;
    }

    // The camera normally checks proximity before it tries to reserve a slot.
    // An actor that checks on first dispatch can defer just that decision.
    internal virtual bool CanReserveCameraEvent() => CanSpawnFromProximity();

    /// <summary>Retire the live instance while leaving its placement eligible for re-entry.</summary>
    protected internal void RetireForProximity()
    {
        KilledOnOffscreen = true;
        Kill();
    }

    public Direction SpawnOnlyOnDirection
    {
        get;
        set;
    } = Direction.BOTH;

    public bool KillOnOffscreen
    {
        get;
        set;
    } = false;

    /// <summary>Controllers with a native post-AI retirement phase can handle KillOnOffscreen themselves.</summary>
    protected virtual bool AutomaticallyRetireOffscreen => true;

    public bool KilledOnOffscreen
    {
        get;
        private set;
    }

    public int MinimumIntervalToRespawn
    {
        get;
        set;
    } = 4;

    public int MinimumIntervalToKillOnOffScreen
    {
        get;
        set;
    } = 4;

    public long SpawnFrame
    {
        get;
        private set;
    } = 0;

    public long DeathFrame
    {
        get;
        internal set;
    } = 0;

    public bool Updating
    {
        get;
        private set;
    } = false;

    public bool Spawning
    {
        get;
        private set;
    }

    public bool CheckTouchingEntities
    {
        get;
        set
        {
            if (value && !field && !Engine.IsInterfaceEntity(this))
                Engine.partition.Insert(this);
            else if (!value && field)
                Engine.partition.Remove(this);

            field = value;

            UpdateLastBoxes();
        }
    } = true;

    public TouchingKind TouchingKind
    {
        get;
        set;
    } = TouchingKind.BOX;

    public VectorKind TouchingVectorKind
    {
        get;
        set;
    } = VectorKind.ORIGIN;

    public bool CheckTouchingWithDeadEntities
    {
        get;
        set
        {
            field = value;
            UpdatePartition();
        }
    } = false;

    public int StateCount => states.Count;

    public SubStateChangeMode SubStateChangeMode
    {
        get;
        set;
    } = SubStateChangeMode.PRESERVE_LAST;

    public int CurrentStateID
    {
        get => currentStateID;
        set => SetCurrentStateID(value);
    }

    protected EntityState CurrentState
    {
        get => stateArray != null && CurrentStateID >= 0 ? stateArray[CurrentStateID] : null;
        set => CurrentStateID = value != null ? value.ID : -1;
    }

    public long FrameCounter
    {
        get;
        private set;
    }

    protected Entity()
    {
        touchingEntities = [];
        childs = [];
        resultSet = [];
        states = [];
        lastBox = new Box[BOXKIND_COUNT];
    }

    internal void Initialize(dynamic initParams)
    {
        if (initParams == null)
            return;

        Type type = GetType();
        Type attrsType = initParams.GetType();
        PropertyInfo[] attributes = attrsType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
        foreach (var attr in attributes)
        {
            string attrName = attr.Name;
            object value = attr.GetValue(initParams);

            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(prop => prop.Name == attrName);
            var property = (properties.FirstOrDefault(prop => prop.DeclaringType == type) ?? properties.First()) ?? throw new ArgumentException($"Attribute '{attr}' in entity class '{type.Name}' doesn't exist or isn't public.");

            if (!property.CanWrite)
                throw new ArgumentException($"Field or property '{attr}' is not writable.");

            if (property.GetCustomAttribute<NotStartupableAttribute>() != null)
                throw new ArgumentException($"Field or property '{attr}' can't be initialized by this way.");

            Type propertyType = property.PropertyType;
            if (value == null)
            {
                this.initParams[property.Name] = null;
                continue;
            }
            Type valueType = value.GetType();
            if (valueType != propertyType && !propertyType.IsAssignableFrom(valueType))
            {
                TypeConverter conv = TypeDescriptor.GetConverter(propertyType);
                value = conv.ConvertFrom(value);
            }

            this.initParams[property.Name] = value;
        }
    }

    internal void ApplyLevelProperties(IReadOnlyDictionary<string, object> properties)
    {
        foreach (var property in properties)
            if (property.Value is XSharp.Engine.IO.EntityDataReference reference)
                Engine.EntityOutputs.LinkProperty(this, property.Key, reference.Target);
            else
                initParams[property.Key] = property.Value;
        ResetFromInitParams();
    }
    internal void ApplyLevelProperty(string name, object value)
    {
        var property = GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
        property.SetValue(this, value);
        initParams[name] = value;
    }

    internal void ApplyRuntimeProperty(PropertyInfo property, object value)
    {
        string previous = runtimeProperty;
        runtimeProperty = property.Name;
        try { property.SetValue(this, value); }
        finally { runtimeProperty = previous; }
    }

    protected T GetConfigurationValue<T>(string name, T defaultValue)
    {
        if (runtimeConfiguration != null && runtimeConfiguration.TryGetValue(name, out var current))
            return (T)current;
        return initParams.TryGetValue(name, out var value) ? (T)value : defaultValue;
    }

    /// <summary>Direct configuration is part of the placement. Input overrides affect only the current lifetime.</summary>
    protected void SetConfigurationValue<T>(string name, T value)
    {
        if (runtimeProperty == name)
            (runtimeConfiguration ??= [])[name] = value;
        else
        {
            runtimeConfiguration?.Remove(name);
            initParams[name] = value;
        }
    }

    protected internal void ResetFromInitParams()
    {
        runtimeConfiguration = null;
        ApplyInitParams(postSpawn: false);
        // Restore passive placements for cameras using touch instead of column activation.
        if (!ContactsEnabledByDefault && !Alive && SpawnOnNear && !SpawnOnCameraColumn)
            CheckTouchingEntities = GetConfigurationValue(nameof(CheckTouchingEntities), true);
    }

    // Some values are already resolved by a controller before its spawn output.
    // Camera event slots also retain the position and subpixels set by the event.
    protected virtual bool RestorePropertyOnSpawn(string name) => name switch
    {
        nameof(Parent) => !parentChangedDuringSpawn,
        nameof(Origin) => !(UseX1CameraEventSlot || UseX2CameraEventSlot || UseX3CameraEventSlot),
        _ => true
    };

    private void ApplyInitParams(bool postSpawn)
    {
        var type = GetType();
        foreach (var kv in initParams)
        {
            string name = kv.Key;
            if (postSpawn && !RestorePropertyOnSpawn(name))
                continue;
            object value = kv.Value;
            // A placement can outlive its original owner or move to another layout.
            if (name == nameof(Parent) && value is Entity owner &&
                (owner.Index < 0 || Engine.EntityLayout(owner) != Engine.EntityLayout(this)))
                continue;

            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(prop => prop.Name == name);
            var property = properties.FirstOrDefault(prop => prop.DeclaringType == type) ?? properties.First();
            if (property == null)
                continue;

            var propertyType = property.PropertyType;
            if (value == null)
            {
                property.SetValue(this, null);
                continue;
            }
            var valueType = value.GetType();
            if (valueType != propertyType && !propertyType.IsAssignableFrom(valueType))
            {
                var conv = TypeDescriptor.GetConverter(propertyType);

                try
                {
                    value = conv.ConvertFrom(value);
                }
                catch (NotSupportedException)
                {
                    // TODO : Implement!
                    // Engine.Console.WriteLine("some thing here");
                    continue;
                }
            }

            property.SetValue(this, value);
        }
    }

    internal void NotifyCreate()
    {
        OnCreate();
    }

    internal void NotifyCreated()
    {
        OnCreated();
    }

    protected virtual void OnCreate()
    {
    }

    protected virtual void OnCreated()
    {
    }

    protected void SetupStateArray(int count)
    {
        states.Clear();
        stateArray = new EntityState[count];
    }

    protected void SetupStateArray(Type t)
    {
        SetupStateArray(Enum.GetNames(t).Length);
    }

    protected void SetupStateArray<T>() where T : struct, Enum
    {
        SetupStateArray(typeof(T));
    }

    protected virtual Type GetStateBaseType()
    {
        return typeof(EntityState);
    }

    protected virtual void OnRegisterState(EntityState state)
    {
    }

    protected virtual void OnRegisterSubState(EntitySubState subState)
    {
    }

    protected EntityState RegisterState(Type stateType)
    {
        return RegisterState(-1, stateType);
    }

    protected EntityState RegisterState(int id, Type stateType)
    {
        Type baseType = GetStateBaseType();
        if (stateType != baseType && !stateType.IsSubclassOf(baseType))
            throw new Exception($"State type class '{stateType.Name}' must be equals or derived from the class '{baseType.Name}'.");

        var state = (EntityState) Activator.CreateInstance(stateType);

        state.entity = this;

        if (state.ID < 0)
        {
            if (id < 0)
                throw new Exception("State type must be specified.");

            state.ID = id;
        }
        else if (state.ID != id)
        {
            if (id >= 0)
                throw new Exception("State id doesn't match.");

            id = state.ID;
        }

        states.Add(state);
        stateArray[id] = state;
        OnRegisterState(state);

        return state;
    }

    protected StateClass RegisterState<StateClass>() where StateClass : EntityState
    {
        return (StateClass) RegisterState(typeof(StateClass));
    }

    protected StateClass RegisterState<StateClass>(int id) where StateClass : EntityState
    {
        return (StateClass) RegisterState(id, typeof(StateClass));
    }

    protected EntityState RegisterState(int id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd, int subStateCount)
    {
        Type stateType = GetStateBaseType();
        var state = (EntityState) Activator.CreateInstance(stateType);

        state.entity = this;

        if (state.ID < 0)
        {
            if (id < 0)
                throw new Exception("State type must be specified.");

            state.ID = id;
        }
        else if (state.ID != id)
        {
            if (id >= 0)
                throw new Exception("State id doesn't match.");

            id = state.ID;
        }

        state.StartEvent += onStart;
        state.FrameEvent += onFrame;
        state.EndEvent += onEnd;

        if (subStateCount > 0)
            state.InitializeSubStates(subStateCount);

        states.Add(state);
        stateArray[id] = state;
        OnRegisterState(state);

        return state;
    }

    protected EntityState RegisterState(int id, EntityStateStartEvent onStart, int subStateCount)
    {
        return RegisterState(id, onStart, null, null, subStateCount);
    }

    protected EntityState RegisterState(int id, EntityStateFrameEvent onFrame, int subStateCount)
    {
        return RegisterState(id, null, onFrame, null, subStateCount);
    }

    protected EntityState RegisterState(int id, EntityStateEndEvent onEnd, int subStateCount)
    {
        return RegisterState(id, null, null, onEnd, subStateCount);
    }

    protected EntityState RegisterState(int id, int subStateCount)
    {
        return RegisterState(id, null, null, null, subStateCount);
    }

    protected EntityState RegisterState<T>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, 0);
    }

    protected EntityState RegisterState<T>(T id, EntityStateStartEvent onStart) where T : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, 0);
    }

    protected EntityState RegisterState<T>(T id, EntityStateFrameEvent onFrame) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, 0);
    }

    protected EntityState RegisterState<T>(T id, EntityStateEndEvent onEnd) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, 0);
    }

    protected EntityState RegisterState<T>(T id) where T : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, 0);
    }

    protected EntityState RegisterState<T, U>(T id, EntityStateStartEvent onStart, EntityStateFrameEvent onFrame, EntityStateEndEvent onEnd) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, onFrame, onEnd, Enum.GetNames<U>().Length);
    }

    protected EntityState RegisterState<T, U>(T id, EntityStateStartEvent onStart) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, onStart, null, null, Enum.GetNames<U>().Length);
    }

    protected EntityState RegisterState<T, U>(T id, EntityStateFrameEvent onFrame) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, onFrame, null, Enum.GetNames<U>().Length);
    }

    protected EntityState RegisterState<T, U>(T id, EntityStateEndEvent onEnd) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, onEnd, Enum.GetNames<U>().Length);
    }

    protected EntityState RegisterState<T, U>(T id) where T : struct, Enum where U : struct, Enum
    {
        return RegisterState((int) (object) id, null, null, null, Enum.GetNames<U>().Length);
    }

    protected void UnregisterState(int id)
    {
        EntityState state = stateArray[id];
        stateArray[id] = null;
        states.Remove(state);
    }

    protected internal EntityState GetStateByID(int id)
    {
        return stateArray[id];
    }

    protected internal T GetState<T>() where T : struct, Enum
    {
        return (T) (object) CurrentStateID;
    }

    protected internal T GetSubState<T>() where T : struct, Enum
    {
        return (T) (object) GetStateByID(CurrentStateID).CurrentSubStateID;
    }

    protected internal (U id, V subid) GetState<U, V>()
        where U : struct, Enum
        where V : struct, Enum
    {
        U id = GetState<U>();
        V subid = GetSubState<V>();
        return (id, subid);
    }

    protected internal void SetCurrentStateID(int id, bool resetFrameCounter = true)
    {
        if (currentStateID != id)
        {
            EntityState lastState = CurrentState;
            lastState?.NotifyEnd();

            currentStateID = id;

            EntityState currentState = CurrentState;
            currentState?.NotifyStart(lastState, resetFrameCounter);
        }
    }

    protected internal void SetState<T>(T id, bool resetFrameCounter = true) where T : struct, Enum
    {
        SetCurrentStateID((int) (object) id, resetFrameCounter);
    }

    protected internal void SetSubState<T>(T id, bool resetFrameCounter = true) where T : struct, Enum
    {
        GetStateByID(CurrentStateID).SetCurrentSubStateID((int) (object) id, resetFrameCounter);
    }

    protected internal void SetState<U, V>(U id, V subid)
        where U : struct, Enum
        where V : struct, Enum
    {
        SetState(id);
        SetSubState(subid);
    }

    public bool IsTouching(Entity other)
    {
        return touchingEntities.Contains(other);
    }

    public bool Contains(Entity other)
    {
        return childs.Contains(other);
    }

    public bool IsParent(Entity entity)
    {
        if (entity == null)
            return false;

        Entity parent = this.parent;
        while (parent != null)
        {
            if (parent == entity)
                return true;

            parent = parent.parent;
        }

        return false;
    }

    public virtual Vector GetVector(VectorKind kind)
    {
        return kind switch
        {
            VectorKind.ORIGIN => Origin,
            VectorKind.HITBOX_CENTER => Hitbox.Center,
            _ => Vector.NULL_VECTOR
        };
    }

    public virtual Vector GetLastVector(VectorKind kind)
    {
        return kind switch
        {
            VectorKind.ORIGIN => LastOrigin,
            VectorKind.HITBOX_CENTER => GetLastBox(BoxKind.HITBOX).Center,
            _ => Vector.NULL_VECTOR
        };
    }

    protected abstract Box GetHitbox();

    protected virtual Box GetDeadBox()
    {
        return GetHitbox();
    }

    protected virtual Box GetTouchingBox()
    {
        return GetHitbox();
    }

    protected virtual void SetHitbox(Box hitbox)
    {
    }

    public virtual Box GetBox(BoxKind kind)
    {
        return kind == BoxKind.HITBOX ? Hitbox : Box.EMPTY_BOX;
    }

    public Box GetLastBox(BoxKind kind)
    {
        return lastBox[kind.ToIndex()];
    }

    public override int GetHashCode()
    {
        return index;
    }

    public override string ToString()
    {
        return $"{GetType().Name}[{Name}, {Origin}]";
    }

    // Mounted riders leave the combat partition. Only triggers that track
    // the rider independently should include them in their contact query.
    protected virtual bool TracksMountedPlayer => false;

    protected virtual bool CheckTouching(Entity entity)
    {
        if (TouchingKind == TouchingKind.VECTOR)
        {
            Vector v = entity.GetVector(TouchingVectorKind).RoundToFloor();
            for(int i=0;i<HitboxPartCount;i++)
                if(GetHitboxPart(i).RoundOriginToFloor().Contains(v))return true;
            return false;
        }

        return IntersectsHitboxes(entity);
    }

    internal void DoFrame()
    {
        try
        {
            OnFrame();
        }
        catch (EntityCapacityException) { /* Allocation was logged; skip this callback, keep other actors updating. */ }
    }

    protected virtual void OnFrame()
    {
        if (!Alive || MarkedToRemove)
            return;

        if (frameToKill > 0 && LifecycleFrame >= frameToKill)
        {
            frameToKill = -1;
            Kill();
            return;
        }

        bool offScreen = IsOffscreen(VectorKind.ORIGIN);
        if (offScreen && !wasOffScreen)
            OnOffScreen();

        wasOffScreen = offScreen;

        if (!Alive || MarkedToRemove)
            return;

        bool outOfLiveArea = !IsInLiveArea(VectorKind.ORIGIN);
        if (outOfLiveArea && !wasOutOfLiveArea)
            OnOutOfLiveArea();

        wasOutOfLiveArea = outOfLiveArea;

        if (!Alive || MarkedToRemove)
            return;

        if (AutomaticallyRetireOffscreen && KillOnOffscreen && FrameCounter >= MinimumIntervalToKillOnOffScreen && outOfLiveArea)
        {
            KilledOnOffscreen = true;
            Kill();
            return;
        }

        if (CheckTouchingEntities)
        {
            resultSet.Clear();
            var contactLayout = Engine.EntityLayout(this);
            if (contactLayout is { } layout)
            {
                var bounds = TouchingBox;
                foreach (var candidate in layout.ContactCandidates)
                    if (candidate != this && candidate.CheckTouchingEntities && !candidate.MarkedToRemove &&
                        (CheckTouchingWithDeadEntities || candidate.Alive) && !childs.Contains(candidate) &&
                        bounds.IsOverlaping(candidate.Hitbox)) resultSet.Add(candidate);
            }
            else Engine.partition.Query(resultSet, TouchingBox, this, childs, !CheckTouchingWithDeadEntities);

            if (TracksMountedPlayer && Engine.Player is { MountedVehicle: not null } rider &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(rider)))
                resultSet.Add(rider);

            foreach (var entity in touchingEntities)
            {
                bool touching = entity is not Sprite { IsWorldGeometry: true } && CheckTouching(entity);

                // A synthetic entry reports occupancy without running physical effects.
                // Hand it over exactly once when real contact begins.
                if (this is Triggers.BaseTrigger volume && volume.IsSimulatedContact(entity))
                {
                    if (resultSet.Remove(entity) && touching && entity.Alive && !entity.MarkedToRemove)
                        OnStartTouch(entity);
                }
                else if (!touching || !resultSet.Contains(entity))
                {
                    touchingEntities.Remove(entity);
                    OnEndTouch(entity);
                }
                else if (touching && (CheckTouchingWithDeadEntities || entity.Alive && !entity.MarkedToRemove))
                {
                    resultSet.Remove(entity);
                    OnTouching(entity);
                }

                if (!Alive || MarkedToRemove)
                    return;
            }

            foreach (Entity entity in resultSet)
            {
                // A synchronous callback can move both the volume and a
                // candidate. Only the layout that gathered them may admit them.
                if (!CheckTouchingEntities || this is Triggers.BaseTrigger &&
                    !ReferenceEquals(Engine.EntityLayout(this), contactLayout)) break;
                if (entity is not Sprite { IsWorldGeometry: true } && (CheckTouchingWithDeadEntities || entity.Alive && !entity.MarkedToRemove) && CheckTouching(entity))
                {
                    if (!Alive || MarkedToRemove)
                        return;

                    // A synchronous contact handler can move either participant
                    // after this pass has collected its candidates.
                    if (this is Triggers.BaseTrigger && !ReferenceEquals(Engine.EntityLayout(entity), contactLayout))
                        continue;

                    touchingEntities.Add(entity);
                    OnStartTouch(entity);

                    if (!Alive || MarkedToRemove)
                        return;
                }
            }
        }

        if (!Alive || MarkedToRemove)
            return;

        if (doThink)
            OnThink();

        if (Engine?.AwaitingMusicReturn(this) != true)
            CompleteThink();
    }

    internal void CompleteThink()
    {
        if (!Alive || MarkedToRemove)
            return;

        CurrentState?.DoFrame();

        FrameCounter++;
    }

    protected virtual void OnStartTouch(Entity entity)
    {
        StartTouchEvent?.Invoke(this, entity);
    }

    protected virtual void OnTouching(Entity entity)
    {
        TouchingEvent?.Invoke(this, entity);
    }

    protected virtual void OnEndTouch(Entity entity)
    {
        EndTouchEvent?.Invoke(this, entity);
    }

    internal void PreThink()
    {
        try
        {
            doThink = Alive && !MarkedToRemove && OnPreThink();
        }
        catch (EntityCapacityException) { doThink = false; }
    }

    protected virtual bool OnPreThink()
    {
        PreThinkEvent?.Invoke(this);
        return true;
    }

    protected virtual void OnThink()
    {
        ThinkEvent?.Invoke(this);
    }

    internal void PostThink()
    {
        if (this is Sprite { IsWorldGeometry: true }) return;
        try
        {
            OnPostThink();
        }
        catch (EntityCapacityException) { /* Optional spawn failed without stopping the simulation. */ }
    }

    protected virtual void OnPostThink()
    {
        PostThinkEvent?.Invoke(this);
    }

    [Input]
    public virtual void Kill()
    {
        if ((!Alive && !Spawning) || MarkedToRemove || !Factory.IsCurrent(this))
            return;

        MarkedToRemove = true;
        Engine.removedEntities.Add(this);

        if (this is Sprite sprite) sprite.ReleaseGeometry();
        OnDeath();
    }

    internal void Cleanup()
    {
        if (this is Sprite sprite) sprite.ReleaseGeometry();
        OnCleanup();
    }

    protected virtual void OnCleanup()
    {
        DetachHierarchy();
        touchingEntities.Clear();

        frameToKill = -1;
        currentStateID = -1;
        MarkedToRemove = false;
        Spawning = false;
        wasOffScreen = false;
        wasOutOfLiveArea = false;
    }

    public void KillOnNextFrame()
    {
        KillOnFrame(LifecycleFrame + 1);
    }

    public void KillOnFrame(long frameNumber)
    {
        frameToKill = frameNumber;
    }

    // A dormant placement can still require a camera contact to spawn.
    protected virtual bool ContactsEnabledByDefault => true;

    public virtual void Spawn()
    {
        if (!Factory.IsCurrent(this)) return;

        Direction = DefaultDirection;
        FrameCounter = 0;
        KilledOnOffscreen = false;
        SpawnFrame = LifecycleFrame;
        parentChangedDuringSpawn = false;
        Spawning = true;
        CheckTouchingEntities = ContactsEnabledByDefault || GetConfigurationValue(nameof(CheckTouchingEntities), false);
        frameToKill = -1;
        currentStateID = -1;
        MarkedToRemove = false;
        wasOffScreen = false;
        wasOutOfLiveArea = false;
        Engine.spawnedEntities.Add(this);
    }

    internal void NotifySpawn()
    {
        OnSpawn();
    }

    protected virtual void OnSpawn()
    {
        LastOrigin = Origin;

        FireSpawnOutput();
    }

    /// <summary>Ordinary entities emit synchronously. Controllers such as the
    /// Source relay can defer the same output without bypassing CLR listeners.</summary>
    protected virtual void FireSpawnOutput()
    {
        SpawnEvent?.Invoke(this);
    }

    internal void PostSpawn()
    {
        if (!MarkedToRemove)
            OnPostSpawn();
        if (!MarkedToRemove && this is Sprite { StartAsWorldGeometry: true } sprite)
            sprite.MoveToWorld();
    }

    protected virtual void OnPostSpawn()
    {
        Spawning = false;
        Alive = true;
        Dead = false;

        ApplyInitParams(postSpawn: true);

        UpdatePartition(true);
    }

    protected virtual void OnDeath()
    {
        DeathEvent?.Invoke(this);
    }

    protected virtual void OnVisible()
    {
        // TODO : Implement call to this and implement OnInvisible()
        VisibleChangedEvent?.Invoke(this);
    }

    protected virtual void OnOffScreen()
    {
    }

    protected virtual void OnOutOfLiveArea()
    {
    }

    public void BeginUpdate()
    {
        Updating = true;
    }

    public void EndUpdate()
    {
        Updating = false;
    }

    protected internal void UpdatePartition(bool force = false)
    {
        if (Updating || Index <= 0)
            return;

        if (CheckTouchingEntities && !Engine.IsInterfaceEntity(this))
            Engine.partition.Update(this, force);

        UpdateLastBoxes();
    }

    private void UpdateLastBoxes()
    {
        for (int i = 0; i < BOXKIND_COUNT; i++)
        {
            var kind = i.ToBoxKind();
            lastBox[i] = GetBox(kind);
        }
    }

    public virtual bool IsOffscreen(VectorKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return false;
        return !Engine.Camera.BoundingBox.RoundOriginToFloor().Contains(GetVector(kind).RoundToFloor());
    }

    public virtual bool IsOffscreen(BoxKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return false;
        return !CollisionChecker.HasIntersection(GetBox(kind).RoundOriginToFloor(), Engine.Camera.BoundingBox.RoundOriginToFloor());
    }

    public virtual bool IsInLiveArea(VectorKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return true;
        return Engine.Camera.LiveBoundingBox.RoundOriginToFloor().Contains(GetVector(kind).RoundToFloor());
    }

    public virtual bool IsInLiveArea(BoxKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return true;
        return CollisionChecker.HasIntersection(GetBox(kind).RoundOriginToFloor(), Engine.Camera.LiveBoundingBox.RoundOriginToFloor());
    }

    public virtual bool IsInSpawnArea(VectorKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return true;
        return Engine.Camera.SpawnBoundingBox.RoundOriginToFloor().Contains(GetVector(kind).RoundToFloor());
    }

    public virtual bool IsInSpawnArea(BoxKind kind)
    {
        if (Engine.IsInterfaceEntity(this)) return true;
        return CollisionChecker.HasIntersection(GetBox(kind).RoundOriginToFloor(), Engine.Camera.SpawnBoundingBox.RoundOriginToFloor());
    }

    public virtual void Place(bool respawnable = true, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        Respawnable = respawnable;
        SpawnOnNear = true;
        SpawnOnlyOnDirection = spawnOnlyOnDirection;

        initParams["Origin"] = Origin;

        UpdatePartition(true);
        if (SpawnOnCameraColumn)
            CameraEventSpawner.Ensure(Engine);
    }

    public virtual void Unplace()
    {
        Respawnable = false;
        SpawnOnNear = false;

        UpdatePartition(true);
    }

    public Direction GetHorizontalDirection(Vector pos)
    {
        return pos.X < Origin.X ? Direction.LEFT : Direction.RIGHT;
    }

    public Direction GetVerticalDirection(Vector pos)
    {
        return pos.Y < Origin.Y ? Direction.UP : Direction.DOWN;
    }

    public Direction GetDirection(Vector pos)
    {
        return GetHorizontalDirection(pos) | GetVerticalDirection(pos);
    }

    public Direction GetHorizontalDirection(Entity entity)
    {
        return GetHorizontalDirection(entity.Origin);
    }

    public Direction GetVerticalDirection(Entity entity)
    {
        return GetVerticalDirection(entity.Origin);
    }

    public Direction GetDirection(Entity entity)
    {
        return GetDirection(entity.Origin);
    }

    public static implicit operator EntityReference(Entity entity)
    {
        return entity?.reference;
    }
}
