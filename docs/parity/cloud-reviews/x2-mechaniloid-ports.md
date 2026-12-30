# X2 CF-0 control-port wait before the palette request

The [locked fall](x2-mechaniloid-clock.md) follows the control-port
request at $07:9373. The first and checkpoint routes reach it with
different clock phases. Neither route uses a fixed display delay.

## The call before the fall

Start at $07:934F. Setup takes 266 intrinsic master clocks to $00:AD18
and another 762 through its RTL. The owner has written $0040 = $0101,
load set 10, palette 5 and the player flags before checking $1F39. A
zero byte skips selection. Any other value reaches $00:8457 with
selector $26 after another 182 clocks. Both paths end with a 32-clock
JML to $00:B1A8. The actual elapsed intervals include DRAM refresh.

The dependent calls preserve the descriptor index across the RTS.
$00:848B loads from $8088,Y. Before this change, four of nine index
controls reached the next $837B six clocks early. Index $78 is the
first crossing on this read. Index $79 starts the penalty on the
initial $8087,Y read. The two costs are independent. Controls include
both boundaries and the return through zero when the index wraps.

For the active selector the offset is $A8. Calls $4D, $4F and $54
precede the primary $26. The timing caller reads the USA directory,
source cursor and block lengths. It skips the payload. The host
provides one comparison outcome at a time. A blocked NMI can occur
between comparison and branch, including the extra SEP after a word
comparison. The physical clock continues through the calls and the
[graphics scheduler](x2-mechaniloid-clock.md).

| CPU observation | First entry | Checkpoint return |
| --- | ---: | ---: |
| Entry $07:934F | 1926235050 | 2442993808 |
| Entry $00:8457 | 1926236300 | 2442995058 |
| Comparison branches | 123,881 | 123,019 |
| Blocked NMI vectors during selection | 27 | 26 |
| Palette command $00:B1A8 | 1935894970 | 2452484714 |
| Decoder decision $00:812B | 1935973856 | 2452569614 |
| Loading visits after setup | 46 | 47 |

## Reproduce with local inputs

The comparison uses the first private [scheduler replay](x2-mechaniloid-clock.md)
in `XSHARP_TEST_X2_CF0_INTERRUPTS` plus a second observer from reset.
Use BizHawk 2.11 on Linux, BSNESv115+, no sound from launch, 100%
throttle, no frameskip and 256 × 224 at 8:7. The observer checks
the active CX4 installation first. Both outputs stay outside Git.

```sh
python3 tools/parity/test_x2_gate_selection.py
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --ports \
    --capture --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --compare "$CF0_NORMAL"
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --ports
dotnet test XSharp.Tests --filter 'FullyQualifiedName~X2MechaniloidCarriesThePortWait|FullyQualifiedName~X2PortSelectionTests'
```

The second observer ran for 6,870 fields. Five domain histories and
66 low-WRAM samples matched the independent normal replay. There were two
X11 BadMatch warnings and no Waterbox hash mismatch.
No images were compared in this run.

The test projects the actor request into the initial $07:934F state
and checks the result at the wrapper entry outside the CPU stack.
The subsequent control bits choose each comparison branch. Branch
addresses and times, vector entries, service calls and returns are
checked outputs. Neither the clock nor the actor state is restored
from later observations to correct a difference. The named snapshot
round trip during the fall retains the active task.

Remaining work includes deriving the initial receiving-side state and
each comparison from control timing alone, prehistory before $07:934F,
automatic integration in the ordinary gameplay host and the full set
of graphics and actor fields. The wrapper supports nonzero heads and
uninterrupted walks between transfers. An unsupported interruption in
the walk stops this path explicitly. No whole-recording verification
is claimed.
