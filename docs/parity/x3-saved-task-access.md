# X3 · The suspended CPU at the initial VBlank

The six Catfish recordings start at V225 H0 with different CPU accesses
in progress. The BSNESv115+ reader accepts the pinned USA memory block
and validates the counter against noninterlaced NTSC, the live CPU
thread, MAR, PC, register widths and both processor rates. An
unrecognized access leaves the corresponding field absent. No game
rule branches on a recording title or input number.

| Initial recording | Suspended read | Remaining clocks | First vector instruction | Return PC |
| --- | --- | ---: | ---: | --- |
| Frost Shield | BEQ opcode, trailing half | 16 | 110 | 8103 |
| Heart Tank | LDA high operand | 14 | 108 | 8106 |
| Climb | LDA high operand | 14 | 108 | 8106 |
| Neons to Heart Tank | LDA opcode | 28 | 122 | 8106 |
| Tornado Fang | LDA low operand | 22 | 116 | 8106 |
| Begin | JMP opcode | 22 | 116 | B779 |

The taken branch at `$00:8106` consumes 22 clocks. Four have elapsed
before the trailing half. A suspended `LDA $09CE` at `$00:8103`
consumes 32 clocks, with eight fewer remaining for each completed
byte. It requires a clear post and the saved leading half of the
appropriate instruction fetch. For `JMP $B779` at `$00:B806` the
three slow reads cost 24 clocks. The task must own the staging slot,
still have its old bank on the stack and be in the decoder's register
mode. Its X, Y and accumulator are read from the saved CPU.

The clock difference against the secondary processor determines
whether two or four more clocks have already elapsed in this half.
The new leading-half cases also verify this against the independent
CX4 divider. The last-cycle check must reach H6 before taking the
interrupt. An LDA with just twelve clocks remaining reaches the check
at H4 and cannot use the immediate-vector path. Vector entry then
costs 94 clocks.

The optional tests in `X3SchedulerStartTests` use
`XSHARP_TEST_MOVIES`. Synthetic cases mutate each return address,
device phase, register profile, active task and fetch byte separately.
The shared research branch documents the original CPU at
`7e3fa7e5`, `4551d8bf`, `08c35a22`, `8492eda5` and `262cd5f3`.
Only the initial access is decoded here. The later receiver
acknowledgement for Begin is still fitted in that independent study.
These fields do not provide later actor work, a replay schedule,
graphics, or proof of whole-scene parity.
