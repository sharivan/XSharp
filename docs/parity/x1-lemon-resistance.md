# X1 Buster contact with a resistant target

At $84:9B43 a normal or dash shot can record a contact without taking
health from its target. The first failed engine tests found X = 0 in
the retained word where the original reported 98, and an exclusion count
of zero where the reflection required one.

The two coordinates at +$33 and +$35 survive a miss. A contact writes
the computed point even when the target is invincible. An ordinary
damage response can terminate the shot, including a response with zero
damage. A reflecting target selects a different transition. The shot
keeps its incoming velocity through the receiver's turn, then spends
one shot turn at the contact setting the outgoing velocity. That turn
also changes the exclusion count from one to two. The following visit
moves the shot without restoring the usual horizontal acceleration.

[The CPU controls](../../tools/parity/test_x1_lemon_resistance.py) use
two weapon selectors, adjacent hit positions, a miss and three target
responses. [The engine checks](../../XSharp.Tests/X1LemonResistanceTests.cs)
exercise the Igloo and two shots against an invincible target. These
checks cover the contact, the retained fields and the next motion. They
leave full-scene sprite priority and projectile lifetimes to the stage
replay.
