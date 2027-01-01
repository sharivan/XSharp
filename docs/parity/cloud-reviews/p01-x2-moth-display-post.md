# P01 X2 · The display post at $09CE

The scheduler clears its existing post at $00:812B. The entrance transfer
starts with that byte set. Its final suspension reaches the clear after
23 interrupts. The following interrupt wakes the stage on display 24.
The continuation retains the actual interrupt count at suspension so
the observer can report the earlier release independently of first input.

During play an NMI before the clear finds the prior task still active.
Its display ends with the signal set. Resuming that task clears the
signal even though there is no new player dispatch. A normal interrupt
during the decoder has separate retention rules.

The high-level replay exposes the result as `x2DisplayPost`. Comparison
uses the entire native byte, including the displays before X exists.
The two unassisted entrances agree at all 1,716 positions.

| Entrance | Set | Cleared | Last set after the transfer |
| --- | ---: | ---: | --- |
| Begin with Neons | 25 | 893 | 483 and 490 |
| Begin with Burner | 23 | 775 | None |

The Neons signal is already clear on the two held displays, 484 and
491. Burner keeps clearing it throughout the Speed Burner action.
Missing owners, paired playback and older traces remain unavailable.
This observation covers one scheduler byte only.
