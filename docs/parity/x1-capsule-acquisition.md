# X1 part-capsule acquisition component

`X1ArmorCapsuleAcquisitionControl` ports the ordinary part-acquisition sequence
at USA87:CCC9..CE3F. It is a device-free component, not a placed world capsule.
Outer contact, the rising body, Dr. Light/dialogue, graphics, reward overlays
and full original scheduler integration remain pending. Hadouken is a separate
program and is rejected by this controller.

The source receipt retains the pinned ROM SHA1, raw acquisition/pulse code and
all four stage-bound walkouts. Regenerate or verify with:

```powershell
python tools/parity/extract_x1_capsule_acquisition.py --rom XSharp/Assets/ROMs/ShittyDash.mmx
python tools/parity/extract_x1_capsule_acquisition.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

The sequence emits warmup20, charge255, recede128, outgoing-overlay wait30,
exit-pose wait30 and release delay60. The recede is a fixed counter, unlike
X3's overlay-state wait. Particles still advance on the charge/recede expiry
updates; those updates skip the palette clock. The palette base is160, not
X3's162 or chipD6. Particle allocation failure terminates the burst before
consuming RNG for that failed allocation. Emission offsets are `-16+(word&31)`
and `-24`; each burst has at most four successful allocations.

The walkouts use duration/held-byte pairs selected from86:D36B. This differs
from X3's duration/held-word format. The native byte maps Jump80, Shot40, Up08,
Down04, Left02 and Right01; the importer exposes semantic `Keys`. Chameleon's
stage2 script is empty. Including initialization, the component completes at
updates525/821/645/663 for stages2/4/5/8. These are scheduled actor updates,
not measured original NMI/PPU frames.

X1 and X3 share only the counter arithmetic whose source branches match:
`ArmorCapsulePulseClock`. Existing X3 serialized fields and nested public state
types are retained, along with its game-specific palette bases and outer clock.
No renderer, audio device, entity or ROM is needed to advance the new component.
The host must execute its boundary requests and own the actual scene.

The full engine suite passes5,508 tests with34 existing skips. Six added cases
cover all four complete timelines/byte inputs, per-update JSON and binary
continuation, allocation/RNG failure order, and invalid nested-state rejection.
Existing X3 pulse/acquisition tests cover the shared-counter regression.
The source regenerator checks cleanly. This does not prove original rendered
capsule parity or complete X1 capsule gameplay integration.

The component was committed before changing focus to the requested HUD-entity
menu architecture, so it can be continued without retaining uncommitted work.
