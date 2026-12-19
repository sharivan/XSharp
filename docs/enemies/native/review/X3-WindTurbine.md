# X3 Wind Turbine (24)

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC, packet x3/24-wind-turbine.
At $07:E1BB the activation gate reads the integer player X word at $09DD.
At $07:E2D4 the running gate compares integer player Y/X at $09E0/$09DD
against the housing words at +08/+05. The six-pixel subtraction writes only
$09E0, preserving subpixels and stored velocity. XSharp continues to use the
placed housing position in place of the fixed stage coordinates.

The old fixed-point checks admitted X offsets of -160 or -32 plus a fraction
and excluded players fractionally below the housing in the same integer Y row.
X3WindTurbineReviewTests.cs exercises both edges, activation without immediate
lift, subpixel retention and release of the flag read by Triad Thunder.
Static review only. Cosmetic helper 1F, combat tables, destruction map edits
and live frame equivalence remain unverified.
