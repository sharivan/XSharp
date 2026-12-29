# X2 Hunter room exits and messages

The [entrance panels](x2-hunter-panels.md) and their [campaign assignment](x2-hunter-rooms.md) do not describe the openings left when a Hunter departs. The room controller at $04:B793 eventually calls $04:BDFE. That routine uses the current stage to select two pairs of camera limits at $06:CF99 and $06:CFBD, then selects the foreground program through $06:D007. The right and bottom limits describe the top left of the screen. The managed bounds include one full 256 by 224 viewport.

The eight programs write 6, 6, 3, 9, 12, 9, 6 and 9 map cells in stage order. The stage three marker is type 1 and uses a separate eight-cell entrance at $29:D34F. The build reads the original strip lengths, direction and map pointers locally. The loader validates the complete resource before making any camera range or cells available.

The Hunter messages share the existing capsule and fortress text window. The six introductions use $1A through $1F. The three parts use $2D through $2F. A full effect pool leaves the request pending at the caller. Once a message is open another request returns the existing owner. Cleanup releases the slot one visit after the window clears its busy bit. The build reads only these additional programs from the local image.

## Evidence and remaining checks

- `test_x2_hunter_dispatch.py` executes the stage three marker and all eight room exits. It compares every foreground write with the decoded map program. It also changes the assignment during loading and fills the object pool. The graphics request keeps the initial selection and the later body allocation reads the current selection.
- `X2HunterSceneTests` covers the camera bounds, the nine foreground programs, the nine message requests and adjacent rejected selectors. Before the extension all nine requests threw an argument error.
- These checks exercise the data and the window separately. Live room actors, camera motion, map application, sprite order and complete visual playback need independent checks.
