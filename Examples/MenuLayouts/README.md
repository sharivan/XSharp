# Entity-composed menu example

Load `example.menu.json` in a level's `OnLoaded` callback with
`engine.LoadMenuLayout(stream)`, or embed it in an asset assembly and call
`engine.LoadMenuLayoutAsset(assetPath)`. The background, labels and button are
real HUD entities. Pressing Shot sends a local Source-style output to the status
label. All resources must be declared while loading the level.

The example is a layout added to the current live stage. Use
`engine.Stage.GetMenuLayout("example").Active = false` to hide and stop it,
`Visible = false` to hide it while its entities keep updating, or
`UpdatesEnabled = false` to retain its drawing while stopping its local clock.
A game controller can stop gameplay independently through
`engine.Stage.Gameplay.UpdatesEnabled = false`.

For the full API, spatial hierarchy and current compatibility boundaries, see
[stage-layouts.md](../../docs/stage-layouts.md).

Existing HUD classes can be reused without deriving from `MenuHUD`, for example
`menu.Add<PlayerHealthHUD>(new { TargetName = "menu_health" })`. A gameplay HUD
already present in the stage can be moved with `menu.Attach(engine.HP)` and
returned with `menu.Detach(engine.HP)`. `menu.HUDs` includes these reused HUDs.
The reserved native equipment batch remains limited to its native component HUDs.
