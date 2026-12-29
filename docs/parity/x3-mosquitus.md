# X3 Doppler II · Mosquitus

The event stream is selected before the enemy actor is created.
`$00:C4E9` tests bit 4 of the Vile outcome. A new X3 campaign has no
recorded destruction and follows the alternate `$0E` stream. A direct
sandbox load of `$0B` keeps that stage's native events. Explicit outcomes
and imported progress still take precedence. Only stage `$0B`, enemy
`$5B/00`, admits Mosquitus. A request for a different subtype or stage
returns no actor.

The room has separate body, wing, projectile and fixed-actor lifetimes.
The entrance and contact tests follow the subpixel motion, capture and
health drain. The struggle reads fresh presses in thirty-visit windows.
Failed windows do not add up. The projectile tests exercise the child
allocation order and retained fractions. The room door reads the lock
from the encounter and from the rescue actor surviving its parent.

The packaged tests enter through the same camera crossing with either
pilot. Defeating the body as X releases the room without changing the
saber or Zero flags. Defeating it as Zero keeps the fixed actor at
`$0CC8` running through the freeze. This actor controls the dialogue,
the return of X and the transfer. The arrival reuses the current player.
`$04:91FD..9202` clears horizontal movement and sets the descent to
eight pixels per visit. Without that write the player stayed suspended
with one HP at the top of the camera.

The control digest covers the fixed actor from visit 295 through
1813. The room test also checks that X's saved health returns, input
is released and both flags are set only on the rescue path. Importing
`$1FB2` reads bits 6 and 7 independently. An active pilot value of two
at `$0A8E` also requires a valid reserve for X at `$0A95`. An inactive
or checkpoint record only supplies progress. The optional module
provides the pilot's presentation. The room test deploys Zero through
the player API. A manual character selector in the pause menu remains
outside this change.

Use the local X3 USA image to generate the optional banks. The
packaged tests use a device-free sound sink.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~Mosquitus|FullyQualifiedName~DopplerMenu|FullyQualifiedName~ZeroAndTheSaber'
(cd tools/parity && python3 -B -m unittest test_x3_mosquitus_projectiles)
```

Hardware controls and packaged-room tests cover different scopes.
A display review still needs BSNESv115+ in BizHawk at normal speed,
no skipped frames, 256 × 224 and 8:7 display. No movie in the six
X3 cases currently covers both pilots through this room.
