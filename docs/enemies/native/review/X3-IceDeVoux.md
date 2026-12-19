# Ice De Voux and the shared X3 event 29 controller

The local X3 USA source matches SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC
and the existing `x3/29-ice-de-voux` entry at `$07:E9EF`. The existing roster
selects Ice in stages 1 and 2 and Iwan elsewhere. Both use the same actions.

- `$07:EA01..EA77`, `$07:EB17..EB50` and `$07:ED38` select a falling start
  from placement bit 7 or wait for horizontal separation below 128. The
  30-update shake flips Y bit 1, then restores the exact hanging position.
- `$07:EB51..EC61` applies the strict speed test before `$02:D7C2`. The first
  landing defers the direction decision until the next dispatch. The split at
  direction 16 in `$04:D308` and `$06:B42C` includes vertical ties at 8 to 1.
  The next floor contact launches the bounce. The support test samples the
  map at Y + 19. Tile 3F selects the 120-count retirement path at `$07:EC62`.
- `$07:EAA8`, `$08:C098..C1D4` and `$06:E356` distinguish the 9 HP shell
  with contact damage 6 from the 10 HP core with damage 2. Both use damage row 02.
  The active receiver occupies one managed actor. Breaking the shell exposes
  the saved core HP. The next shell cannot heal the core.
- `$07:ECAB`, `$07:ED6E`, `$06:C2F5`, `$06:C305`, `$08:C0C0` and
  `$08:C1FF..C26E` drive the 48, 32 and 80 counts, four diagonal pieces
  at offsets of 288, and their 16-count settle after closing to within 10
  horizontal pixels. The incoming pieces use contact damage 2.

`X3IceDeVouxReviewTests.cs` exercises the placement, trigger, shake, fall,
aim boundaries, bounce, spike retirement, shell damage and regeneration,
and returning pieces. The Iwan tests cover the other stage selection and
initial speed overshoot. The previous generic controller held both variants idle.

This is a functional translation. Engine collision sweeps, damage callbacks,
offscreen lifetime and core destruction remain adapters. Native pool timing,
attached-shell slot exhaustion, concurrent hits, hanging decoration and impact
debris, exact drop behavior, and independent shell flicker are unverified.
The existing Idle, Move and Attack sequences and small piece frame 5 are
presentation approximations. No scene replay or visual parity is claimed.
