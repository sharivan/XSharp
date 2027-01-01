# P02. Final growth cells and standing ice

The resident ordinary shield can keep an image in the sprite
queue after it stops moving. Three component counts on sheet
$10 were missing, so the live sweep declined any visit that
required those images. The last two growth cells have eleven
components each. The standing image has seven.

`X3CatfishSpriteRowsTests` compares the counts, clipping and
device cost against the supplied source at every vertical
origin from −64 through 287 on all four axis combinations.
That adds 4,224 comparisons. The 16-pixel components keep
their own mirrored top edges.

The two close returns at 1514 and 1536 had no estimate in
the [ice cue build](p02-x3-ice-cues.md). Their CPU work now
matches 256,968 and 268,974 master cycles. Of 143 newly
supported visits, 132 have exact CPU costs. The remaining
eleven are conservative. All 398 previous estimates are
unchanged. The unassisted pass now has 530 exact CPU budgets
and 541 exact CX4 budgets and record counts in 541 projected
visits. It preserves all 21 holds. Another 4,940 visits
remain outside this projection.
