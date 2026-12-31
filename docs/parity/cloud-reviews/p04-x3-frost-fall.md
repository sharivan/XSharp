# P04 · Recovery while Frost Shield is selected

The earlier [selector experiment](../native-x3-catfish-fall-row/README.md)
and [landing experiment](../native-x3-catfish-landings/README.md) describe
a host before [the recovery fix](../x3-frost-recovery.md) in `d9a2bf0c7`.
The live selector control still rejected an active recovery flag with
Frost selected. The air and landing controls also required image 36
where the recorded and managed values had both become 27.

The Release check observes 94 air rows with Frost selected and with the
selection temporarily cleared on the same player. Both variants now
keep image 27 and the recorded remaining ticks on 4117–4129 and
5385–5398 for both entry paths. Frost with and without a prior air dash,
Spinning Blade and Tornado Fang all read 27. The ordinary shooting fall
at 4149–4150 in the restored-timer control still permits image 36.
The observation restores the selection and verifies unchanged motion,
dash, timer and pose. All 12 air-dash sequences compare their images
directly. The 18 observations at 4099–4116 retain shield routine 6.

The 17 landing cases retain the independent timer, blank-terrain and
later uncorrected presentation controls. The full isolated host still
differs on 4134–4150 and the idle blink after the second landing. The
independent packaged movie first differs at 734, long before either
fall. The short controls establish the selector and the two landings
only.
