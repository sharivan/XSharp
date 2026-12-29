using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using XSharp.Factories;
using XSharp.Serialization;
using XSharp.Util;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public class EntityFactory : IndexedNamedFactory<Entity>
{
    public class EntityEnumerator : IEnumerator<Entity>
    {
        private EntityFactory factory;

        public Entity Current
        {
            get;
            protected set;
        }

        object IEnumerator.Current => Current;

        protected internal EntityEnumerator(EntityFactory factory)
        {
            this.factory = factory;
            Current = null;
        }

        public bool MoveNext()
        {
            Current = Current == null ? factory.FirstEntity : Current.next;
            return Current != null;
        }

        public void Reset()
        {
            Current = null;
        }

        public void Dispose()
        {
            Current = null;
            GC.SuppressFinalize(this);
        }
    }

    private Entity[] entities;
    private EntityReference[] references;
    private BitSet freeEntities;
    private int count = 0;

    private EntityReference firstEntity = null;
    private EntityReference lastEntity = null;
    private int firstFreeEntityIndex;
    private bool restoringReferences;

    private Dictionary<string, EntitySet<Entity>> entitiesByTargetName;

    new public Entity this[int index]
    {
        get => entities[index];
        internal set => entities[index] = value;
    }

    public override IReadOnlyList<Entity> Items => entities;

    public override IReadOnlyList<IndexedNamedFactoryItemReference<Entity>> References => references;

    public Entity FirstEntity => firstEntity;

    public Entity LastEntity => lastEntity;

    public override int Count => count;

    internal EntityFactory()
    {
        entities = new Entity[MAX_ENTITIES];
        references = new EntityReference[MAX_ENTITIES];
        freeEntities = new BitSet(MAX_ENTITIES);

        entitiesByTargetName = [];

        firstFreeEntityIndex = 0;

        freeEntities.Complementary();
    }

    public override IEnumerator<Entity> GetEnumerator()
    {
        return new EntityEnumerator(this);
    }

    new public EntityReference GetReferenceTo(int index)
    {
        return (EntityReference) base.GetReferenceTo(index);
    }

    new public EntityReference GetReferenceTo(string name)
    {
        return (EntityReference) base.GetReferenceTo(name);
    }

    new public EntityReference GetReferenceTo(Entity entity)
    {
        return IsCurrent(entity) ? GetReferenceTo(entity.Index) : null;
    }

    new public EntityReference GetOrCreateReferenceTo(int index, Type fallBackEntityType, bool forceUseFallBackType = false)
    {
        // During restore a field may reference a later entity before its slot
        // is populated. The generic factory only sees occupied slots; repeatedly
        // creating placeholders there would orphan earlier handles. Removal
        // would then invalidate only the last one, allowing the others to bind
        // to an unrelated entity when that index is reused.
        if (restoringReferences && index >= 0 && index < references.Length && references[index] is not null)
            return references[index];
        return (EntityReference) base.GetOrCreateReferenceTo(index, fallBackEntityType, forceUseFallBackType);
    }

    new public EntityReference GetOrCreateReferenceTo(string name, Type fallBackEntityType, bool forceUseFallBackType = false)
    {
        return (EntityReference) base.GetOrCreateReferenceTo(name, fallBackEntityType, forceUseFallBackType);
    }

    public EntityReference<EntityType> GetReferenceTo<EntityType>(int index) where EntityType : Entity
    {
        EntityReference reference = GetReferenceTo(index);
        return reference is EntityReference<EntityType> referenceT ? referenceT : new EntityProxyReference<EntityType>(reference);
    }

    public EntityReference<EntityType> GetReferenceTo<EntityType>(string name) where EntityType : Entity
    {
        EntityReference reference = GetReferenceTo(name);
        return reference is EntityReference<EntityType> referenceT ? referenceT : new EntityProxyReference<EntityType>(reference);
    }

    public EntityReference<EntityType> GetReferenceTo<EntityType>(EntityType item) where EntityType : Entity
    {
        EntityReference reference = GetReferenceTo((Entity) item);
        return reference is EntityReference<EntityType> referenceT ? referenceT : new EntityProxyReference<EntityType>(reference);
    }

    public EntityReference Create(Type type, dynamic initParams) => CreateCore(type, (object)initParams, optional: false);

    private EntityReference CreateCore(Type type, dynamic initParams, bool optional)
    {
        if (Count >= MAX_ENTITIES)
        {
            string message = $"Cannot create '{type?.Name}': the entity list is full ({Count}/{MAX_ENTITIES}).";
            BaseEngine.Engine.LogWarning(message, "EntityFactory");
            if (optional) return null;
            throw new EntityCapacityException(message);
        }

        if (!type.IsAssignableTo(typeof(Entity)))
            throw new ArgumentException($"Type '{type}' is not a derived class from Entity class.");

        if (type.IsAbstract)
            throw new ArgumentException($"Type '{type}' is abstract.");

        if (optional && !BaseEngine.Engine.CanSpawnOptionalEntity(type)) return null;
        BaseEngine.Engine.CallPrecacheAction(type);

        int index = firstFreeEntityIndex;
        var entity = (Entity) Activator.CreateInstance(type);
        var reference = GetOrCreateReferenceTo(index, type);

        entity.Index = index;
        entity.reference = reference;
        entities[index] = entity;
        references[index] = reference;
        freeEntities.Reset(index);

        LastEntity?.next = GetReferenceTo(entity);

        entity.previous = lastEntity;
        entity.next = null;

        firstEntity ??= reference;
        lastEntity = reference;

        if (entity.Name is not null and not "")
            itemsByName.Add(entity.Name, index);

        if (entity.TargetName is not null and not "")
        {
            if (!entitiesByTargetName.TryGetValue(entity.TargetName, out var entitySet))
            {
                entitySet = [];
                entitiesByTargetName.Add(entity.TargetName, entitySet);
            }

            entitySet.Add(entity);
        }

        count++;
        firstFreeEntityIndex = freeEntities.FirstSetBit();
        if (firstFreeEntityIndex == -1)
            firstFreeEntityIndex = MAX_ENTITIES;

        BaseEngine.Engine.InheritEntityLayout(entity);
        entity.NotifyCreate();
        entity.Initialize(initParams);
        entity.ResetFromInitParams();
        entity.NotifyCreated();

        if (entity.CheckTouchingEntities && !BaseEngine.Engine.IsInterfaceEntity(entity))
            BaseEngine.Engine.partition.Insert(entity);

        return reference;
    }

    public EntityReference<T> Create<T>(dynamic initParams) where T : Entity, new()
    {
        return (EntityReference<T>) Create(typeof(T), initParams);
    }

    public EntityReference<T> Create<T>() where T : Entity, new()
    {
        return Create<T>(null);
    }

    /// <summary>Decline a full pool or an unprepared declaration before taking a slot.</summary>
    public bool TryCreate<T>(out EntityReference<T> reference, object initParams = null) where T : Entity, new()
    {
        reference = (EntityReference<T>) CreateCore(typeof(T), initParams, optional: true);
        return reference is not null;
    }

    // A rewind can replace this index with a different instance. Old objects
    // retain their index for lookup but no longer own the slot or its queues.
    internal bool IsCurrent(Entity entity) =>
        entity is not null && (uint)entity.Index < (uint)entities.Length && ReferenceEquals(entities[entity.Index], entity);

    internal void Remove(Entity entity)
    {
        if (!IsCurrent(entity)) return;
        BaseEngine.Engine.ForgetHUDLayout(entity);
        if (entity.CheckTouchingEntities)
            BaseEngine.Engine.partition.Remove(entity);

        int index = entity.Index;
        string name = entity.Name;
        string targetName = entity.TargetName;

        var reference = GetReferenceTo(entity);
        var next = entity.next;
        var previous = entity.previous;

        if (next is not null)
            ((Entity) next).previous = previous;

        if (previous is not null)
            ((Entity) previous).next = next;

        if (reference == firstEntity)
            firstEntity = next;

        if (reference == lastEntity)
            lastEntity = previous;

        entities[index] = null;
        references[index] = null;
        freeEntities.Set(index);
        reference.Unset();

        if (name is not null and not "")
            itemsByName.Remove(entity.Name);

        if (targetName is not null and not "" && entitiesByTargetName.TryGetValue(targetName, out var entitySet))
        {
            entitySet.Remove(entity);
            if (entitySet.Count == 0)
                entitiesByTargetName.Remove(targetName);
        }

        entity.Index = -1;
        entity.reference = null;
        count--;

        if (index < firstFreeEntityIndex)
            firstFreeEntityIndex = index;
    }

    internal void Clear()
    {
        for (int i = 0; i < entities.Length; i++)
        {
            var entity = entities[i];
            if (entity != null)
            {
                if (entity is Logical.LogicScript script)
                    script.ReleaseRuntime();
                foreach (var child in entity.childs)
                    child.parent = null;

                entity.childs.Clear();
                entities[i] = null;
            }

            var reference = references[i];
            if (reference is not null)
            {
                reference.Unset();
                references[i] = null;
            }
        }

        itemsByName.Clear();
        entitiesByTargetName.Clear();
        BaseEngine.Engine.partition.Clear();

        freeEntities = new BitSet(MAX_ENTITIES);
        freeEntities.Complementary();
        firstFreeEntityIndex = 0;
        count = 0;
        firstEntity = null;
        lastEntity = null;
    }

    protected override DuplicateItemNameException<Entity> CreateDuplicateNameException(string name)
    {
        return new DuplicateEntityNameException(name);
    }

    protected override void SetItemFactory(Entity entity, IndexedNamedFactoryItemReference<Entity> reference)
    {
    }

    protected override void SetItemIndex(Entity entity, IndexedNamedFactoryItemReference<Entity> reference, int index)
    {
        entity.Index = index;
        ((EntityReference) reference).TargetIndex = index;
    }

    protected override void SetItemName(Entity entity, IndexedNamedFactoryItemReference<Entity> reference, string name)
    {
        entity.name = name;
    }

    protected override bool CanChangeName(Entity entity)
    {
        return entity.Alive;
    }

    internal void UpdateEntityName(Entity entity, string name)
    {
        UpdateItemName(entity, name);
    }

    internal void UpdateEntityTargetName(Entity entity, string targetName)
    {
        string oldTargetName = entity.TargetName;
        if (oldTargetName == targetName)
            return;

        if (oldTargetName != null && entitiesByTargetName.TryGetValue(oldTargetName, out var oldSet))
        {
            oldSet.Remove(entity);
            if (oldSet.Count == 0)
                entitiesByTargetName.Remove(oldTargetName);
        }

        entity.targetName = targetName;
        if (string.IsNullOrEmpty(targetName))
            return;

        if (!entitiesByTargetName.TryGetValue(targetName, out var entitySet))
        {
            entitySet = [];
            entitiesByTargetName.Add(targetName, entitySet);
        }
        entitySet.Add(entity);
    }

    public IEnumerable<Entity> GetEntitiesByTargetName(string targetName)
    {
        if (entitiesByTargetName.TryGetValue(targetName, out var entitySet))
            return entitySet;

        return null;
    }

    protected override Type GetDefaultItemReferenceType(Type itemType)
    {
        return itemType == typeof(Entity) ? typeof(EntityReference) : typeof(EntityReference<>).MakeGenericType(itemType);
    }

    public override void Deserialize(ISerializer input)
    {
        foreach (var script in this.OfType<Logical.LogicScript>())
            script.ReleaseRuntime();
        base.Deserialize(input);

        var serializer = (EngineBinarySerializer) input;

        if (entities == null)
            entities = new Entity[MAX_ENTITIES];
        else
            Array.Clear(entities);

        var previousReferences = references;
        references = new EntityReference[MAX_ENTITIES];

        // Allocation is derived from restored occupancy. Keeping the live bitmap leaks future allocations
        // into a rewind, changing newly spawned IDs or even reusing a restored entity's occupied slot.
        freeEntities = new BitSet(MAX_ENTITIES);
        freeEntities.Complementary();
        entitiesByTargetName.Clear();

        restoringReferences = true;
        try
        {
            count = serializer.ReadInt();
            for (int i = 0; i < count; i++)
            {
                var entity = (Entity) serializer.ReadObject(false, true);
                entities[entity.index] = entity;
                freeEntities.Reset(entity.index);
                references[entity.index] = GetOrCreateReferenceTo(entity.index, entity.GetType());
            }

            int countByTargetName = serializer.ReadInt();
            for (int i = 0; i < countByTargetName; i++)
            {
                string targetName = serializer.ReadString();
                var entitySet = new EntitySet<Entity>();
                entitiesByTargetName.Add(targetName, entitySet);
                entitySet.Deserialize(serializer);
            }

            _ = serializer.ReadInt(); // Retain the stream layout; rebuild this derived cache with the occupancy bitmap.
            firstFreeEntityIndex = freeEntities.FirstSetBit();
            if (firstFreeEntityIndex == -1)
                firstFreeEntityIndex = MAX_ENTITIES;
            firstEntity = serializer.ReadEntityReference();
            lastEntity = serializer.ReadEntityReference();

            if (ReferenceEquals(BaseEngine.Engine?.Entities, this))
                BaseEngine.Engine.RebindFactoryReferences();
        }
        finally
        {
            restoringReferences = false;
            if (previousReferences != null)
                foreach (var reference in previousReferences)
                    reference?.Unset();
        }

        // A trigger may precede or follow its occupants in the snapshot.
        foreach (var entity in entities)
            if (entity is Triggers.BaseTrigger trigger)
                trigger.RestoreContactIndex(this);
    }

    public override void Serialize(ISerializer output)
    {
        base.Serialize(output);

        var serializer = (EngineBinarySerializer) output;

        serializer.WriteInt(count);
        foreach (var entity in entities)
        {
            if (entity != null)
                serializer.WriteObject(entity, false, true);
        }

        serializer.WriteInt(entitiesByTargetName.Count);
        foreach (var entry in entitiesByTargetName)
        {
            serializer.WriteString(entry.Key);
            entry.Value.Serialize(serializer);
        }

        serializer.WriteInt(firstFreeEntityIndex);
        serializer.WriteEntityReference(firstEntity);
        serializer.WriteEntityReference(lastEntity);
    }

    protected override void SetReferenceTo(int index, IndexedNamedFactoryItemReference<Entity> reference)
    {
        references[index] = (EntityReference) reference;
    }

    protected override void SetReferenceTo(string name, IndexedNamedFactoryItemReference<Entity> reference)
    {
        if (itemsByName.TryGetValue(name, out int index))
            references[index] = (EntityReference) reference;
    }

    public void FireInput(string targetName, string inputName, params object[] args)
    {
        BaseEngine.Engine.EntityOutputs.FireInput(targetName, inputName, args);
    }

    public void RegisterOutput(string targetName, string outputName, Delegate action)
    {
        BaseEngine.Engine.EntityOutputs.RegisterOutput(targetName, outputName, action);
    }
}
