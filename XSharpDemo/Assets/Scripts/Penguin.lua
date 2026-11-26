-- Level-local logic. Only the explicit engine.call capabilities are available.
local function patch_panel(scene, column, maps)
    for row = 1, #maps do
        engine.call("set_foreground_map", scene * 256 + column * 16,
            256 + (6 + row) * 16, maps[row])
    end
end

local function patch_door(second, maps)
    if engine.call("scene_columns") <= 30 then return end
    local scene = second and 29 or 28
    patch_panel(scene, 15, maps)
    patch_panel(scene + 1, 0, {0x177, 0x1B0, 0x20B})
end

function OnBossDoorOpening(second)
    patch_door(second, second and {0x176, 0x207, 0x20F} or {0x177, 0x1B0, 0x20B})
end

function OnBossDoorClosed(second)
    if engine.call("scene_columns") <= 30 then return end
    local scene = second and 29 or 28
    patch_panel(scene, 15, {0x172, 0x173, 0x174})
    patch_panel(scene + 1, 0, {0x172, 0x173, 0x174})
end
