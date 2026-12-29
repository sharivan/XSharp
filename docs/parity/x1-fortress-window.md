# X1 first fortress, armor and companion during dialogue

The [entry controller](x1-fortress-armor.md) held the armor with a
zero pose timer. Its partner reached the standing pose but stayed on
that first image until the window changed. These omissions affect the
visible poses before the fight or the [carry](x1-fortress-carry.md).

The [CPU controls](../../tools/parity/test_x1_fortress_window.py) use
the USA 1.0 dispatches with supplied camera and window bytes. The
[controller tests](../../XSharp.Tests/X1FortressWindowTests.cs) cover
both progress values.

* At $83:E858 the armor selects a still pose with eight visits left.
  This timer stays at eight during the wait. When the scroll reaches
  the effective left edge, $83:E929 selects the pose again on first
  entry. The retry path preserves the existing image and timer. A
  second probe changes both fields before the match to distinguish
  those branches.
* The $66 companion with parameter eight moves to (2912,1422) without
  changing its fractions. On first entry it waits on image 32 for
  window state three. That transition leaves the timer at six.
  $88:D413 advances the two six-visit images on each subsequent wait
  for state four. State four reloads the first image and consumes one
  visit. A retry goes directly to this final wait.
* The final wait holds image 32 with five visits left until a separate
  signal changes the action. No new progress is inferred from the
  window alone.

These controls supply the dialogue states and partner signal. They
do not run the whole room, render the panel or test the placement
factory.
