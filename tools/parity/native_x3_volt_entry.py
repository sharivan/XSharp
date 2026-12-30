"""B186. Replay actor visits from one private low WRAM sample before the intro."""
from native_door_maps import _reset_copy
from native_probe import M, X
from test_x3_bank01_03_hud import foreground
from test_x2_slidame_contact import fork
import linux_x3_volt_entry as live

# Two observed requests cross multiple displays. Use their first completed
# actor boundaries for comparison. No display clock is inferred here.
ENDS = tuple(range(1603,1944))+tuple(range(1992,2024))
RECORDS = ((0x09D8,0x0AD8),(0x0D18,0x0E98))
FIELDS = (0x09DA,0x09DB,0x09EF,0x09EB,0x0A36,0x0D3F,0x1FB2)
CALLS = set(live.SITES)-{0x009ABC,0x00DF7A,0x0084BC,0x0084CA,0x0084DE,0x0084E1,0x01802B}


class Sites(list):
    def __init__(self,p):
        super().__init__()
        self.p = p
        self.events = []

    def append(self,pc):
        super().append(pc)
        if pc in CALLS:
            p = self.p
            self.events.append((pc,p.d,p.a & 255,*(p.byte(a) for a in FIELDS)))


def seed(image, sample):
    if len(sample) != 8192:
        raise ValueError("Expected one low WRAM sample")
    p = foreground(image, 11)
    for i,v in enumerate(_reset_copy("X3",image)):
        p.put(0x7E2000+i,v)
    p._ram.update({0x7E0000+i:b for i,b in enumerate(sample)})
    return p


def step(p, dash=False):
    """Run the complete actor dispatcher, then the native boss meter."""
    p.d,p.db = 0,6
    p._status(M|X)
    for a in (0xA4,0xE8,0xE9,0xEA,0xEB,0xEC,0x09D3):
        p.put(a,0)
    p.put(0x09CB,p.byte(0x09CB)+1)
    held = 0x180 if dash else 0x100
    previous = p.word(0x0A0E)
    for a,v in ((0x0A0E,held),(0x0A10,previous),(0x0A12,held & ~previous)):
        p.put(a,v,2)
    calls = []
    p.trace = trace = Sites(p)
    # Only identify the requests. The device and the suspended CPU are outside the probe.
    p.run(0x00D957,limit=45000,hooks={
        0x01802B:lambda q:calls.append((0x01802B,q.a & 255)),
        0x0084BC:lambda q:calls.append((0x0084BC,q.a & 255)),
    })
    p.trace = []
    p.d = 0
    p._status(M)
    p.run(0x0392BF,limit=8000)
    return trace,calls


def controls(p):
    """Vary only the two stored floor contributors before the unsupported visit."""
    out = {}
    for floor,additional in ((0,0),(4,0),(0,4),(1,2)):
        q = fork(p)
        q.put(0x0A03,floor)
        q.put(0x0A04,additional)
        trace,_ = step(q)
        out[floor,additional] = (0x04A23D in trace, q.byte(0x0A36), q.byte(0x09DB),
                                 q.word(0x09DD)*256+q.byte(0x09DC), q.byte(0x09EF))
    return out
