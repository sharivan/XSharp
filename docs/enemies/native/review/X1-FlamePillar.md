# X1 Flame Pillar return

The revision in [the source receipt](../flame-pillar-source.json) integrates Y
in $82:825D..827C, including its fraction at $07. The return path at
$87:BECE..BEF2 advances animation and compares the unsigned difference of
whole Y words. On underflow, $87:BEE2 copies the base into $08..09. It
leaves $07 and the upward velocity at $1C..1D untouched. Waiting skips
integration. Emergence replaces the stored velocity with +$0100.

Starting at Y 1059 on open terrain, 64 rising updates reach 931.5. Returning
64 times reaches 1059.5, with a whole-pixel difference of zero. One more
return reaches 1061.5 and the reset restores 1059.5. The former assertion
of 1059 lost this fraction. The next rise reaches 932 on update 64 and
930 on update 65, then the following return resets to exactly 1059.

The review tests pin both source spans, exercise these two cycles and check
the engine exposes downward speed 2 while stationary during the repeat wait.
Warning and debris effects, campaign flags and full-stage playback remain
outside this static review.
