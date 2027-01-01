# P01 X2 · Arrivals during the blocked transfer

[The saved transfer](p01-moth-transfer.md) keeps $09CE set. The blocked
handler reaches $7E:2027 after the display helper, skips the reader and
arrives at $7E:2034 after LDA, ORA, the taken branch and the immediate
load. Separating these instruction groups preserves refresh and field
crossings on the same clock. The last point is the RTI at $7E:2042.

Each entrance starts from its own initial state. The test checks all
four arrivals per interrupt and the saved return address on entry and
exit. After the last busy interrupt it checks the actual arrival at
$00:812B before clearing the signal. The comparison includes $00:8105
so an extra admission would fail even if every interrupt matched.

| Capture | Blocked calls | Additional checks |
| --- | ---: | ---: |
| Begin with Neons | 23 | 92 arrivals and the final clear |
| Begin with Burner | 23 | 92 arrivals and the final clear |
| CF-0 door transfer | 27 | 81 intermediate arrivals |
| CF-0 return transfer | 26 | 78 intermediate arrivals |

All checks agree. The CF-0 control retains its existing receiver
comparison results and additionally checks the gates and returns for
each already verified vector. It does not cover later palette service.
