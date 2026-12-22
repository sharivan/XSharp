# Hotareeca, X3 event 42

Reviewed the supplied USA revision B226F7EC59283B05C1E276E2F433893F45027CAC,
packet `x3/42-hotareeca`, and the Hotareeca spans in
[projectile-source.json](../projectile-source.json).

The actor starts at the end of the scripted rise. Its placement represents
the original room's Y = $0570 line. The signed 30 countdown at $3D:F957
enters combat on update 31. $3D:F9B1..FB5D moves first, then changes stored
velocity. This includes the height bands, 127 timer, hovering and turn
marker. $06:C8EA..C927 supplies shot counts, depth thresholds and bobbing.
Body scripts 01 and 02 at $3F:AF8B advance every four updates. The shared
sheet also supplies the hit and projectile poses.

$3D:FB62..FBA0 alternates three guided shots and six ballistic shots.
Each volley waits 30 updates with no live shots, then another 30 per
attempt. Only a successful allocation advances the index at $3D:FC75.
The encounter begins with guided fire for the default starting state.
The managed owner tracks its own shots in place of the room-global counter.

Projectile $30 ($3D:FCEA..FF1D) starts 56 pixels above the owner. Guided
shots use $04:D308, $06:B42C, $02:E11F and $06:E18E for aim, steering
and speed. Alignment or expiry commits the shot to its doubled-speed
course. Ballistic shots use $06:F3B7 and $02:D6F8. Horizontal braking
starts after the gravity update crosses the signed threshold at $3D:FEF8.

The focused Hotareeca regressions cover entry timing, position and stored
velocity, animation, both volleys, the live-shot gate, guided steering and
lock, owner cleanup and ballistic braking.

## Original projectile records

$3D:FC75 reserves one of eight shared projectile records. A rejected
request preserves the current index for the next 30-count attempt.
$3D:FD14 initializes the shot without a movement tick. Both variants
retain the record fractions and use receiver 02. Ballistic shots move
before $3D:FDE3 checks the 32-pixel submission margin. A failed draw
retires the projectile silently. $3D:FE0C permits a guided shot to turn
back after leaving the window.

The encounter writes state 04 to $1F54 on defeat at $3D:F9E4. The engine
signals its surviving shots before removing their owner. Both handlers
explode on defeat or lethal contact, then release the record at $3D:FE79
on the next scan. Ordinary owner removal does not trigger the blast.
Regressions cover failed attempts, transition from three to six shots,
the different visibility rules, and destruction with a lost owner reference.

Stage mode gating, the initial camera-relative rise, helper $1E, defeat
sequence and room state restoration remain outside this actor. Terrain
and combat use engine services. Exact terrain probes,
weapon reactions, encounter placement and frame parity remain unverified.
