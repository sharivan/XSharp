# Overdrive Ostrich sprite coordinates

The source is the existing `XSharp/Assets/Sprites/Enemies/Bosses/X2/Overdrive Ostrich.png` (1080 x 780, SHA-256 `cab0466dbe874375c14eb994c4050fe69e0fe3754731868886012c673d192280`). This proposal only describes rectangles and anchors. It contains no image data.

## Adapter

- Use `OverdriveAtlas.Body(body.Frame)` for group 0x49. The current controller calls the image index `Frame`. The animation program number is `Script`.
- Use `OverdriveAtlas.Blade(blade.Frame)` for group 0x4B frames 0-20. Apply `blade.FlipY` to the vertical shot and impact when set. Frames 6-8 precede 0-5 on the sheet.
- Use `OverdriveAtlas.Runner(runner.Group, runner.Frame, runner.Scale)` only when visible. The two-argument overload uses the initial scale 0x2A00. A visible trail uses `Runner(0x4B, runner.TrailFrame)`, even after the primary runner enters group 0x4A. The inactive runner has no valid group.
- Each cut is an unscaled, half-open rectangle. Place its upper-left edge at actor origin minus hotspot. The base direction is left, with frontal poses kept in the same convention. For horizontal reflection use `actor.Right != cut.Right` and `cut.Width - cut.HotspotX`. Vertical reflection uses `cut.Height - cut.HotspotY`.
- The entire PNG is opaque. Key RGB `5C8BB1` to transparency. The printed body swatch gives the other 15 RGB entries in this order, `E0E0E0 403850 F8C000 F88000 D85800 E8C858 A87828 785000 5040B0 5868E8 A0A0A0 00F840 00C828 009018 302820`. The colored runner uses this palette. The silhouettes only use `303030`. Blade colors are `D03860 D04870 D85880 D86890 E088B0 E8A0C0 F0C0D8 F8F8F8`. A single 16-entry body palette would omit these nine accessory colors.

## Evidence and limits

The controller's group 0x49 programs define the active sequence and release markers. Matching those indices to the unlabelled poses uses sheet order, repeated cells, feet, body landmarks and the two launch offsets. In particular, the first hop uses 19/21 then 10-12, the alternate hop uses 13/15 then 16-18. The two labelled alternatives use the sheet's "In-game" cells. The separate "Fixed" cells, palette examples, prototype and loose tiles are excluded.

The flat-floor convention from the host terrain review puts the last occupied row at Y+34 in the normal and running probes. The landing poses of the airborne hop use Y+25. Corresponding grounded hotspots are height minus 35 or 26. The other airborne frames share head or body landmarks so that leg extension need not move the whole sprite. The X anchors, aerial offsets, exact phase of the run, first leg of the hop, turn order and recovery frame 48 remain visual estimates. Frame 48 uses the crouch on the first row, which matches frame 35 on the fifth row. Frames 14 and 20 do not occur in the supplied programs and alias 15 and 21. Frame 24 belongs to program 6, which the current controller never selects, and aliases the held call. No native per-tile offsets or live scene comparisons were used.

Group 0x4B uses the six small silhouettes (21-26). Group 0x4A uses the first three colored cells for images 0-2 and the remaining seven for image 3. This is a discrete approximation of the runner's scale. The overload selects the nearest supplied height to `71 * 0x1000 / scale` from 28, 31, 36, 42, 51, 63 and 71 pixels. Do not apply the same scale again. The blade rectangles use a common Y anchor within each row. Exact native registration and timing of these art cells remain unverified.

Read-only checks on this PNG covered all 51 body entries, 21 blade entries, six silhouettes and ten colored runner entries. Every rectangle stays inside the source, contains only the expected palette and key, touches foreground on all four edges and has empty adjacent rows and columns along those edges. The body programs reference 49 distinct indices, all covered. These are local metadata checks. No render, build, emulator capture or graphics ROM was used.
