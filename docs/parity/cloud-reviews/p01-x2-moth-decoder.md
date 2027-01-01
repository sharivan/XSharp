# P01 · The vertical splitter and the second missed update

The earlier host stopped when the player crossed the vertical splitter
and requested object list 12. The stage now supplies four timing jobs
to slot one. The ordinary slot-six decoder consumes token lengths for
these jobs. Each control byte, literal, copy, yield, source increment
and resume uses the same checkpoint and bus timing as the data reader.
The timing path produces no pixel output and rejects a video target.
The transfer queue still receives the decoded length, destination and
palette work.

## Controls

The four source resources total 3,457 tokens and 6,272 output bytes.
The tests compare every checkpoint against the private source with both
outcomes of the validation-word branch, including scheduler resumes.
A separate run compares slot-one costs, all four uploads, palette work,
published tile pages and transfer descriptors through list completion.

In unassisted Neons the player crosses the splitter on display 490.
The pass reaches the armor work at 2403517222 and the HUD at 2403534794.
The blocked NMI enters at 2403593372 with continuation `$817E` and
takes 5378 clocks. The same pass reaches `$812B` at 2403602356 on
display 491. The next call into the host consumes that display without
dispatching a second player. The counter stays at 188 and becomes 189
on 492. The loader publishes resource `$36` before the suspended decode
of `$11`.

From display 189 through 496, 306 admitted updates match 918 CPU
arrivals. The two holds come from the clock with no captured holds.
The ordinary slot comparison also covers the live life and the arm
parts on both sides of the two interruptions. The next Disk Boy
landing and the later route remain outside this timing check.
