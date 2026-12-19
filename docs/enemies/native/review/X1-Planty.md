# Planty body and proximity

The local X1 USA controller at $81:C255..C422 matches the Planty SHA-256 in
[direct-control-source.json](../direct-control-source.json). The supplied
Planty animation metadata includes both rectangles at $86:C5E3 and $86:C5E7.

- Hidden entry ($81:C2D1) clears the body pointer. The proximity check
  ($81:C407) temporarily substitutes a separate box centered 31 pixels above
  the actor with radii 59 and 44. The shared test at $84:9C0E accepts equal
  pixel edges. The previous half-open comparison missed this boundary.
- Opening flag 2 ($81:C30A) installs the body centered at (-1,-5) facing
  left with radii 6 and 12. The actor previously exposed its generic art
  rectangle and accepted shots before this marker. Facing mirrors the box.
- Closing flag 2 ($81:C37E) requests debris. Contact used to stop here even
  though the body pointer survives until the next hidden entry.

The Planty cases in X1PlantyReviewTests.cs probe the right edge and a full
single-emission controller cycle. With a target in range from spawn, selector
0 activates the body on update 70. Selector 1 emits one linked Iworm on 83.
After the target leaves, selector 4 processes its debris marker on 198 and
the next hidden entry removes the body on 203. Counts use the existing
script durations and one controller call per update. The child is inspected
at allocation. Its subsequent movement, slot pressure, cosmetic debris and
whole-scene timing remain outside these checks.
