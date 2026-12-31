"""Observe X3's stopped and resumed dispatches, preserving the nested actor charges."""

# Number, inclusive walker range, two controller calls, ordinary test,
# restricted test, sign test and the previous visibility test.
POOLS = (
    (9, 0xDB9F, 0xDBEE, 0xD9A1, 0xD99C, 0xDBA9, 0xDBCB, 0xDBCD, 0xDBD6),
    (12, 0xDC06, 0xDC4B, 0xD9AE, 0xD9A9, 0xDC10, 0xDC2D, 0xDC2F, 0xDC38),
    (8, 0xDC59, 0xDCA8, 0xD9BB, 0xD9B6, 0xDC63, 0xDC85, 0xDC87, 0xDC90),
    (16, 0xDAA0, 0xDAEF, 0xD9C8, 0xD9C3, 0xDAAA, 0xDACC, 0xDACE, 0xDAD7),
    (15, 0xDCC0, 0xDD0F, 0xD9D5, 0xD9D0, 0xDCCA, 0xDCEC, 0xDCEE, 0xDCF7),
    (40, 0xDB07, 0xDB5C, 0xDA20, 0xDA1B, 0xDB11, 0xDB36, 0xDB38, 0xDB49),
    (16, 0xDB5D, 0xDB9E, 0xDA2D, 0xDA28, 0xDB67, 0xDB88, None, None),
    (3, 0xDA7F, 0xDA9F, 0xDA30, None, 0xDA89, None, None, None),
)
# A transition can occur on the last slot, even when no later test observes it.
GATES = {0xDBB1, 0xDBDF, 0xDC6B, 0xDC99, 0xDAB2, 0xDAE0, 0xDCD2, 0xDD00}


def recovery(trace, clocks, other):
    if trace.count(0xD957) != 1 or trace.count(0xDA3A) != 1:
        return None
    start, end = trace.index(0xD957), trace.index(0xDA3A) + 1
    if (start >= end or trace.count(0xD98B) != 1 or trace.count(0xD97B) + trace.count(0xD980) != 1 or
            any(pc in trace for pc in (0xD9E2, 0xD9E7, 0xD9EF, 0xD9F4))):
        return None
    camera = 0xDA0D in trace
    if any(trace.count(pc) != int(camera) for pc in (0xDA01, 0xDA0D, 0xDA10, 0xDA13)):
        return None
    # The inclusive loop ranges end before each family wrapper.
    other -= sum(clocks[i] for i in range(start, end) if 0xD957 <= trace[i] <= 0xDA3A)
    pools = []
    for size, lo, hi, run, hold, ordinary, stopped, sign, prior in POOLS:
        if trace.count(run) + trace.count(hold) != 1:
            return None
        active = frozen = positive = visible = switches = 0
        count = 0
        for i in range(start, end):
            pc = trace[i]
            if not lo <= pc <= hi:
                continue
            other -= clocks[i]
            if pc in (ordinary, stopped):
                bit = 1 << count
                count += 1
                if pc == stopped:
                    frozen |= bit
                if trace[i+1] == pc + 2:
                    if pc == stopped and sign and trace[i+2] != sign + 2:
                        positive |= bit
                    else:
                        active |= bit
            elif pc == prior and trace[i+1] == pc + 2:
                visible |= bit
            elif pc in GATES and trace[i+1] != pc + 2:
                switches += 1
        if count != size:
            return None
        pools.append(dict(Active=active, Frozen=frozen, Positive=positive, Visible=visible, Switches=switches))
    if not any(pool["Frozen"] or pool["Switches"] for pool in pools):
        return None
    return dict(Snapshot=0xD962 in trace, FixedHeld=0xD97B in trace, Camera=camera, Pools=pools, Other=other)
