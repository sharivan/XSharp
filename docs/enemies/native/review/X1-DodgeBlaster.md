# X1 Dodge Blaster vertical targeting

The X1 USA source matches the SHA-1 in `docs/enemies/native/direct-control-source.json`.
The dodge branch at `$82:9A51` subtracts the integer Y positions before testing
the sign and a strict 32-pixel range. Equal rows choose script 2. The normal
tracking branch at `$82:9A92` moves first and then compares those integer rows
against a strict four-pixel limit for script 1. The body retains subpixel motion.

Previously a body at Y 100.25 could dodge a shot from Y 132, and could begin
charging at Y 100.75 against Y 104. In both cases the integer difference is
still at the excluded boundary. The regression covers both edges, equal-row
direction, entry frames and the sixteen dodge ticks. It uses the existing wall
fixture and the player shooting flag. The original firing signal, wall collision,
projectile contact order and whole-stage timing still need independent validation.
