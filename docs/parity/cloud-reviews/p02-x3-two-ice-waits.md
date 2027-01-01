# X3 detached ice shares the fragment wait

After [airborne recoil](p02-x3-recoil-sweep.md), the dry parent and the
detached ice can both occupy a weapon slot in routine 10, phase zero.
Each call to $01:BD2A samples $0A82 before effects move. With a positive
count each costs 220 clocks and preserves its own timer. The zero case
costs 258 and advances both phases. That transition remains outside
the projection. On the waiting child the receiver sees a nonzero +$30
after expiry, impact or reflection. The isolated probes check the three
values 10, 1 and 8 and the separate parent lock of 180.

The first estimate overcharged both left dash entries by 60 clocks.
The player can retain two slots in +$7D after the firing timer in +$50
has expired. The dash now checks the incoming firing state separately.
The CPU tests exercise the negative, active and underflow paths.
Underflow in the middle of this action remains outside admission.

All 67 newly tested visits were unpriced. At 3223 the result is
140,126 CPU clocks, 3,681 device clocks and eight records. At 3262
it is 111,876, 1,901 and three. All 3,635 earlier estimates and the
21 holds are unchanged. Of 5,481 ordinary visits 3,702 match on all
three measures and 1,779 remain unpriced, including the hit at 3191.
