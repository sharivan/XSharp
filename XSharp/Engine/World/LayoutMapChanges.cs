using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.World;

public abstract partial class Layout
{
    /// <summary>Break one placed metatile using its prepared successor. Shared
    /// scene/block templates, neighboring placements and asset caches stay intact.</summary>
    public bool TryBreakMap(Vector position)
    {
        if (position.X < 0 || position.Y < 0 || position.X >= Width || position.Y >= Height)
            return false;
        Map map = GetMapFrom(position);
        if (map?.CollisionData != CollisionData.BREAKABLE || covers.ContainsKey(GetMapCellFromPos(position)))
            return false;
        SetMapLocal(position, map.BrokenReplacement);
        return true;
    }
    private sealed record MapChange(int Row, int Col, int Map)
    {
        // Old saves have no ownership information. Treat those entries as edits.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool WeaponVariant { get; init; }
    }
    private readonly Dictionary<Cell, Scene> originalPatchScenes = [];
    private readonly Dictionary<Cell, Block> localPatchBlocks = [];
    private readonly Dictionary<Cell, (int Map, bool WeaponVariant)> mapChanges = [];
    private readonly List<Scene> patchScenePool = [];
    private readonly List<Block> patchBlockPool = [];
    private int usedPatchScenes, usedPatchBlocks;

    /// <summary>Changes one placed map without changing shared scene/block templates.
    /// Reuses prepared maps and tiles; it never loads an asset or reads a ROM.
    /// SetMap retains its existing template-editing semantics.</summary>
    public void SetMapLocal(Vector position, Map map) => SetTrackedMap(position, map, false);

    private void SetTrackedMap(Vector position, Map map, bool weaponVariant)
    {
        Cell mapCell = GetMapCellFromPos(position);
        if (position.X < 0 || position.Y < 0 || mapCell.Row < 0 || mapCell.Col < 0 || mapCell.Row >= MapRowCount || mapCell.Col >= MapColCount)
            throw new ArgumentOutOfRangeException(nameof(position));
        if (map != null && !ReferenceEquals(GetMapByID(map.ID), map))
            throw new ArgumentException("The replacement map must belong to this layout.", nameof(map));

        if (covers.TryGetValue(mapCell, out var cover))
            cover.Underlay = map;
        else
            WriteLocalMap(position, map);
        mapChanges[mapCell] = (map?.ID ?? -1, weaponVariant);
    }

    internal void SelectWeaponVariant(Vector position, Map original, Map alternate, bool active)
    {
        // An explicit edit owns this cell even when it writes the same ID.
        var cell = GetMapCellFromPos(position);
        if (active)
        {
            if (!mapChanges.ContainsKey(cell) && ReferenceEquals(GetUnderlyingMap(position), original))
                SetTrackedMap(position, alternate, true);
            return;
        }

        // A saved marker alone never selects a map. Require the package's
        // replacement pair and the original scene beneath this placement.
        if (!mapChanges.TryGetValue(cell, out var change) || !change.WeaponVariant ||
            change.Map != alternate.ID || !ReferenceEquals(GetUnderlyingMap(position), alternate)) return;
        var sceneCell = GetSceneCellFromPos(position);
        if (!originalPatchScenes.TryGetValue(sceneCell, out var scene) ||
            !ReferenceEquals(scene?.GetMapFrom(position - GetSceneLeftTop(sceneCell)), original)) return;
        SetMapLocal(position, original);
        mapChanges.Remove(cell);
    }

    private void WriteLocalMap(Vector position, Map map)
    {
        Cell sceneCell = GetSceneCellFromPos(position);
        Scene scene = scenes[sceneCell.Row, sceneCell.Col];
        bool newScene = !originalPatchScenes.ContainsKey(sceneCell);
        bool tessellate = false;
        if (newScene)
        {
            originalPatchScenes.Add(sceneCell, scene);
            tessellate = scene?.Tessellated ?? Engine.LevelAssetsPrecached;
            Scene copy = usedPatchScenes < patchScenePool.Count ? patchScenePool[usedPatchScenes] : AddPatchScene();
            usedPatchScenes++;
            copy.CopyBlocksForLocalPatch(scene);
            scene = scenes[sceneCell.Row, sceneCell.Col] = copy;
        }

        Cell blockCell = GetBlockCellFromPos(position);
        Vector inScene = position - GetSceneLeftTop(sceneCell);
        if (!localPatchBlocks.TryGetValue(blockCell, out Block block))
        {
            Block source = scene.GetBlockFrom(inScene);
            block = usedPatchBlocks < patchBlockPool.Count ? patchBlockPool[usedPatchBlocks] : AddPatchBlock();
            usedPatchBlocks++;
            if (source == null)
                Array.Clear(block.maps);
            else
                Array.Copy(source.maps, block.maps, block.maps.Length);
            localPatchBlocks.Add(blockCell, block);
            Cell local = Scene.GetBlockCellFromPos(inScene);
            scene[local.Row, local.Col] = block;
        }
        scene.SetMap(inScene, map);
        if (newScene && tessellate)
            scene.Tessellate();
    }

    private Scene AddPatchScene()
    {
        Scene scene = AddScene();
        patchScenePool.Add(scene);
        return scene;
    }
    private Block AddPatchBlock()
    {
        Block block = AddBlock();
        patchBlockPool.Add(block);
        return block;
    }

    /// <summary>Small, deterministic state containing placed cells and existing map IDs, never graphics.</summary>
    internal string CaptureMapChanges()
    {
        return JsonSerializer.Serialize(mapChanges
        .OrderBy(pair => pair.Key.Row).ThenBy(pair => pair.Key.Col)
        .Select(pair => new MapChange(pair.Key.Row, pair.Key.Col, pair.Value.Map)
        {
            WeaponVariant = pair.Value.WeaponVariant
        }).ToArray());
    }

    internal void RestoreMapChanges(string state)
    {
        var changes = JsonSerializer.Deserialize<MapChange[]>(state) ?? throw new InvalidDataException("Missing placed-map state.");
        if (changes.Length > checked(MapRowCount * MapColCount))
            throw new InvalidDataException("Placed-map state exceeds the layout.");
        var cells = new HashSet<Cell>();
        foreach (var change in changes)
            if (change == null || change.Row < 0 || change.Col < 0 || change.Row >= MapRowCount || change.Col >= MapColCount ||
                change.Map < -1 || change.Map >= mapList.Count || !cells.Add(new Cell(change.Row, change.Col)))
                throw new InvalidDataException("Invalid or duplicate placed-map state.");
        ResetMapChanges();
        foreach (var change in changes)
            SetTrackedMap((change.Col * MAP_SIZE, change.Row * MAP_SIZE),
                change.Map < 0 ? null : GetMapByID(change.Map), change.WeaponVariant);
    }

    internal void ResetMapChanges()
    {
        foreach (var (cell, original) in originalPatchScenes)
            scenes[cell.Row, cell.Col] = original;
        // Reuse derived nodes on subsequent restores, preserving registry IDs and bounding memory.
        foreach (var scene in patchScenePool)
            scene.CopyBlocksForLocalPatch(null);
        ClearGeometry();
        originalPatchScenes.Clear();
        localPatchBlocks.Clear();
        mapChanges.Clear();
        usedPatchScenes = usedPatchBlocks = 0;
    }

    private void ClearMapChangeTracking()
    {
        ClearGeometry();
        originalPatchScenes.Clear();
        localPatchBlocks.Clear();
        mapChanges.Clear();
        patchScenePool.Clear();
        patchBlockPool.Clear();
        usedPatchScenes = usedPatchBlocks = 0;
    }
}
