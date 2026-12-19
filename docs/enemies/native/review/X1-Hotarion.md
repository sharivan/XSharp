# Hotarion offscreen retirement

The [X1 source packet](../hotarion-controller-source.json) has two calls to
the light routine on the first update outside the retirement margins. The
normal path calls it at `87:A4A7`, then checks the camera at `87:A4AF`.
An outside result clears HP, shrinks the window at `87:A4B9` and calls the
light routine again at `87:A4BC`. Later closing updates and lethal hits
take the single closing path at `87:A489`. Each light call toggles the
buffer bank. At phase zero the routine requests common sound 33 before
testing the horizontal entry gate, so two failed attempts request it twice.

The previous controller began closing before either light pass. At Y 288
with camera Y 0 and a valid horizontal entry it left the light at phase 2
with height 49. The two calls reach phase 4 with height 43. For an active
window the first pass samples the current camera before the collapse inset.
Movement, animation and trail emission still run once per body update.

`X1HotarionReviewTests` covers both sides of the right and lower margins,
disabled retirement, consecutive failed entry attempts and the first two
shrinking windows after vertical camera movement. These checks exercise
controller state and sound requests. Actual mixing, PPU composition,
global light lane scheduling and full-stage parity remain unverified.
