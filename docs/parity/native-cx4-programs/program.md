# X2 and X3 HG51B program listing

See the [command study](README.md) for widths, tested entries and limits. All numbers in the first three columns are hexadecimal. Both games use the same addresses. A second mnemonic line marks the X3 form of an instruction that differs. Only the observed prefix of each page is listed.

## Page 00

```asm
CX4    SNES    File    Instruction              Effect
00:00  02:8000 010000  LD A, #$00               Copy without changing flags.
00:01  02:8002 010002  ADD A<<8, #$06           Add into A. Set NZCV.
00:02  02:8004 010004  ADD A<<8, #$20           Add into A. Set NZCV.
00:03  02:8006 010006  ST DPR, A                Copy without changing flags.
00:04  02:8008 010008  RDRAM RAM.0, [DPR+$07]   Read internal byte into latch.
00:05  02:800A 01000A  RDRAM RAM.1, [DPR+$08]   Read internal byte into latch.
00:06  02:800C 01000C  LD A, RAM                Copy without changing flags.
00:07  02:800E 01000E  AND A, K$00FFFF          Logical result in A. Set NZ.
00:08  02:8010 010010  ST R2, A                 Copy without changing flags.
00:09  02:8012 010012  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
00:0A  02:8014 010014  LD A, RAM                Copy without changing flags.
00:0B  02:8016 010016  AND A, #$FF              Logical result in A. Set NZ.
00:0C  02:8018 010018  JMP.Z $DA                Branch if Z is set within page.
00:0D  02:801A 01001A  ST R13, A                Copy without changing flags.
00:0E  02:801C 01001C  RDRAM RAM.0, [DPR+$09]   Read internal byte into latch.
00:0F  02:801E 01001E  LD A, RAM                Copy without changing flags.
00:10  02:8020 010020  AND A, #$FF              Logical result in A. Set NZ.
00:11  02:8022 010022  ST R3, A                 Copy without changing flags.
00:12  02:8024 010024  LD A, #$02               Copy without changing flags.
00:13  02:8026 010026  ADD A<<8, R3             Add into A. Set NZCV.
00:14  02:8028 010028  ST R3, A                 Copy without changing flags.
00:15  02:802A 01002A  RDRAM RAM.0, [DPR+$05]   Read internal byte into latch.
00:16  02:802C 01002C  LD A, RAM                Copy without changing flags.
00:17  02:802E 01002E  ST R4, A                 Copy without changing flags.
00:18  02:8030 010030  RDRAM RAM.0, [DPR+$06]   Read internal byte into latch.
00:19  02:8032 010032  LD A, RAM                Copy without changing flags.
00:1A  02:8034 010034  ST R5, A                 Copy without changing flags.
00:1B  02:8036 010036  LD A, #$00               Copy without changing flags.
00:1C  02:8038 010038  ADD A<<8, #$02           Add into A. Set NZCV.
00:1D  02:803A 01003A  ADD A<<8, #$20           Add into A. Set NZCV.
00:1E  02:803C 01003C  ST DPR, A                Copy without changing flags.
00:1F  02:803E 01003E  ST R15, A                Copy without changing flags.
00:20  02:8040 010040  RDRAM RAM.0, [DPR+$04]   Read internal byte into latch.
00:21  02:8042 010042  LD A, RAM                Copy without changing flags.
00:22  02:8044 010044  AND A, #$3F              Logical result in A. Set NZ.
00:23  02:8046 010046  ST R14, A                Copy without changing flags.
00:24  02:8048 010048  RDRAM RAM.0, [DPR+$05]   Read internal byte into latch.
00:25  02:804A 01004A  LD A, RAM                Copy without changing flags.
00:26  02:804C 01004C  AND A, #$FF              Logical result in A. Set NZ.
00:27  02:804E 01004E  ST R7, A                 Copy without changing flags.
00:28  02:8050 010050  LD A, #$00               Copy without changing flags.
00:29  02:8052 010052  ADD A<<8, #$06           Add into A. Set NZCV.
00:2A  02:8054 010054  ADD A<<8, #$21           Add into A. Set NZCV.
00:2B  02:8056 010056  RDRAM RAM.0, [A]         Read internal byte into latch.
00:2C  02:8058 010058  ADD A, #$01              Add into A. Set NZCV.
00:2D  02:805A 01005A  RDRAM RAM.1, [A]         Read internal byte into latch.
00:2E  02:805C 01005C  LD A, RAM                Copy without changing flags.
00:2F  02:805E 01005E  SXW A                    Sign extend 16 bits. Set NZ.
00:30  02:8060 010060  ST R8, A                 Copy without changing flags.
00:31  02:8062 010062  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
00:32  02:8064 010064  RDRAM RAM.1, [DPR+$01]   Read internal byte into latch.
00:33  02:8066 010066  LD A, RAM                Copy without changing flags.
00:34  02:8068 010068  SXW A                    Sign extend 16 bits. Set NZ.
00:35  02:806A 01006A  SUB A, R8                Subtract right from left into A. Set NZCV.
00:36  02:806C 01006C  ST R8, A                 Copy without changing flags.
00:37  02:806E 01006E  LD A, #$00               Copy without changing flags.
00:38  02:8070 010070  ADD A<<8, #$06           Add into A. Set NZCV.
00:39  02:8072 010072  ADD A<<8, #$23           Add into A. Set NZCV.
00:3A  02:8074 010074  RDRAM RAM.0, [A]         Read internal byte into latch.
00:3B  02:8076 010076  ADD A, #$01              Add into A. Set NZCV.
00:3C  02:8078 010078  RDRAM RAM.1, [A]         Read internal byte into latch.
00:3D  02:807A 01007A  LD A, RAM                Copy without changing flags.
00:3E  02:807C 01007C  SXW A                    Sign extend 16 bits. Set NZ.
00:3F  02:807E 01007E  ST R9, A                 Copy without changing flags.
00:40  02:8080 010080  RDRAM RAM.0, [DPR+$02]   Read internal byte into latch.
00:41  02:8082 010082  RDRAM RAM.1, [DPR+$03]   Read internal byte into latch.
00:42  02:8084 010084  LD A, RAM                Copy without changing flags.
00:43  02:8086 010086  SXW A                    Sign extend 16 bits. Set NZ.
00:44  02:8088 010088  SUB A, R9                Subtract right from left into A. Set NZCV.
00:45  02:808A 01008A  ST R9, A                 Copy without changing flags.
00:46  02:808C 01008C  RDRAM RAM.0, [DPR+$07]   Read internal byte into latch.
00:47  02:808E 01008E  RDRAM RAM.1, [DPR+$08]   Read internal byte into latch.
00:48  02:8090 010090  RDRAM RAM.2, [DPR+$09]   Read internal byte into latch.
00:49  02:8092 010092  LD A, RAM                Copy without changing flags.
00:4A  02:8094 010094  ST MAR, A                Copy without changing flags.
00:4B  02:8096 010096  RDRAM RAM.0, [DPR+$06]   Read internal byte into latch.
00:4C  02:8098 010098  LD A, RAM                Copy without changing flags.
00:4D  02:809A 01009A  ST R12, A                Copy without changing flags.
00:4E  02:809C 01009C  LD A, R2                 Copy without changing flags.
00:4F  02:809E 01009E  ST DPR, A                Copy without changing flags.
00:50  02:80A0 0100A0  LD MDR, ROMBUS           Start external read at MAR.
00:51  02:80A2 0100A2  INC MAR                  Advance external address by one byte.
00:52  02:80A4 0100A4  WAIT                     Finish pending external access.
00:53  02:80A6 0100A6  LD A, MAR                Copy without changing flags.
00:54  02:80A8 0100A8  ST R1, A                 Copy without changing flags.
00:55  02:80AA 0100AA  LD A, MDR                Copy without changing flags.
00:56  02:80AC 0100AC  AND A, #$FF              Logical result in A. Set NZ.
00:57  02:80AE 0100AE  ST R10, A                Copy without changing flags.
00:58  02:80B0 0100B0  LD MDR, ROMBUS           Start external read at MAR.
00:59  02:80B2 0100B2  INC MAR                  Advance external address by one byte.
00:5A  02:80B4 0100B4  WAIT                     Finish pending external access.
00:5B  02:80B6 0100B6  LD A, MDR                Copy without changing flags.
00:5C  02:80B8 0100B8  ST R11, A                Copy without changing flags.
00:5D  02:80BA 0100BA  AND A, #$20              Logical result in A. Set NZ.
00:5E  02:80BC 0100BC  LD A, #$F8               Copy without changing flags.
00:5F  02:80BE 0100BE  SKIP Z=1                 Skip one word on equality.
00:60  02:80C0 0100C0  LD A, #$F0               Copy without changing flags.
00:61  02:80C2 0100C2  SXB A                    Sign extend 8 bits. Set NZ.
00:62  02:80C4 0100C4  ST R0, A                 Copy without changing flags.
00:63  02:80C6 0100C6  LD MDR, ROMBUS           Start external read at MAR.
00:64  02:80C8 0100C8  INC MAR                  Advance external address by one byte.
00:65  02:80CA 0100CA  WAIT                     Finish pending external access.
00:66  02:80CC 0100CC  LD A, R12                Copy without changing flags.
00:67  02:80CE 0100CE  AND A, #$40              Logical result in A. Set NZ.
00:68  02:80D0 0100D0  ADD A, K$FFFFFF          Add into A. Set NZCV.
00:69  02:80D2 0100D2  LD A, MDR                Copy without changing flags.
00:6A  02:80D4 0100D4  SXB A                    Sign extend 8 bits. Set NZ.
00:6B  02:80D6 0100D6  SKIP C=1                 Skip one word on equality.
00:6C  02:80D8 0100D8  JMP $70                  Branch within page.
00:6D  02:80DA 0100DA  XOR A, K$FFFFFF          Logical result in A. Set NZ.
00:6E  02:80DC 0100DC  ADD A, #$01              Add into A. Set NZCV.
00:6F  02:80DE 0100DE  ADD A, R0                Add into A. Set NZCV.
00:70  02:80E0 0100E0  ADD A, R8                Add into A. Set NZCV.
00:71  02:80E2 0100E2  ST R6, A                 Copy without changing flags.
00:72  02:80E4 0100E4  ST RAM, A                Copy without changing flags.
00:73  02:80E6 0100E6  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
00:74  02:80E8 0100E8  LD MDR, ROMBUS           Start external read at MAR.
00:75  02:80EA 0100EA  INC MAR                  Advance external address by one byte.
00:76  02:80EC 0100EC  WAIT                     Finish pending external access.
00:77  02:80EE 0100EE  LD A, R12                Copy without changing flags.
00:78  02:80F0 0100F0  AND A, #$80              Logical result in A. Set NZ.
00:79  02:80F2 0100F2  ADD A, K$FFFFFF          Add into A. Set NZCV.
00:7A  02:80F4 0100F4  LD A, MDR                Copy without changing flags.
00:7B  02:80F6 0100F6  SXB A                    Sign extend 8 bits. Set NZ.
00:7C  02:80F8 0100F8  SKIP C=1                 Skip one word on equality.
00:7D  02:80FA 0100FA  JMP $81                  Branch within page.
00:7E  02:80FC 0100FC  XOR A, K$FFFFFF          Logical result in A. Set NZ.
00:7F  02:80FE 0100FE  ADD A, #$01              Add into A. Set NZCV.
00:80  02:8100 010100  ADD A, R0                Add into A. Set NZCV.
00:81  02:8102 010102  ADD A, R9                Add into A. Set NZCV.
00:82  02:8104 010104  ST RAM, A                Copy without changing flags.
00:83  02:8106 010106  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
00:84  02:8108 010108  ADD A, #$0F              Add into A. Set NZCV.
00:85  02:810A 01010A  CMP A, #$EF              Test left minus right. Set NZCV.
00:86  02:810C 01010C  JMP.C $BD                Branch if C is set within page.
00:87  02:810E 01010E  LD MDR, ROMBUS           Start external read at MAR.
00:88  02:8110 010110  INC MAR                  Advance external address by one byte.
00:89  02:8112 010112  WAIT                     Finish pending external access.
00:8A  02:8114 010114  LD A, MDR                Copy without changing flags.
00:8B  02:8116 010116  ADD A, R7                Add into A. Set NZCV.
00:8C  02:8118 010118  ST RAM, A                Copy without changing flags.
00:8D  02:811A 01011A  WRRAM [DPR+$02], RAM.0   Write internal byte from latch.
00:8E  02:811C 01011C  LD A, R12                Copy without changing flags.
00:8F  02:811E 01011E  AND A, #$C0              Logical result in A. Set NZ.
00:90  02:8120 010120  ST R0, A                 Copy without changing flags.
00:91  02:8122 010122  LD A, R11                Copy without changing flags.
00:92  02:8124 010124  AND A, #$CE              Logical result in A. Set NZ.
00:93  02:8126 010126  OR A, R14                Logical result in A. Set NZ.
00:94  02:8128 010128  XOR A, R0                Logical result in A. Set NZ.
00:95  02:812A 01012A  ST RAM, A                Copy without changing flags.
00:96  02:812C 01012C  WRRAM [DPR+$03], RAM.0   Write internal byte from latch.
00:97  02:812E 01012E  LD A, R4                 Copy without changing flags.
00:98  02:8130 010130  SHR A, #2                Shift or rotate A. Set NZ.
00:99  02:8132 010132  AND A, #$3F              Logical result in A. Set NZ.
00:9A  02:8134 010134  ST R4, A                 Copy without changing flags.
00:9B  02:8136 010136  LD A, R6                 Copy without changing flags.
00:9C  02:8138 010138  AND A, K$000100          Logical result in A. Set NZ.
00:9D  02:813A 01013A  LD A, R4                 Copy without changing flags.
00:9E  02:813C 01013C  SKIP Z=1                 Skip one word on equality.
00:9F  02:813E 01013E  OR A, #$40               Logical result in A. Set NZ.
00:A0  02:8140 010140  ST R4, A                 Copy without changing flags.
00:A1  02:8142 010142  LD A, R11                Copy without changing flags.
00:A2  02:8144 010144  SHL A, #18               Shift or rotate A. Set NZ.
00:A3  02:8146 010146  LD A, R4                 Copy without changing flags.
00:A4  02:8148 010148  SKIP N=0                 Skip one word on equality.
00:A5  02:814A 01014A  OR A, #$80               Logical result in A. Set NZ.
00:A6  02:814C 01014C  ST R4, A                 Copy without changing flags.
00:A7  02:814E 01014E  LD A, R5                 Copy without changing flags.
00:A8  02:8150 010150  ADD A, #$01              Add into A. Set NZCV.
00:A9  02:8152 010152  ST R5, A                 Copy without changing flags.
00:AA  02:8154 010154  AND A, #$03              Logical result in A. Set NZ.
00:AB  02:8156 010156  SKIP Z=1                 Skip one word on equality.
00:AC  02:8158 010158  JMP $B7                  Branch within page.
00:AD  02:815A 01015A  LD A, DPR                Copy without changing flags.
00:AE  02:815C 01015C  SWAP A, R3               Exchange A with a general register.
00:AF  02:815E 01015E  ST DPR, A                Copy without changing flags.
00:B0  02:8160 010160  LD A, R4                 Copy without changing flags.
00:B1  02:8162 010162  ST RAM, A                Copy without changing flags.
00:B2  02:8164 010164  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
00:B3  02:8166 010166  LD A, DPR                Copy without changing flags.
00:B4  02:8168 010168  ADD A, #$01              Add into A. Set NZCV.
00:B5  02:816A 01016A  SWAP A, R3               Exchange A with a general register.
00:B6  02:816C 01016C  JMP $B8                  Branch within page.
00:B7  02:816E 01016E  LD A, DPR                Copy without changing flags.
00:B8  02:8170 010170  ADD A, #$04              Add into A. Set NZCV.
00:B9  02:8172 010172  ST DPR, A                Copy without changing flags.
00:BA  02:8174 010174  ST R2, A                 Copy without changing flags.
00:BB  02:8176 010176  SHL A, #14               Shift or rotate A. Set NZ.
00:BC  02:8178 010178  JMP.N $EC                Branch if N is set within page.
00:BD  02:817A 01017A  LD A, R1                 Copy without changing flags.
00:BE  02:817C 01017C  ADD A, #$04              Add into A. Set NZCV.
00:BF  02:817E 01017E  ST R1, A                 Copy without changing flags.
00:C0  02:8180 010180  ST MAR, A                Copy without changing flags.
00:C1  02:8182 010182  LD A, R10                Copy without changing flags.
00:C2  02:8184 010184  SUB A, #$01              Subtract right from left into A. Set NZCV.
00:C3  02:8186 010186  ST R10, A                Copy without changing flags.
00:C4  02:8188 010188  SKIP Z=1                 Skip one word on equality.
00:C5  02:818A 01018A  JMP $58                  Branch within page.
00:C6  02:818C 01018C  LD A, R15                Copy without changing flags.
00:C7  02:818E 01018E  ADD A, #$10              Add into A. Set NZCV.
00:C8  02:8190 010190  ST R15, A                Copy without changing flags.
00:C9  02:8192 010192  ST DPR, A                Copy without changing flags.
00:CA  02:8194 010194  LD A, R13                Copy without changing flags.
00:CB  02:8196 010196  SUB A, #$01              Subtract right from left into A. Set NZCV.
00:CC  02:8198 010198  ST R13, A                Copy without changing flags.
00:CD  02:819A 01019A  SKIP Z=1                 Skip one word on equality.
00:CE  02:819C 01019C  JMP $20                  Branch within page.
00:CF  02:819E 01019E  LD A, R5                 Copy without changing flags.
00:D0  02:81A0 0101A0  SUBR A, #$04             Subtract left from right into A. Set NZCV.
00:D1  02:81A2 0101A2  AND A<<1, #$06           Logical result in A. Set NZ.
00:D2  02:81A4 0101A4  JMP.Z $DA                Branch if Z is set within page.
00:D3  02:81A6 0101A6  ST R0, A                 Copy without changing flags.
00:D4  02:81A8 0101A8  LD A, R4                 Copy without changing flags.
00:D5  02:81AA 0101AA  SHR A, R0                Shift or rotate A. Set NZ.
00:D6  02:81AC 0101AC  ST RAM, A                Copy without changing flags.
00:D7  02:81AE 0101AE  LD A, R3                 Copy without changing flags.
00:D8  02:81B0 0101B0  ST DPR, A                Copy without changing flags.
00:D9  02:81B2 0101B2  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
00:DA  02:81B4 0101B4  LD A, R2                 Copy without changing flags.
00:DB  02:81B6 0101B6  ST DPR, A                Copy without changing flags.
00:DC  02:81B8 0101B8  SHR A, #2                Shift or rotate A. Set NZ.
00:DD  02:81BA 0101BA  SUBR A, #$7F             Subtract left from right into A. Set NZCV.
00:DE  02:81BC 0101BC  SKIP C=1                 Skip one word on equality.
00:DF  02:81BE 0101BE  JMP $EC                  Branch within page.
00:E0  02:81C0 0101C0  ST R0, A                 Copy without changing flags.
00:E1  02:81C2 0101C2  LD A, #$F0               Copy without changing flags.
00:E2  02:81C4 0101C4  ST RAM, A                Copy without changing flags.
00:E3  02:81C6 0101C6  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
00:E4  02:81C8 0101C8  LD A, DPR                Copy without changing flags.
00:E5  02:81CA 0101CA  ADD A, #$04              Add into A. Set NZCV.
00:E6  02:81CC 0101CC  ST DPR, A                Copy without changing flags.
00:E7  02:81CE 0101CE  LD A, R0                 Copy without changing flags.
00:E8  02:81D0 0101D0  SUB A, #$01              Subtract right from left into A. Set NZCV.
00:E9  02:81D2 0101D2  ST R0, A                 Copy without changing flags.
00:EA  02:81D4 0101D4  SKIP N=1                 Skip one word on equality.
00:EB  02:81D6 0101D6  JMP $E3                  Branch within page.
00:EC  02:81D8 0101D8  HALT                     Halt until next request.
```

## Page 01

```asm
CX4    SNES    File    Instruction              Effect
01:00  02:8200 010200  LD A, R3                 Copy without changing flags.
01:01  02:8202 010202  ST MDR, A                Copy without changing flags.
01:02  02:8204 010204  CMP A, K$000000          Test left minus right. Set NZCV.
01:03  02:8206 010206  JMP.Z $05                Branch if Z is set within page.
01:04  02:8208 010208  JSR $A5                  Save return and branch within page.
01:05  02:820A 01020A  LD A, K$000000           Copy without changing flags.
01:06  02:820C 01020C  ST R11, A                Copy without changing flags.
01:07  02:820E 01020E  LD A, MDR                Copy without changing flags.
01:08  02:8210 010210  ADD A, #$17              Add into A. Set NZCV.
01:09  02:8212 010212  ST R6, A                 Copy without changing flags.
01:0A  02:8214 010214  LD A, #$00               Copy without changing flags.
01:0B  02:8216 010216  ADD A<<8, #$00           Add into A. Set NZCV.
01:0C  02:8218 010218  ADD A<<8, #$2F           Add into A. Set NZCV.
01:0D  02:821A 01021A  ST R5, A                 Copy without changing flags.
01:0E  02:821C 01021C  JSR $1C                  Save return and branch within page.
01:0F  02:821E 01021E  JSR $33                  Save return and branch within page.
01:10  02:8220 010220  JSR $6C                  Save return and branch within page.
01:11  02:8222 010222  LD A, R5                 Copy without changing flags.
01:12  02:8224 010224  SUB A, #$01              Subtract right from left into A. Set NZCV.
01:13  02:8226 010226  ST R5, A                 Copy without changing flags.
01:14  02:8228 010228  JMP.C $0E                Branch if C is set within page.
01:15  02:822A 01022A  LD A, R6                 Copy without changing flags.
01:16  02:822C 01022C  SUB A, #$01              Subtract right from left into A. Set NZCV.
01:17  02:822E 01022E  ST R6, A                 Copy without changing flags.
01:18  02:8230 010230  CMP A, MDR               Test left minus right. Set NZCV.
01:19  02:8232 010232  JMP.N $1B                Branch if N is set within page.
01:1A  02:8234 010234  JMP $0A                  Branch within page.
01:1B  02:8236 010236  HALT                     Halt until next request.
01:1C  02:8238 010238  LD A, R5                 Copy without changing flags.
01:1D  02:823A 01023A  SUB A, R0                Subtract right from left into A. Set NZCV.
01:1E  02:823C 01023C  MUL A, R2                Signed product into MULH:MULL.
01:1F  02:823E 01023E  NOP                      No register change.
01:20  02:8240 010240  LD A, MULL               Copy without changing flags.
01:21  02:8242 010242  ASR A, #16               Shift or rotate A. Set NZ.
01:22  02:8244 010244  ADD A, R0                Add into A. Set NZCV.
01:23  02:8246 010246  ST R3, A                 Copy without changing flags.
01:24  02:8248 010248  LD A, R6                 Copy without changing flags.
01:25  02:824A 01024A  SUB A, R1                Subtract right from left into A. Set NZCV.
01:26  02:824C 01024C  MUL A, R2                Signed product into MULH:MULL.
01:27  02:824E 01024E  NOP                      No register change.
01:28  02:8250 010250  LD A, MULL               Copy without changing flags.
01:29  02:8252 010252  ASR A, #16               Shift or rotate A. Set NZ.
01:2A  02:8254 010254  ADD A, R1                Add into A. Set NZCV.
01:2B  02:8256 010256  ST R4, A                 Copy without changing flags.
01:2C  02:8258 010258  RTS                      Restore page and PC from stack.
01:2D  02:825A 01025A  LD A, K$000000           Copy without changing flags.
01:2E  02:825C 01025C  ST R7, A                 Copy without changing flags.
01:2F  02:825E 01025E  ST R8, A                 Copy without changing flags.
01:30  02:8260 010260  ST R9, A                 Copy without changing flags.
01:31  02:8262 010262  ST R10, A                Copy without changing flags.
01:32  02:8264 010264  RTS                      Restore page and PC from stack.
01:33  02:8266 010266  LD A, R4                 Copy without changing flags.
01:34  02:8268 010268  CMP A, #$30              Test left minus right. Set NZCV.
01:35  02:826A 01026A  JMP.C $2D                Branch if C is set within page.
01:36  02:826C 01026C  SHR A, #3                Shift or rotate A. Set NZ.
01:37  02:826E 01026E  SHL A, #8                Shift or rotate A. Set NZ.
01:38  02:8270 010270  ST R7, A                 Copy without changing flags.
01:39  02:8272 010272  LD A, R3                 Copy without changing flags.
01:3A  02:8274 010274  CMP A, #$30              Test left minus right. Set NZCV.
01:3B  02:8276 010276  JMP.C $2D                Branch if C is set within page.
01:3C  02:8278 010278  SHR A, #3                Shift or rotate A. Set NZ.
01:3D  02:827A 01027A  SHL A, #5                Shift or rotate A. Set NZ.
01:3E  02:827C 01027C  ADD A, R7                Add into A. Set NZCV.
01:3F  02:827E 01027E  ST R7, A                 Copy without changing flags.
01:40  02:8280 010280  LD A, R4                 Copy without changing flags.
01:41  02:8282 010282  AND A, #$07              Logical result in A. Set NZ.
01:42  02:8284 010284  SHL A, #1                Shift or rotate A. Set NZ.
01:43  02:8286 010286  ADD A, R7                Add into A. Set NZCV.
01:44  02:8288 010288  CMP A, R11               Test left minus right. Set NZCV.
01:45  02:828A 01028A  JMP.Z $54                Branch if Z is set within page.
01:46  02:828C 01028C  ST R11, A                Copy without changing flags.
01:47  02:828E 01028E  ST DPR, A                Copy without changing flags.
01:48  02:8290 010290  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
01:49  02:8292 010292  LD A, RAM                Copy without changing flags.
01:4A  02:8294 010294  ST R12, A                Copy without changing flags.
01:4B  02:8296 010296  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
01:4C  02:8298 010298  LD A, RAM                Copy without changing flags.
01:4D  02:829A 01029A  ST R13, A                Copy without changing flags.
01:4E  02:829C 01029C  RDRAM RAM.0, [DPR+$10]   Read internal byte into latch.
01:4F  02:829E 01029E  LD A, RAM                Copy without changing flags.
01:50  02:82A0 0102A0  ST R14, A                Copy without changing flags.
01:51  02:82A2 0102A2  RDRAM RAM.0, [DPR+$11]   Read internal byte into latch.
01:52  02:82A4 0102A4  LD A, RAM                Copy without changing flags.
01:53  02:82A6 0102A6  ST R15, A                Copy without changing flags.
01:54  02:82A8 0102A8  LD A, R3                 Copy without changing flags.
01:55  02:82AA 0102AA  AND A, #$07              Logical result in A. Set NZ.
01:56  02:82AC 0102AC  ST R4, A                 Copy without changing flags.
01:57  02:82AE 0102AE  LD A, K$000000           Copy without changing flags.
01:58  02:82B0 0102B0  LD A, #$80               Copy without changing flags.
01:59  02:82B2 0102B2  SHR A, R4                Shift or rotate A. Set NZ.
01:5A  02:82B4 0102B4  ST R3, A                 Copy without changing flags.
01:5B  02:82B6 0102B6  LD A, R12                Copy without changing flags.
01:5C  02:82B8 0102B8  AND A, R3                Logical result in A. Set NZ.
01:5D  02:82BA 0102BA  SHL A, R4                Shift or rotate A. Set NZ.
01:5E  02:82BC 0102BC  ST R7, A                 Copy without changing flags.
01:5F  02:82BE 0102BE  LD A, R13                Copy without changing flags.
01:60  02:82C0 0102C0  AND A, R3                Logical result in A. Set NZ.
01:61  02:82C2 0102C2  SHL A, R4                Shift or rotate A. Set NZ.
01:62  02:82C4 0102C4  ST R8, A                 Copy without changing flags.
01:63  02:82C6 0102C6  LD A, R14                Copy without changing flags.
01:64  02:82C8 0102C8  AND A, R3                Logical result in A. Set NZ.
01:65  02:82CA 0102CA  SHL A, R4                Shift or rotate A. Set NZ.
01:66  02:82CC 0102CC  ST R9, A                 Copy without changing flags.
01:67  02:82CE 0102CE  LD A, R15                Copy without changing flags.
01:68  02:82D0 0102D0  AND A, R3                Logical result in A. Set NZ.
01:69  02:82D2 0102D2  SHL A, R4                Shift or rotate A. Set NZ.
01:6A  02:82D4 0102D4  ST R10, A                Copy without changing flags.
01:6B  02:82D6 0102D6  RTS                      Restore page and PC from stack.
01:6C  02:82D8 0102D8  LD A, K$000000           Copy without changing flags.
01:6D  02:82DA 0102DA  ST RAM, A                Copy without changing flags.
01:6E  02:82DC 0102DC  LD A, R5                 Copy without changing flags.
01:6F  02:82DE 0102DE  AND A, #$07              Logical result in A. Set NZ.
01:70  02:82E0 0102E0  CMP A, #$07              Test left minus right. Set NZCV.
01:71  02:82E2 0102E2  JMP.Z $75                Branch if Z is set within page.
01:72  02:82E4 0102E4  LD A, MAR                Copy without changing flags.
01:73  02:82E6 0102E6  ST DPR, A                Copy without changing flags.
01:74  02:82E8 0102E8  JMP $89                  Branch within page.
01:75  02:82EA 0102EA  LD A, #$00               Copy without changing flags.
01:76  02:82EC 0102EC  ADD A<<8, #$06           Add into A. Set NZCV.
01:77  02:82EE 0102EE  ADD A<<8, #$00           Add into A. Set NZCV.
01:78  02:82F0 0102F0  ST R4, A                 Copy without changing flags.
01:79  02:82F2 0102F2  LD A, R6                 Copy without changing flags.
01:7A  02:82F4 0102F4  SHR A, #3                Shift or rotate A. Set NZ.
01:7B  02:82F6 0102F6  SHL A, #8                Shift or rotate A. Set NZ.
01:7C  02:82F8 0102F8  ST R3, A                 Copy without changing flags.
01:7D  02:82FA 0102FA  LD A, R5                 Copy without changing flags.
01:7E  02:82FC 0102FC  SHR A, #3                Shift or rotate A. Set NZ.
01:7F  02:82FE 0102FE  SHL A, #5                Shift or rotate A. Set NZ.
01:80  02:8300 010300  ADD A, R3                Add into A. Set NZCV.
01:81  02:8302 010302  ST R3, A                 Copy without changing flags.
01:82  02:8304 010304  LD A, R6                 Copy without changing flags.
01:83  02:8306 010306  AND A, #$07              Logical result in A. Set NZ.
01:84  02:8308 010308  SHL A, #1                Shift or rotate A. Set NZ.
01:85  02:830A 01030A  ADD A, R3                Add into A. Set NZCV.
01:86  02:830C 01030C  ADD A, R4                Add into A. Set NZCV.
01:87  02:830E 01030E  ST DPR, A                Copy without changing flags.
01:88  02:8310 010310  ST MAR, A                Copy without changing flags.
01:89  02:8312 010312  LD A, R5                 Copy without changing flags.
01:8A  02:8314 010314  AND A, #$07              Logical result in A. Set NZ.
01:8B  02:8316 010316  ST R3, A                 Copy without changing flags.
01:8C  02:8318 010318  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
01:8D  02:831A 01031A  LD A, R7                 Copy without changing flags.
01:8E  02:831C 01031C  SHR A, R3                Shift or rotate A. Set NZ.
01:8F  02:831E 01031E  OR A, RAM                Logical result in A. Set NZ.
01:90  02:8320 010320  ST RAM, A                Copy without changing flags.
01:91  02:8322 010322  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
01:92  02:8324 010324  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
01:93  02:8326 010326  LD A, R8                 Copy without changing flags.
01:94  02:8328 010328  SHR A, R3                Shift or rotate A. Set NZ.
01:95  02:832A 01032A  OR A, RAM                Logical result in A. Set NZ.
01:96  02:832C 01032C  ST RAM, A                Copy without changing flags.
01:97  02:832E 01032E  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
01:98  02:8330 010330  RDRAM RAM.0, [DPR+$10]   Read internal byte into latch.
01:99  02:8332 010332  LD A, R9                 Copy without changing flags.
01:9A  02:8334 010334  SHR A, R3                Shift or rotate A. Set NZ.
01:9B  02:8336 010336  OR A, RAM                Logical result in A. Set NZ.
01:9C  02:8338 010338  ST RAM, A                Copy without changing flags.
01:9D  02:833A 01033A  WRRAM [DPR+$10], RAM.0   Write internal byte from latch.
01:9E  02:833C 01033C  RDRAM RAM.0, [DPR+$11]   Read internal byte into latch.
01:9F  02:833E 01033E  LD A, R10                Copy without changing flags.
01:A0  02:8340 010340  SHR A, R3                Shift or rotate A. Set NZ.
01:A1  02:8342 010342  OR A, RAM                Logical result in A. Set NZ.
01:A2  02:8344 010344  ST RAM, A                Copy without changing flags.
01:A3  02:8346 010346  WRRAM [DPR+$11], RAM.0   Write internal byte from latch.
01:A4  02:8348 010348  RTS                      Restore page and PC from stack.
01:A5  02:834A 01034A  LD A, K$000000           Copy without changing flags.
01:A6  02:834C 01034C  ST RAM, A                Copy without changing flags.
01:A7  02:834E 01034E  LD A, #$00               Copy without changing flags.
01:A8  02:8350 010350  ADD A<<8, #$06           Add into A. Set NZCV.
01:A9  02:8352 010352  ADD A<<8, #$00           Add into A. Set NZCV.
01:AA  02:8354 010354  ST R4, A                 Copy without changing flags.
01:AB  02:8356 010356  LD A, #$00               Copy without changing flags.
01:AC  02:8358 010358  ADD A<<8, #$0B           Add into A. Set NZCV.
01:AD  02:835A 01035A  ADD A<<8, #$FE           Add into A. Set NZCV.
01:AE  02:835C 01035C  ST DPR, A                Copy without changing flags.
01:AF  02:835E 01035E  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
01:B0  02:8360 010360  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
01:B1  02:8362 010362  LD A, DPR                Copy without changing flags.
01:B2  02:8364 010364  SUB A, #$02              Subtract right from left into A. Set NZCV.
01:B3  02:8366 010366  ST DPR, A                Copy without changing flags.
01:B4  02:8368 010368  CMP A, R4                Test left minus right. Set NZCV.
01:B5  02:836A 01036A  JMP.C $AF                Branch if C is set within page.
01:B6  02:836C 01036C  RTS                      Restore page and PC from stack.
```

## Page 02

```asm
CX4    SNES    File    Instruction              Effect
02:00  02:8400 010400  LD A, R0                 Copy without changing flags.
02:01  02:8402 010402  JSR $32                  Save return and branch within page.
02:02  02:8404 010404  JMP $30                  Branch within page.
02:03  02:8406 010406  JSR $86                  Save return and branch within page.
02:04  02:8408 010408  JMP $30                  Branch within page.
02:05  02:840A 01040A  JSR $8C                  Save return and branch within page.
02:06  02:840C 01040C  JMP $30                  Branch within page.
02:07  02:840E 01040E  LD A, R0                 Copy without changing flags.
02:08  02:8410 010410  JSR $BA                  Save return and branch within page.
02:09  02:8412 010412  JMP $30                  Branch within page.
02:0A  02:8414 010414  LD A, R0                 Copy without changing flags.
02:0B  02:8416 010416  JSR $B9                  Save return and branch within page.
02:0C  02:8418 010418  JMP $30                  Branch within page.
02:0D  02:841A 01041A  LD P, #$09               Command 0D. Use page 09 to scale two signed words by R2 over their length.
02:0E  02:841C 01041C  JSR P:$00                Save return and branch via P.
02:0F  02:841E 01041E  HALT                     Halt until next request.
02:10  02:8420 010420  LD P, #$09               Command 10. Convert an angle and a signed word speed to two components.
02:11  02:8422 010422  JSR P:$3C                Save return and branch via P.
02:12  02:8424 010424  HALT                     Halt until next request.
02:13  02:8426 010426  LD P, #$03               Command 13. Use the full speed in R1. Return products shifted by eight.
02:14  02:8428 010428  JMP P:$DB                Branch via P.
02:15  02:842A 01042A  LD P, #$09               Command 15. Extend both low input words before computing the length.
02:16  02:842C 01042C  LD A, R0                 Copy without changing flags.
02:17  02:842E 01042E  SXW A                    Sign extend 16 bits. Set NZ.
02:18  02:8430 010430  ST R0, A                 Copy without changing flags.
02:19  02:8432 010432  LD A, R1                 Copy without changing flags.
02:1A  02:8434 010434  SXW A                    Sign extend 16 bits. Set NZ.
02:1B  02:8436 010436  ST R1, A                 Copy without changing flags.
02:1C  02:8438 010438  JSR P:$8E                Save return and branch via P.
02:1D  02:843A 01043A  SHR A, #12               Discard twelve fractional bits of the root. Return the integer in R0.
02:1E  02:843C 01043C  JMP $30                  Branch within page.
02:1F  02:843E 01043E  LD P, #$09               Command 1F. Heading in R2 from the signed words in R0 and R1.
02:20  02:8440 010440  JSR P:$5B                Save return and branch via P.
02:21  02:8442 010442  HALT                     Halt until next request.
02:22  02:8444 010444  LD P, #$04               Command 22. Use page 04 for left and right horizontal window boundaries.
02:23  02:8446 010446  JSR P:$00                Save return and branch via P.
02:24  02:8448 010448  HALT                     Halt until next request.
02:25  02:844A 01044A  LD A, R0                 Copy without changing flags.
02:26  02:844C 01044C  MUL A, R1                Signed product into MULH:MULL.
02:27  02:844E 01044E  NOP                      No register change.
02:28  02:8450 010450  LD A, MULL               Copy without changing flags.
02:29  02:8452 010452  ST R0, A                 Copy without changing flags.
02:2A  02:8454 010454  LD A, MULH               Copy without changing flags.
02:2B  02:8456 010456  ST R1, A                 Copy without changing flags.
02:2C  02:8458 010458  HALT                     Halt until next request.
02:2D  02:845A 01045A  LD P, #$0D               Load next far page.
02:2E  02:845C 01045C  JSR P:$00                Save return and branch via P.
02:2F  02:845E 01045E  HALT                     Halt until next request.
02:30  02:8460 010460  ST R0, A                 Copy without changing flags.
02:31  02:8462 010462  HALT                     Halt until next request.
02:32  02:8464 010464  ST R0, A                 Save the low 24 bits of the square sum for a fixed-point square root.
02:33  02:8466 010466  CMP A, K$000000          Test left minus right. Set NZCV.
02:34  02:8468 010468  JMP.Z $69                Zero returns immediately. Do not enter the leading-zero loop.
02:35  02:846A 01046A  CMP A, K$010000          Test left minus right. Set NZCV.
02:36  02:846C 01046C  JMP.C $39                Branch if C is set within page.
02:37  02:846E 01046E  AND A, #$FF              Logical result in A. Set NZ.
02:38  02:8470 010470  JMP.Z $6B                Use the data ROM shortcut for multiples of 256 below 65536.
02:39  02:8472 010472  LD A, K$000000           Copy without changing flags.
02:3A  02:8474 010474  ST R2, A                 Copy without changing flags.
02:3B  02:8476 010476  LD A, R0                 Copy without changing flags.
02:3C  02:8478 010478  ST R3, A                 Copy without changing flags.
02:3D  02:847A 01047A  LD A, #$18               Copy without changing flags.
02:3E  02:847C 01047C  ST R5, A                 At most 24 bit pairs, including twelve fractional result bits.
02:3F  02:847E 01047E  JSR $6F                  Feed two high bits at a time from R3 into R2.
02:40  02:8480 010480  LD A, R2                 Copy without changing flags.
02:41  02:8482 010482  CMP A, K$000000          Test left minus right. Set NZCV.
02:42  02:8484 010484  SKIP Z=1                 Skip one word on equality.
02:43  02:8486 010486  JMP $48                  Branch within page.
02:44  02:8488 010488  LD A, R5                 Copy without changing flags.
02:45  02:848A 01048A  SUB A, #$01              Subtract right from left into A. Set NZCV.
02:46  02:848C 01048C  ST R5, A                 Copy without changing flags.
02:47  02:848E 01048E  JMP $3F                  Skip a leading zero pair without appending a root bit.
02:48  02:8490 010490  LD A, K$000000           Copy without changing flags.
02:49  02:8492 010492  ST R1, A                 Copy without changing flags.
02:4A  02:8494 010494  ST R4, A                 Copy without changing flags.
02:4B  02:8496 010496  LD A, R1                 Open one bit in the partial root R1.
02:4C  02:8498 010498  SHL A, #1                Shift or rotate A. Set NZ.
02:4D  02:849A 01049A  ST R1, A                 Copy without changing flags.
02:4E  02:849C 01049C  LD A, R4                 Copy without changing flags.
02:4F  02:849E 01049E  SHL A, #1                Shift or rotate A. Set NZ.
02:50  02:84A0 0104A0  ADD A, #$01              Add into A. Set NZCV.
02:51  02:84A2 0104A2  ST R4, A                 Copy without changing flags.
02:52  02:84A4 0104A4  LD A, R2                 Copy without changing flags.
02:53  02:84A6 0104A6  SUB A, R4                Trial subtraction of four times the previous root plus one.
02:54  02:84A8 0104A8  JMP.C $59                C set accepts the subtraction. Otherwise keep the previous remainder.
02:55  02:84AA 0104AA  LD A, R4                 Copy without changing flags.
02:56  02:84AC 0104AC  SUB A, #$01              Subtract right from left into A. Set NZCV.
02:57  02:84AE 0104AE  ST R4, A                 Copy without changing flags.
02:58  02:84B0 0104B0  JMP $60                  Branch within page.
02:59  02:84B2 0104B2  ST R2, A                 Save the smaller remainder and set the low root bit.
02:5A  02:84B4 0104B4  LD A, R1                 Copy without changing flags.
02:5B  02:84B6 0104B6  ADD A, #$01              Add into A. Set NZCV.
02:5C  02:84B8 0104B8  ST R1, A                 Copy without changing flags.
02:5D  02:84BA 0104BA  LD A, R4                 Copy without changing flags.
02:5E  02:84BC 0104BC  ADD A, #$01              Add into A. Set NZCV.
02:5F  02:84BE 0104BE  ST R4, A                 Copy without changing flags.
02:60  02:84C0 0104C0  JSR $6F                  Save return and branch within page.
02:61  02:84C2 0104C2  LD A, R5                 Copy without changing flags.
02:62  02:84C4 0104C4  SUB A, #$01              Subtract right from left into A. Set NZCV.
02:63  02:84C6 0104C6  ST R5, A                 Copy without changing flags.
02:64  02:84C8 0104C8  CMP A, K$000000          Test left minus right. Set NZCV.
02:65  02:84CA 0104CA  SKIP Z=1                 Skip one word on equality.
02:66  02:84CC 0104CC  JMP $4B                  Branch within page.
02:67  02:84CE 0104CE  LD A, R1                 Return the fixed-point root. Command 15 keeps its integer part.
02:68  02:84D0 0104D0  RTS                      Restore page and PC from stack.
02:69  02:84D2 0104D2  LD A, K$000000           Copy without changing flags.
02:6A  02:84D4 0104D4  RTS                      Restore page and PC from stack.
02:6B  02:84D6 0104D6  LD A, R0                 Copy without changing flags.
02:6C  02:84D8 0104D8  SHR A, #8                High byte of a nonzero 16-bit radicand divisible by 256.
02:6D  02:84DA 0104DA  ST R0, A                 Copy without changing flags.
02:6E  02:84DC 0104DC  JMP $86                  Branch within page.
02:6F  02:84DE 0104DE  LD A, R2                 Shift the 48-bit R2:R3 pair twice. R2 receives the next two bits.
02:70  02:84E0 0104E0  SHL A, #1                Shift or rotate A. Set NZ.
02:71  02:84E2 0104E2  ST R2, A                 Copy without changing flags.
02:72  02:84E4 0104E4  LD A, R3                 Copy without changing flags.
02:73  02:84E6 0104E6  CMP A, K$800000          Test left minus right. Set NZCV.
02:74  02:84E8 0104E8  JSR.C $82                Save return and branch if C is set within page.
02:75  02:84EA 0104EA  LD A, R3                 Copy without changing flags.
02:76  02:84EC 0104EC  SHL A, #1                Shift or rotate A. Set NZ.
02:77  02:84EE 0104EE  ST R3, A                 Copy without changing flags.
02:78  02:84F0 0104F0  LD A, R2                 Copy without changing flags.
02:79  02:84F2 0104F2  SHL A, #1                Shift or rotate A. Set NZ.
02:7A  02:84F4 0104F4  ST R2, A                 Copy without changing flags.
02:7B  02:84F6 0104F6  LD A, R3                 Copy without changing flags.
02:7C  02:84F8 0104F8  CMP A, K$800000          Test left minus right. Set NZCV.
02:7D  02:84FA 0104FA  JSR.C $82                Save return and branch if C is set within page.
02:7E  02:84FC 0104FC  LD A, R3                 Copy without changing flags.
02:7F  02:84FE 0104FE  SHL A, #1                Shift or rotate A. Set NZ.
02:80  02:8500 010500  ST R3, A                 Copy without changing flags.
02:81  02:8502 010502  RTS                      Restore page and PC from stack.
02:82  02:8504 010504  LD A, R2                 Insert a one from the outgoing high bit of R3.
02:83  02:8506 010506  ADD A, #$01              Add into A. Set NZCV.
02:84  02:8508 010508  ST R2, A                 Copy without changing flags.
02:85  02:850A 01050A  RTS                      Restore page and PC from stack.
02:86  02:850C 01050C  LD A, #$01               Copy without changing flags.
02:87  02:850E 01050E  ADD A<<8, R0             Add into A. Set NZCV.
02:88  02:8510 010510  RDROM A                  Read square root word at $100 plus the reduced radicand.
02:89  02:8512 010512  LD A, ROM                Copy without changing flags.
02:8A  02:8514 010514  SHR A, #4                Shift or rotate A. Set NZ.
02:8B  02:8516 010516  RTS                      Restore page and PC from stack.
02:8C  02:8518 010518  LD A, R0                 Signed division. R3 and R4 receive magnitudes of numerator and divisor.
02:8D  02:851A 01051A  CMP A, K$000000          Test left minus right. Set NZCV.
02:8E  02:851C 01051C  JSR.N $E8                Save return and branch if N is set within page.
02:8F  02:851E 01051E  ST R3, A                 Copy without changing flags.
02:90  02:8520 010520  LD A, R1                 Copy without changing flags.
02:91  02:8522 010522  CMP A, K$000000          Test left minus right. Set NZCV.
02:92  02:8524 010524  JSR.N $E8                Save return and branch if N is set within page.
02:93  02:8526 010526  ST R4, A                 Copy without changing flags.
02:94  02:8528 010528  LD A, K$000000           Copy without changing flags.
02:95  02:852A 01052A  ST R2, A                 Initial remainder zero. R3 doubles as the quotient shift register.
02:96  02:852C 01052C  LD A, #$18               Copy without changing flags.
02:97  02:852E 01052E  ST R5, A                 Copy without changing flags.
02:98  02:8530 010530  LD A, R2                 Process one of 24 numerator bits, starting at bit 23.
02:99  02:8532 010532  SHL A, #1                Shift or rotate A. Set NZ.
02:9A  02:8534 010534  ST R2, A                 Copy without changing flags.
02:9B  02:8536 010536  LD A, R3                 Copy without changing flags.
02:9C  02:8538 010538  CMP A, K$800000          Test left minus right. Set NZCV.
02:9D  02:853A 01053A  SKIP C=1                 Skip one word on equality.
02:9E  02:853C 01053C  JMP $A2                  Branch within page.
02:9F  02:853E 01053E  LD A, R2                 Copy without changing flags.
02:A0  02:8540 010540  ADD A, #$01              Add into A. Set NZCV.
02:A1  02:8542 010542  ST R2, A                 Copy without changing flags.
02:A2  02:8544 010544  LD A, R3                 Copy without changing flags.
02:A3  02:8546 010546  SHL A, #1                Shift or rotate A. Set NZ.
02:A4  02:8548 010548  ST R3, A                 Copy without changing flags.
02:A5  02:854A 01054A  LD A, R2                 Copy without changing flags.
02:A6  02:854C 01054C  SUB A, R4                Subtract the divisor. C means no borrow and accepts equality.
02:A7  02:854E 01054E  SKIP C=1                 Skip one word on equality.
02:A8  02:8550 010550  JMP $AD                  Branch within page.
02:A9  02:8552 010552  ST R2, A                 Copy without changing flags.
02:AA  02:8554 010554  LD A, R3                 Copy without changing flags.
02:AB  02:8556 010556  ADD A, #$01              Set the low quotient bit after accepting the subtraction.
02:AC  02:8558 010558  ST R3, A                 Copy without changing flags.
02:AD  02:855A 01055A  LD A, R5                 Copy without changing flags.
02:AE  02:855C 01055C  SUB A, #$01              Subtract right from left into A. Set NZCV.
02:AF  02:855E 01055E  ST R5, A                 Copy without changing flags.
02:B0  02:8560 010560  SKIP Z=1                 Skip one word on equality.
02:B1  02:8562 010562  JMP $98                  Branch within page.
02:B2  02:8564 010564  LD A, R0                 Copy without changing flags.
02:B3  02:8566 010566  XOR A, R1                Opposite signs require a negative quotient. R0 and R1 retain the signs.
02:B4  02:8568 010568  AND A, K$800000          Logical result in A. Set NZ.
02:B5  02:856A 01056A  LD A, R3                 Copy without changing flags.
02:B6  02:856C 01056C  SKIP Z=1                 Z from the sign mask survives the load of the quotient.
02:B7  02:856E 01056E  JSR $E8                  Save return and branch within page.
02:B8  02:8570 010570  RTS                      Restore page and PC from stack.
02:B9  02:8572 010572  ADD A, #$80              Advance by a quarter turn for the X component.
02:BA  02:8574 010574  ST R0, A                 Vertical component enters here without the quarter turn.
02:BB  02:8576 010576  LD A, #$01               Copy without changing flags.
02:BC  02:8578 010578  ADD A<<8, #$FF           Add into A. Set NZCV.
02:BD  02:857A 01057A  AND A, R0                One full turn is 512 units. Keep nine bits.
02:BE  02:857C 01057C  CMP A, K$000100          Test left minus right. Set NZCV.
02:BF  02:857E 01057E  JMP.C $C3                Branch if C is set within page.
02:C0  02:8580 010580  CMP A, #$80              Test left minus right. Set NZCV.
02:C1  02:8582 010582  JMP.C $C9                Branch if C is set within page.
02:C2  02:8584 010584  JMP $C7                  Branch within page.
02:C3  02:8586 010586  SUB A, K$000100          Subtract right from left into A. Set NZCV.
02:C4  02:8588 010588  CMP A, #$80              Test left minus right. Set NZCV.
02:C5  02:858A 01058A  JMP.C $CF                Branch if C is set within page.
02:C6  02:858C 01058C  JMP $CC                  Branch within page.
02:C7  02:858E 01058E  ST R0, A                 Copy without changing flags.
02:C8  02:8590 010590  JMP $D3                  Branch within page.
02:C9  02:8592 010592  SUBR A, #$FF             Mirror the second quadrant across index 127.
02:CA  02:8594 010594  ST R0, A                 Copy without changing flags.
02:CB  02:8596 010596  JMP $D3                  Branch within page.
02:CC  02:8598 010598  ST R0, A                 Copy without changing flags.
02:CD  02:859A 01059A  JSR $D3                  Save return and branch within page.
02:CE  02:859C 01059C  JMP $E8                  Branch within page.
02:CF  02:859E 01059E  SUBR A, #$FF             Mirror the fourth quadrant before the lookup and negation.
02:D0  02:85A0 0105A0  ST R0, A                 Copy without changing flags.
02:D1  02:85A2 0105A2  JSR $D3                  Save return and branch within page.
02:D2  02:85A4 0105A4  JMP $E8                  Branch within page.
02:D3  02:85A6 0105A6  LD A, #$02               Copy without changing flags.
02:D4  02:85A8 0105A8  ADD A<<8, R0             Add into A. Set NZCV.
02:D5  02:85AA 0105AA  RDROM A                  Read a positive quarter wave coefficient at $200 plus the folded index.
02:D6  02:85AC 0105AC  LD A, ROM                Copy without changing flags.
02:D7  02:85AE 0105AE  SHR A, #1                Logical right shift precedes any negation. Index 111 has low byte 1.
02:D8  02:85B0 0105B0  RTS                      Restore page and PC from stack.
02:D9  02:85B2 0105B2  AND A, #$FF              Tangent lookup. Only the low angle byte survives.
02:DA  02:85B4 0105B4  ST R0, A                 Copy without changing flags.
02:DB  02:85B6 0105B6  CMP A, #$80              Test left minus right. Set NZCV.
02:DC  02:85B8 0105B8  JMP.C $DF                Branch if C is set within page.
02:DD  02:85BA 0105BA  ST R0, A                 Copy without changing flags.
02:DE  02:85BC 0105BC  JMP $E3                  Branch within page.
02:DF  02:85BE 0105BE  SUBR A, #$FF             Reflect angle 128 through 255 using 255 minus the input byte.
02:E0  02:85C0 0105C0  ST R0, A                 Copy without changing flags.
02:E1  02:85C2 0105C2  JSR $E3                  Save return and branch within page.
02:E2  02:85C4 0105C4  JMP $E8                  Branch within page.
02:E3  02:85C6 0105C6  LD A, #$03               Lookup word 300 plus the reflected or original angle, in hex.
02:E4  02:85C8 0105C8  ADD A<<8, R0             Add into A. Set NZCV.
02:E5  02:85CA 0105CA  RDROM A                  Select a 24-bit data ROM word.
02:E6  02:85CC 0105CC  LD A, ROM                Copy without changing flags.
02:E7  02:85CE 0105CE  RTS                      Restore page and PC from stack.
02:E8  02:85D0 0105D0  SUBR A, K$000000         Negate A before shifting a reflected tangent. Also used for division magnitudes.
02:E9  02:85D2 0105D2  RTS                      Restore page and PC from stack.
```

## Page 03

```asm
CX4    SNES    File    Instruction              Effect
03:00  02:8600 010600  LD A, #$00               Copy without changing flags.
03:01  02:8602 010602  ST R8, A                 Copy without changing flags.
03:02  02:8604 010604  LD A, R7                 Copy without changing flags.
03:03  02:8606 010606  SHR A, #8                Shift or rotate A. Set NZ.
03:04  02:8608 010608  XOR A, K$FFFFFF          Logical result in A. Set NZ.
03:05  02:860A 01060A  ADD A, #$01              Add into A. Set NZCV.
03:06  02:860C 01060C  ST MAR, A                Copy without changing flags.
03:07  02:860E 01060E  LD A, R7                 Copy without changing flags.
03:08  02:8610 010610  AND A, #$FF              Logical result in A. Set NZ.
03:09  02:8612 010612  ST R7, A                 Copy without changing flags.
03:0A  02:8614 010614  SHR A, #3                Shift or rotate A. Set NZ.
03:0B  02:8616 010616  MUL A, R3                Signed product into MULH:MULL.
03:0C  02:8618 010618  NOP                      No register change.
03:0D  02:861A 01061A  LD A, MULL               Copy without changing flags.
03:0E  02:861C 01061C  SHL A, #2                Shift or rotate A. Set NZ.
03:0F  02:861E 01061E  ST DPR, A                Copy without changing flags.
03:10  02:8620 010620  LD A, R0                 Copy without changing flags.
03:11  02:8622 010622  ST R12, A                Copy without changing flags.
03:12  02:8624 010624  AND A, #$7F              Logical result in A. Set NZ.
03:13  02:8626 010626  ST RAM, A                Copy without changing flags.
03:14  02:8628 010628  LD A, R12                Copy without changing flags.
03:15  02:862A 01062A  AND A, #$80              Logical result in A. Set NZ.
03:16  02:862C 01062C  JMP.Z $2A                Branch if Z is set within page.
03:17  02:862E 01062E  LD A, RAM                Copy without changing flags.
03:18  02:8630 010630  AND A, #$7F              Logical result in A. Set NZ.
03:19  02:8632 010632  JMP.Z $24                Branch if Z is set within page.
03:1A  02:8634 010634  LD A, #$03               Copy without changing flags.
03:1B  02:8636 010636  ADD A<<8, #$80           Add into A. Set NZCV.
03:1C  02:8638 010638  OR A, RAM                Logical result in A. Set NZ.
03:1D  02:863A 01063A  RDROM A                  Select a 24-bit data ROM word.
03:1E  02:863C 01063C  LD A, ROM                Copy without changing flags.
03:1F  02:863E 01063E  SHR A, #12               Shift or rotate A. Set NZ.
03:20  02:8640 010640  ST R9, A                 Copy without changing flags.
03:21  02:8642 010642  LD A, #$02               Copy without changing flags.
03:22  02:8644 010644  ADD A<<8, #$00           Add into A. Set NZCV.
03:23  02:8646 010646  JMP $3C                  Branch within page.
03:24  02:8648 010648  LD A, #$01               Copy without changing flags.
03:25  02:864A 01064A  SHL A, #12               Shift or rotate A. Set NZ.
03:26  02:864C 01064C  ST R9, A                 Copy without changing flags.
03:27  02:864E 01064E  LD A, #$00               Copy without changing flags.
03:28  02:8650 010650  ST R10, A                Copy without changing flags.
03:29  02:8652 010652  JMP $41                  Branch within page.
03:2A  02:8654 010654  LD A, RAM                Copy without changing flags.
03:2B  02:8656 010656  AND A, #$7F              Logical result in A. Set NZ.
03:2C  02:8658 010658  SKIP Z=1                 Skip one word on equality.
03:2D  02:865A 01065A  JMP $33                  Branch within page.
03:2E  02:865C 01065C  ST R9, A                 Copy without changing flags.
03:2F  02:865E 01065E  LD A, #$01               Copy without changing flags.
03:30  02:8660 010660  SHL A, #12               Shift or rotate A. Set NZ.
03:31  02:8662 010662  ST R10, A                Copy without changing flags.
03:32  02:8664 010664  JMP $41                  Branch within page.
03:33  02:8666 010666  LD A, #$02               Copy without changing flags.
03:34  02:8668 010668  ADD A<<8, #$00           Add into A. Set NZCV.
03:35  02:866A 01066A  OR A, RAM                Logical result in A. Set NZ.
03:36  02:866C 01066C  RDROM A                  Select a 24-bit data ROM word.
03:37  02:866E 01066E  LD A, ROM                Copy without changing flags.
03:38  02:8670 010670  SHR A, #12               Shift or rotate A. Set NZ.
03:39  02:8672 010672  ST R9, A                 Copy without changing flags.
03:3A  02:8674 010674  LD A, #$03               Copy without changing flags.
03:3B  02:8676 010676  ADD A<<8, #$80           Add into A. Set NZCV.
03:3C  02:8678 010678  OR A, RAM                Logical result in A. Set NZ.
03:3D  02:867A 01067A  RDROM A                  Select a 24-bit data ROM word.
03:3E  02:867C 01067C  LD A, ROM                Copy without changing flags.
03:3F  02:867E 01067E  SHR A, #12               Shift or rotate A. Set NZ.
03:40  02:8680 010680  ST R10, A                Copy without changing flags.
03:41  02:8682 010682  LD A, R12                Copy without changing flags.
03:42  02:8684 010684  SHL A, #15               Shift or rotate A. Set NZ.
03:43  02:8686 010686  SKIP N=1                 Skip one word on equality.
03:44  02:8688 010688  JMP $49                  Branch within page.
03:45  02:868A 01068A  LD A, R9                 Copy without changing flags.
03:46  02:868C 01068C  XOR A, K$FFFFFF          Logical result in A. Set NZ.
03:47  02:868E 01068E  ADD A, #$01              Add into A. Set NZCV.
03:48  02:8690 010690  ST R9, A                 Copy without changing flags.
03:49  02:8692 010692  LD A, R12                Copy without changing flags.
03:4A  02:8694 010694  SHR A, #7                Shift or rotate A. Set NZ.
03:4B  02:8696 010696  ADD A, #$01              Add into A. Set NZCV.
03:4C  02:8698 010698  AND A, #$03              Logical result in A. Set NZ.
03:4D  02:869A 01069A  CMP A, #$02              Test left minus right. Set NZCV.
03:4E  02:869C 01069C  SKIP C=1                 Skip one word on equality.
03:4F  02:869E 01069E  JMP $54                  Branch within page.
03:50  02:86A0 0106A0  LD A, R10                Copy without changing flags.
03:51  02:86A2 0106A2  XOR A, K$FFFFFF          Logical result in A. Set NZ.
03:52  02:86A4 0106A4  ADD A, #$01              Add into A. Set NZCV.
03:53  02:86A6 0106A6  ST R10, A                Copy without changing flags.
03:54  02:86A8 0106A8  LD A, R7                 Copy without changing flags.
03:55  02:86AA 0106AA  SUB A, R2                Subtract right from left into A. Set NZCV.
03:56  02:86AC 0106AC  ST R12, A                Copy without changing flags.
03:57  02:86AE 0106AE  LD A, R8                 Copy without changing flags.
03:58  02:86B0 0106B0  SUB A, R1                Subtract right from left into A. Set NZCV.
03:59  02:86B2 0106B2  ST R11, A                Copy without changing flags.
03:5A  02:86B4 0106B4  MUL A, R10               Signed product into MULH:MULL.
03:5B  02:86B6 0106B6  NOP                      No register change.
03:5C  02:86B8 0106B8  LD A, MULL               Copy without changing flags.
03:5D  02:86BA 0106BA  ST R13, A                Copy without changing flags.
03:5E  02:86BC 0106BC  LD A, R12                Copy without changing flags.
03:5F  02:86BE 0106BE  MUL A, R9                Signed product into MULH:MULL.
03:60  02:86C0 0106C0  LD A, R13                Copy without changing flags.
03:61  02:86C2 0106C2  SUB A, MULL              Subtract right from left into A. Set NZCV.
03:62  02:86C4 0106C4  MUL A, R5                Signed product into MULH:MULL.
03:63  02:86C6 0106C6  NOP                      No register change.
03:64  02:86C8 0106C8  LD A, MULH               Copy without changing flags.
03:65  02:86CA 0106CA  ADD A, R1                Add into A. Set NZCV.
03:66  02:86CC 0106CC  ST R13, A                Copy without changing flags.
03:67  02:86CE 0106CE  LD A, R11                Copy without changing flags.
03:68  02:86D0 0106D0  MUL A, R9                Signed product into MULH:MULL.
03:69  02:86D2 0106D2  NOP                      No register change.
03:6A  02:86D4 0106D4  LD A, MULL               Copy without changing flags.
03:6B  02:86D6 0106D6  ST R14, A                Copy without changing flags.
03:6C  02:86D8 0106D8  LD A, R12                Copy without changing flags.
03:6D  02:86DA 0106DA  MUL A, R10               Signed product into MULH:MULL.
03:6E  02:86DC 0106DC  NOP                      No register change.
03:6F  02:86DE 0106DE  LD A, MULL               Copy without changing flags.
03:70  02:86E0 0106E0  ADD A, R14               Add into A. Set NZCV.
03:71  02:86E2 0106E2  MUL A, R6                Signed product into MULH:MULL.
03:72  02:86E4 0106E4  NOP                      No register change.
03:73  02:86E6 0106E6  LD A, MULH               Copy without changing flags.
03:74  02:86E8 0106E8  ADD A, R2                Add into A. Set NZCV.
03:75  02:86EA 0106EA  ST R15, A                Copy without changing flags.
03:76  02:86EC 0106EC  JSR $88                  Save return and branch within page.
03:77  02:86EE 0106EE  LD A, R8                 Copy without changing flags.
03:78  02:86F0 0106F0  ADD A, #$01              Add into A. Set NZCV.
03:79  02:86F2 0106F2  ST R8, A                 Copy without changing flags.
03:7A  02:86F4 0106F4  CMP A, R3                Test left minus right. Set NZCV.
03:7B  02:86F6 0106F6  SKIP Z=1                 Skip one word on equality.
03:7C  02:86F8 0106F8  JMP $58                  Branch within page.
03:7D  02:86FA 0106FA  LD A, #$00               Copy without changing flags.
03:7E  02:86FC 0106FC  ST R8, A                 Copy without changing flags.
03:7F  02:86FE 0106FE  LD A, R7                 Copy without changing flags.
03:80  02:8700 010700  ADD A, #$01              Add into A. Set NZCV.
03:81  02:8702 010702  ST R7, A                 Copy without changing flags.
03:82  02:8704 010704  INC MAR                  Advance external address by one byte.
03:83  02:8706 010706  LD A, MAR                Copy without changing flags.
03:84  02:8708 010708  ADD A, #$00              Add into A. Set NZCV.
03:85  02:870A 01070A  SKIP Z=1                 Skip one word on equality.
03:86  02:870C 01070C  JMP $54                  Branch within page.
03:87  02:870E 01070E  HALT                     Halt until next request.
03:88  02:8710 010710  LD A, R8                 Copy without changing flags.
03:89  02:8712 010712  AND A, #$F8              Logical result in A. Set NZ.
03:8A  02:8714 010714  SHL A, #2                Shift or rotate A. Set NZ.
03:8B  02:8716 010716  ST R14, A                Copy without changing flags.
03:8C  02:8718 010718  LD A, R7                 Copy without changing flags.
03:8D  02:871A 01071A  AND A, #$07              Logical result in A. Set NZ.
03:8E  02:871C 01071C  OR A<<1, R14             Logical result in A. Set NZ.
03:8F  02:871E 01071E  ST R14, A                Copy without changing flags.
03:90  02:8720 010720  LD A, R7                 Copy without changing flags.
03:91  02:8722 010722  AND A, #$F8              Logical result in A. Set NZ.
03:92  02:8724 010724  SHR A, #3                Shift or rotate A. Set NZ.
03:93  02:8726 010726  MUL A, R3                Signed product into MULH:MULL.
03:94  02:8728 010728  NOP                      No register change.
03:95  02:872A 01072A  LD A, MULL               Copy without changing flags.
03:96  02:872C 01072C  SHL A, #2                Shift or rotate A. Set NZ.
03:97  02:872E 01072E  ADD A, R14               Add into A. Set NZCV.
03:98  02:8730 010730  ST DPR, A                Copy without changing flags.
03:99  02:8732 010732  LD A, R13                Copy without changing flags.
03:9A  02:8734 010734  CMP A, R3                Test left minus right. Set NZCV.
03:9B  02:8736 010736  JMP.C $A0                Branch if C is set within page.
03:9C  02:8738 010738  LD A, R15                Copy without changing flags.
03:9D  02:873A 01073A  CMP A, R4                Test left minus right. Set NZCV.
03:9E  02:873C 01073C  SKIP C=1                 Skip one word on equality.
03:9F  02:873E 01073E  JMP $A2                  Branch within page.
03:A0  02:8740 010740  LD A, #$00               Copy without changing flags.
03:A1  02:8742 010742  JMP $B1                  Branch within page.
03:A2  02:8744 010744  MUL A, R3                Signed product into MULH:MULL.
03:A3  02:8746 010746  LD A, R13                Copy without changing flags.
03:A4  02:8748 010748  ADD A, MULL              Add into A. Set NZCV.
03:A5  02:874A 01074A  ST R13, A                Copy without changing flags.
03:A6  02:874C 01074C  LD A, #$0C               Copy without changing flags.
03:A7  02:874E 01074E  ADD A<<8, R13            Add into A. Set NZCV.
03:A8  02:8750 010750  SHR A, #1                Shift or rotate A. Set NZ.
03:A9  02:8752 010752  RDRAM RAM.0, [A]         Read internal byte into latch.
03:AA  02:8754 010754  LD A, RAM                Copy without changing flags.
03:AB  02:8756 010756  SWAP A, R13              Exchange A with a general register.
03:AC  02:8758 010758  SHL A, #23               Shift or rotate A. Set NZ.
03:AD  02:875A 01075A  SWAP A, R13              Exchange A with a general register.
03:AE  02:875C 01075C  SKIP N=0                 Skip one word on equality.
03:AF  02:875E 01075E  SHR A, #4                Shift or rotate A. Set NZ.
03:B0  02:8760 010760  AND A, #$0F              Logical result in A. Set NZ.
03:B1  02:8762 010762  ST R13, A                Copy without changing flags.
03:B2  02:8764 010764  RDRAM RAM.0, [DPR+$11]   Read internal byte into latch.
03:B3  02:8766 010766  LD A, RAM                Copy without changing flags.
03:B4  02:8768 010768  SHL A, #1                Shift or rotate A. Set NZ.
03:B5  02:876A 01076A  SWAP A, R13              Exchange A with a general register.
03:B6  02:876C 01076C  SHL A, #20               Shift or rotate A. Set NZ.
03:B7  02:876E 01076E  SWAP A, R13              Exchange A with a general register.
03:B8  02:8770 010770  SKIP N=0                 Skip one word on equality.
03:B9  02:8772 010772  OR A, #$01               Logical result in A. Set NZ.
03:BA  02:8774 010774  ST RAM, A                Copy without changing flags.
03:BB  02:8776 010776  WRRAM [DPR+$11], RAM.0   Write internal byte from latch.
03:BC  02:8778 010778  RDRAM RAM.0, [DPR+$10]   Read internal byte into latch.
03:BD  02:877A 01077A  LD A, RAM                Copy without changing flags.
03:BE  02:877C 01077C  SHL A, #1                Shift or rotate A. Set NZ.
03:BF  02:877E 01077E  SWAP A, R13              Exchange A with a general register.
03:C0  02:8780 010780  SHL A, #1                Shift or rotate A. Set NZ.
03:C1  02:8782 010782  SWAP A, R13              Exchange A with a general register.
03:C2  02:8784 010784  SKIP N=0                 Skip one word on equality.
03:C3  02:8786 010786  OR A, #$01               Logical result in A. Set NZ.
03:C4  02:8788 010788  ST RAM, A                Copy without changing flags.
03:C5  02:878A 01078A  WRRAM [DPR+$10], RAM.0   Write internal byte from latch.
03:C6  02:878C 01078C  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
03:C7  02:878E 01078E  LD A, RAM                Copy without changing flags.
03:C8  02:8790 010790  SHL A, #1                Shift or rotate A. Set NZ.
03:C9  02:8792 010792  SWAP A, R13              Exchange A with a general register.
03:CA  02:8794 010794  SHL A, #1                Shift or rotate A. Set NZ.
03:CB  02:8796 010796  SWAP A, R13              Exchange A with a general register.
03:CC  02:8798 010798  SKIP N=0                 Skip one word on equality.
03:CD  02:879A 01079A  OR A, #$01               Logical result in A. Set NZ.
03:CE  02:879C 01079C  ST RAM, A                Copy without changing flags.
03:CF  02:879E 01079E  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
03:D0  02:87A0 0107A0  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
03:D1  02:87A2 0107A2  LD A, RAM                Copy without changing flags.
03:D2  02:87A4 0107A4  SHL A, #1                Shift or rotate A. Set NZ.
03:D3  02:87A6 0107A6  SWAP A, R13              Exchange A with a general register.
03:D4  02:87A8 0107A8  SHL A, #1                Shift or rotate A. Set NZ.
03:D5  02:87AA 0107AA  SWAP A, R13              Exchange A with a general register.
03:D6  02:87AC 0107AC  SKIP N=0                 Skip one word on equality.
03:D7  02:87AE 0107AE  OR A, #$01               Logical result in A. Set NZ.
03:D8  02:87B0 0107B0  ST RAM, A                Copy without changing flags.
03:D9  02:87B2 0107B2  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
03:DA  02:87B4 0107B4  RTS                      Restore page and PC from stack.
03:DB  02:87B6 0107B6  LD P, #$02               Command 13 retains all 24 speed bits in R1.
03:DC  02:87B8 0107B8  LD A, #$01               Copy without changing flags.
03:DD  02:87BA 0107BA  ADD A<<8, #$FF           Add into A. Set NZCV.
03:DE  02:87BC 0107BC  AND A, R0                Logical result in A. Set NZ.
03:DF  02:87BE 0107BE  ST R4, A                 Copy without changing flags.
03:E0  02:87C0 0107C0  JSR P:$B9                Save return and branch via P.
03:E1  02:87C2 0107C2  ASR A, #7                Shift or rotate A. Set NZ.
03:E2  02:87C4 0107C4  MUL A, R1                Multiply the signed reduced X coefficient by R1.
03:E3  02:87C6 0107C6  NOP                      No register change.
03:E4  02:87C8 0107C8  LD A, MULL               Copy without changing flags.
03:E5  02:87CA 0107CA  SHR A, #8                Shift or rotate A. Set NZ.
03:E6  02:87CC 0107CC  ST R5, A                 Copy without changing flags.
03:E7  02:87CE 0107CE  LD A, MULH               Copy without changing flags.
03:E8  02:87D0 0107D0  ADD A<<16, R5            Add into A. Set NZCV.
03:E9  02:87D2 0107D2  ST R2, A                 R2 receives product bits 8 through 31. The host reads its upper word.
03:EA  02:87D4 0107D4  LD A, R4                 Copy without changing flags.
03:EB  02:87D6 0107D6  JSR P:$BA                Save return and branch via P.
03:EC  02:87D8 0107D8  ASR A, #7                Shift or rotate A. Set NZ.
03:ED  02:87DA 0107DA  MUL A, R1                Signed product into MULH:MULL.
03:EE  02:87DC 0107DC  NOP                      No register change.
03:EF  02:87DE 0107DE  LD A, MULL               Copy without changing flags.
03:F0  02:87E0 0107E0  SHR A, #8                Shift or rotate A. Set NZ.
03:F1  02:87E2 0107E2  ST R5, A                 Copy without changing flags.
03:F2  02:87E4 0107E4  LD A, MULH               Copy without changing flags.
03:F3  02:87E6 0107E6  ADD A<<16, R5            Add into A. Set NZCV.
03:F4  02:87E8 0107E8  ST R3, A                 R3 receives the corresponding vertical component.
03:F5  02:87EA 0107EA  HALT                     Halt until next request.
```

## Page 04

```asm
CX4    SNES    File    Instruction              Effect
04:00  02:8800 010800  LD P, #$02               Save R0 in R14 before lookup. R0 is scratch for both angles.
04:01  02:8802 010802  LD A, R0                 Copy without changing flags.
04:02  02:8804 010804  ST R14, A                Copy without changing flags.
04:03  02:8806 010806  LD A, R4                 Copy without changing flags.
04:04  02:8808 010808  JSR P:$D9                Save return and branch via P.
04:05  02:880A 01080A  ASR A, #8                Shift the signed left tangent from 16 fractional bits to eight for R8.
04:06  02:880C 01080C  ST R8, A                 Copy without changing flags.
04:07  02:880E 01080E  LD A, R5                 Copy without changing flags.
04:08  02:8810 010810  JSR P:$D9                Save return and branch via P.
04:09  02:8812 010812  ASR A, #8                Shift the signed right tangent for R9. A negative remainder rounds down.
04:0A  02:8814 010814  ST R9, A                 Copy without changing flags.
04:0B  02:8816 010816  LD A, #$08               Initialize the row pointers R10 and R11 at internal 800 and 900 hex.
04:0C  02:8818 010818  ADD A<<8, #$00           Add into A. Set NZCV.
04:0D  02:881A 01081A  ST R10, A                Copy without changing flags.
04:0E  02:881C 01081C  ADD A, K$000100          Add into A. Set NZCV.
04:0F  02:881E 01081E  ST R11, A                Copy without changing flags.
04:10  02:8820 010820  LD A, R2                 Convert the X origin from pixels into the accumulator units in R12.
04:11  02:8822 010822  SHL A, #8                Shift or rotate A. Set NZ.
04:12  02:8824 010824  ST R12, A                Copy without changing flags.
04:13  02:8826 010826  ADD A, R6                Add the right offset in subpixels. R13 need not start at R12.
04:14  02:8828 010828  ST R13, A                Copy without changing flags.
04:15  02:882A 01082A  LD A, R3                 Copy without changing flags.
04:16  02:882C 01082C  SUB A, R1                Height is anchor Y minus scroll Y. C means the anchor is at or below the top.
04:17  02:882E 01082E  JMP.C $29                Branch if C is set within page.
04:18  02:8830 010830  SUBR A, K$000000         Subtract left from right into A. Set NZCV.
04:19  02:8832 010832  ST R15, A                Copy without changing flags.
04:1A  02:8834 010834  LD A, R12                For a negative height advance both positions once more than its magnitude.
04:1B  02:8836 010836  ADD A, R8                Add into A. Set NZCV.
04:1C  02:8838 010838  JSR $4D                  Save return and branch within page.
04:1D  02:883A 01083A  ST R12, A                Copy without changing flags.
04:1E  02:883C 01083C  LD A, R13                Copy without changing flags.
04:1F  02:883E 01083E  ADD A, R9                Add into A. Set NZCV.
04:20  02:8840 010840  JSR $4D                  Save return and branch within page.
04:21  02:8842 010842  ST R13, A                Copy without changing flags.
04:22  02:8844 010844  LD A, R15                Copy without changing flags.
04:23  02:8846 010846  SUB A, #$01              Subtract right from left into A. Set NZCV.
04:24  02:8848 010848  ST R15, A                Copy without changing flags.
04:25  02:884A 01084A  SKIP N=1                 Repeat through zero. Stop on the first decrement with N set.
04:26  02:884C 01084C  JMP $1A                  Branch within page.
04:27  02:884E 01084E  LD A, #$DF               Copy without changing flags.
04:28  02:8850 010850  JMP $31                  Branch within page.
04:29  02:8852 010852  CMPR A, #$DF             Compare 223 against the nonnegative height. Larger values use prefix only.
04:2A  02:8854 010854  JMP.C $2D                Branch if C is set within page.
04:2B  02:8856 010856  JSR $7F                  Save return and branch within page.
04:2C  02:8858 010858  JMP $4C                  Branch within page.
04:2D  02:885A 01085A  JSR $7F                  Save return and branch within page.
04:2E  02:885C 01085C  LD A, R3                 Copy without changing flags.
04:2F  02:885E 01085E  SUB A, R1                Subtract right from left into A. Set NZCV.
04:30  02:8860 010860  SUBR A, #$E0             Initialize remaining rows with 224 minus the height. The loop includes zero.
04:31  02:8862 010862  ST R15, A                Copy without changing flags.
04:32  02:8864 010864  LD A, R12                Add both slopes before emitting a row. Clamp each signed sum at zero.
04:33  02:8866 010866  ADD A, R8                Add into A. Set NZCV.
04:34  02:8868 010868  JSR $4D                  Save return and branch within page.
04:35  02:886A 01086A  ST R12, A                Copy without changing flags.
04:36  02:886C 01086C  JSR $52                  Save return and branch within page.
04:37  02:886E 01086E  LD A, R10                Copy without changing flags.
04:38  02:8870 010870  WRRAM [A], RAM.0         Save the clipped left edge. The check at 04:40 can overwrite both edges.
04:39  02:8872 010872  LD A, R13                Copy without changing flags.
04:3A  02:8874 010874  ADD A, R9                Add into A. Set NZCV.
04:3B  02:8876 010876  JSR $4D                  Save return and branch within page.
04:3C  02:8878 010878  ST R13, A                Copy without changing flags.
04:3D  02:887A 01087A  JSR $52                  Save return and branch within page.
04:3E  02:887C 01087C  LD A, R11                Copy without changing flags.
04:3F  02:887E 01087E  WRRAM [A], RAM.0         Save the clipped right edge at the same row of the adjacent page.
04:40  02:8880 010880  JSR $5C                  Save return and branch within page.
04:41  02:8882 010882  LD A, R10                Advance both row pointers. R15 still counts body iterations through zero.
04:42  02:8884 010884  ADD A, #$01              Add into A. Set NZCV.
04:43  02:8886 010886  ST R10, A                Copy without changing flags.
04:44  02:8888 010888  LD A, R11                Copy without changing flags.
04:45  02:888A 01088A  ADD A, #$01              Add into A. Set NZCV.
04:46  02:888C 01088C  ST R11, A                Copy without changing flags.
04:47  02:888E 01088E  LD A, R15                Copy without changing flags.
04:48  02:8890 010890  SUB A, #$01              Subtract right from left into A. Set NZCV.
04:49  02:8892 010892  ST R15, A                Copy without changing flags.
04:4A  02:8894 010894  SKIP N=1                 Skip one word on equality.
04:4B  02:8896 010896  JMP $32                  Branch within page.
04:4C  02:8898 010898  JMP $66                  Branch within page.
04:4D  02:889A 01089A  CMP A, K$000000          Clamp a negative accumulator to zero before the next addition.
04:4E  02:889C 01089C  JMP.N $50                Branch if N is set within page.
04:4F  02:889E 01089E  RTS                      Restore page and PC from stack.
04:50  02:88A0 0108A0  LD A, K$000000           Copy without changing flags.
04:51  02:88A2 0108A2  RTS                      Restore page and PC from stack.
04:52  02:88A4 0108A4  ASR A, #8                Convert to integer X, remove the camera offset, clip to 0 through 255.
04:53  02:88A6 0108A6  SUB A, R14               Subtract right from left into A. Set NZCV.
04:54  02:88A8 0108A8  JMP.N $59                Branch if N is set within page.
04:55  02:88AA 0108AA  CMP A, K$000100          Test left minus right. Set NZCV.
04:56  02:88AC 0108AC  JMP.N $5A                Branch if N is set within page.
04:57  02:88AE 0108AE  LD A, #$FF               Copy without changing flags.
04:58  02:88B0 0108B0  JMP $5A                  Branch within page.
04:59  02:88B2 0108B2  LD A, #$00               Copy without changing flags.
04:5A  02:88B4 0108B4  ST RAM, A                Copy without changing flags.
04:5B  02:88B6 0108B6  RTS                      Restore page and PC from stack.
04:5C  02:88B8 0108B8  LD A, R14                Compare in subpixels. A left edge at or past scroll plus 256 disables the row.
04:5D  02:88BA 0108BA  CMP A<<8, R12            Test left minus right. Set NZCV.
04:5E  02:88BC 0108BC  JMP.C $63                Branch if C is set within page.
04:5F  02:88BE 0108BE  ADD A, K$000100          Add into A. Set NZCV.
04:60  02:88C0 0108C0  CMPR A<<8, R12           Test right minus left. Set NZCV.
04:61  02:88C2 0108C2  JMP.C $94                Branch if C is set within page.
04:62  02:88C4 0108C4  RTS                      Restore page and PC from stack.
04:63  02:88C6 0108C6  CMP A<<8, R13            If left is at or behind the near edge, disable only if right is too.
04:64  02:88C8 0108C8  JMP.C $94                Branch if C is set within page.
04:65  02:88CA 0108CA  RTS                      Restore page and PC from stack.
04:66  02:88CC 0108CC  LD A, #$21               Restart at row 223. Write through 255 even if the body reached these rows.
04:67  02:88CE 0108CE  ST R15, A                Copy without changing flags.
04:68  02:88D0 0108D0  LD A, #$08               Copy without changing flags.
04:69  02:88D2 0108D2  ADD A<<8, #$DF           Add into A. Set NZCV.
04:6A  02:88D4 0108D4  ST R10, A                Copy without changing flags.
04:6B  02:88D6 0108D6  ADD A, K$000100          Add into A. Set NZCV.
04:6C  02:88D8 0108D8  ST R11, A                Copy without changing flags.
04:6D  02:88DA 0108DA  LD A, K$00FFFF           Copy without changing flags.
04:6E  02:88DC 0108DC  ST RAM, A                Copy without changing flags.
04:6F  02:88DE 0108DE  LD A, R10                Copy without changing flags.
04:70  02:88E0 0108E0  WRRAM [A], RAM.1         Write internal byte from latch.
04:71  02:88E2 0108E2  LD A, R11                Copy without changing flags.
04:72  02:88E4 0108E4  WRRAM [A], RAM.2         Write internal byte from latch.
04:73  02:88E6 0108E6  LD A, R10                Copy without changing flags.
04:74  02:88E8 0108E8  ADD A, #$01              Add into A. Set NZCV.
04:75  02:88EA 0108EA  ST R10, A                Copy without changing flags.
04:76  02:88EC 0108EC  LD A, R11                Copy without changing flags.
04:77  02:88EE 0108EE  ADD A, #$01              Add into A. Set NZCV.
04:78  02:88F0 0108F0  ST R11, A                Copy without changing flags.
04:79  02:88F2 0108F2  LD A, R15                Copy without changing flags.
04:7A  02:88F4 0108F4  SUB A, #$01              Subtract right from left into A. Set NZCV.
04:7B  02:88F6 0108F6  ST R15, A                Copy without changing flags.
04:7C  02:88F8 0108F8  SKIP Z=1                 Skip one word on equality.
04:7D  02:88FA 0108FA  JMP $6F                  Branch within page.
04:7E  02:88FC 0108FC  RTS                      Restore page and PC from stack.
04:7F  02:88FE 0108FE  CMP A, K$000000          No prefix at zero height. Positive heights through 223 include the anchor row.
04:80  02:8900 010900  JMP.Z $93                Branch if Z is set within page.
04:81  02:8902 010902  CMP A, #$DF              Test left minus right. Set NZCV.
04:82  02:8904 010904  JMP.C $85                Branch if C is set within page.
04:83  02:8906 010906  ST R15, A                Copy without changing flags.
04:84  02:8908 010908  JMP $87                  Branch within page.
04:85  02:890A 01090A  LD A, #$DF               Cap the leading disabled count at 224 writes including counter zero.
04:86  02:890C 01090C  ST R15, A                Copy without changing flags.
04:87  02:890E 01090E  JSR $94                  Save return and branch within page.
04:88  02:8910 010910  LD A, R10                Copy without changing flags.
04:89  02:8912 010912  ADD A, #$01              Add into A. Set NZCV.
04:8A  02:8914 010914  ST R10, A                Copy without changing flags.
04:8B  02:8916 010916  LD A, R11                Copy without changing flags.
04:8C  02:8918 010918  ADD A, #$01              Add into A. Set NZCV.
04:8D  02:891A 01091A  ST R11, A                Copy without changing flags.
04:8E  02:891C 01091C  LD A, R15                Copy without changing flags.
04:8F  02:891E 01091E  SUB A, #$01              Subtract right from left into A. Set NZCV.
04:90  02:8920 010920  ST R15, A                Copy without changing flags.
04:91  02:8922 010922  SKIP N=1                 Skip one word on equality.
04:92  02:8924 010924  JMP $87                  Branch within page.
04:93  02:8926 010926  RTS                      Restore page and PC from stack.
04:94  02:8928 010928  LD A, K$00FFFF           Overwrite both edge bytes with the disabled pair 255 and 0.
04:95  02:892A 01092A  ST RAM, A                Copy without changing flags.
04:96  02:892C 01092C  LD A, R10                Copy without changing flags.
04:97  02:892E 01092E  WRRAM [A], RAM.1         Write internal byte from latch.
04:98  02:8930 010930  LD A, R11                Copy without changing flags.
04:99  02:8932 010932  WRRAM [A], RAM.2         Write internal byte from latch.
04:9A  02:8934 010934  RTS                      Restore page and PC from stack.
```

## Page 05

```asm
CX4    SNES    File    Instruction              Effect
05:00  02:8A00 010A00  LD A, R1                 Copy without changing flags.
05:01  02:8A02 010A02  LD PH, #$00              Replace only the indicated bits of P.
05:02  02:8A04 010A04  LD PL, #$06              Replace only the indicated bits of P.
05:03  02:8A06 010A06  JSR P:$30                Save return and branch via P.
05:04  02:8A08 010A08  LD A, R9                 Copy without changing flags.
05:05  02:8A0A 010A0A  ST R5, A                 Copy without changing flags.
05:06  02:8A0C 010A0C  LD A, R10                Copy without changing flags.
05:07  02:8A0E 010A0E  ST R6, A                 Copy without changing flags.
05:08  02:8A10 010A10  LD A, R2                 Copy without changing flags.
05:09  02:8A12 010A12  LD PH, #$00              Replace only the indicated bits of P.
05:0A  02:8A14 010A14  LD PL, #$06              Replace only the indicated bits of P.
05:0B  02:8A16 010A16  JSR P:$30                Save return and branch via P.
05:0C  02:8A18 010A18  LD A, R9                 Copy without changing flags.
05:0D  02:8A1A 010A1A  ST R7, A                 Copy without changing flags.
05:0E  02:8A1C 010A1C  LD A, R10                Copy without changing flags.
05:0F  02:8A1E 010A1E  ST R8, A                 Copy without changing flags.
05:10  02:8A20 010A20  LD A, R3                 Copy without changing flags.
05:11  02:8A22 010A22  LD PH, #$00              Replace only the indicated bits of P.
05:12  02:8A24 010A24  LD PL, #$06              Replace only the indicated bits of P.
05:13  02:8A26 010A26  JSR P:$30                Save return and branch via P.
05:14  02:8A28 010A28  LD A, #$00               Copy without changing flags.
05:15  02:8A2A 010A2A  ST DPR, A                Copy without changing flags.
05:16  02:8A2C 010A2C  LD A, R3                 Copy without changing flags.
05:17  02:8A2E 010A2E  ASR A, #8                Shift or rotate A. Set NZ.
05:18  02:8A30 010A30  ST R3, A                 Copy without changing flags.
05:19  02:8A32 010A32  RDRAM RAM.1, [DPR+$09]   Read internal byte into latch.
05:1A  02:8A34 010A34  RDRAM RAM.2, [DPR+$0A]   Read internal byte into latch.
05:1B  02:8A36 010A36  LD A, RAM                Copy without changing flags.
05:1C  02:8A38 010A38  ASR A, #8                Shift or rotate A. Set NZ.
05:1D  02:8A3A 010A3A  SUB A, R3                Subtract right from left into A. Set NZCV.
05:1E  02:8A3C 010A3C  ST RAM, A                Copy without changing flags.
05:1F  02:8A3E 010A3E  WRRAM [DPR+$09], RAM.0   Write internal byte from latch.
05:20  02:8A40 010A40  WRRAM [DPR+$0A], RAM.1   Write internal byte from latch.
05:21  02:8A42 010A42  JSR $E7                  Save return and branch within page.
05:22  02:8A44 010A44  ST R11, A                Copy without changing flags.
05:23  02:8A46 010A46  JSR $F1                  Save return and branch within page.
05:24  02:8A48 010A48  ST R12, A                Copy without changing flags.
05:25  02:8A4A 010A4A  LD A, R11                Copy without changing flags.
05:26  02:8A4C 010A4C  MUL A, R6                Signed product into MULH:MULL.
05:27  02:8A4E 010A4E  NOP                      No register change.
05:28  02:8A50 010A50  LD A, MULL               Copy without changing flags.
05:29  02:8A52 010A52  SHR A, #16               Shift or rotate A. Set NZ.
05:2A  02:8A54 010A54  ST R13, A                Copy without changing flags.
05:2B  02:8A56 010A56  LD A, MULH               Copy without changing flags.
05:2C  02:8A58 010A58  ADD A<<8, R13            Add into A. Set NZCV.
05:2D  02:8A5A 010A5A  ST R13, A                Copy without changing flags.
05:2E  02:8A5C 010A5C  LD A, R12                Copy without changing flags.
05:2F  02:8A5E 010A5E  MUL A, R5                Signed product into MULH:MULL.
05:30  02:8A60 010A60  NOP                      No register change.
05:31  02:8A62 010A62  LD A, MULL               Copy without changing flags.
05:32  02:8A64 010A64  SHR A, #16               Shift or rotate A. Set NZ.
05:33  02:8A66 010A66  ST R14, A                Copy without changing flags.
05:34  02:8A68 010A68  LD A, MULH               Copy without changing flags.
05:35  02:8A6A 010A6A  ADD A<<8, R14            Add into A. Set NZCV.
05:36  02:8A6C 010A6C  ADD A, R13               Add into A. Set NZCV.
05:37  02:8A6E 010A6E  JSR $EC                  Save return and branch within page.
05:38  02:8A70 010A70  LD A, R11                Copy without changing flags.
05:39  02:8A72 010A72  MUL A, R5                Signed product into MULH:MULL.
05:3A  02:8A74 010A74  NOP                      No register change.
05:3B  02:8A76 010A76  LD A, MULL               Copy without changing flags.
05:3C  02:8A78 010A78  SHR A, #16               Shift or rotate A. Set NZ.
05:3D  02:8A7A 010A7A  ST R13, A                Copy without changing flags.
05:3E  02:8A7C 010A7C  LD A, MULH               Copy without changing flags.
05:3F  02:8A7E 010A7E  ADD A<<8, R13            Add into A. Set NZCV.
05:40  02:8A80 010A80  ST R13, A                Copy without changing flags.
05:41  02:8A82 010A82  LD A, R12                Copy without changing flags.
05:42  02:8A84 010A84  MUL A, R6                Signed product into MULH:MULL.
05:43  02:8A86 010A86  NOP                      No register change.
05:44  02:8A88 010A88  LD A, MULL               Copy without changing flags.
05:45  02:8A8A 010A8A  SHR A, #16               Shift or rotate A. Set NZ.
05:46  02:8A8C 010A8C  ST R14, A                Copy without changing flags.
05:47  02:8A8E 010A8E  LD A, MULH               Copy without changing flags.
05:48  02:8A90 010A90  ADD A<<8, R14            Add into A. Set NZCV.
05:49  02:8A92 010A92  SUB A, R13               Subtract right from left into A. Set NZCV.
05:4A  02:8A94 010A94  JSR $F6                  Save return and branch within page.
05:4B  02:8A96 010A96  JSR $DD                  Save return and branch within page.
05:4C  02:8A98 010A98  ST R11, A                Copy without changing flags.
05:4D  02:8A9A 010A9A  JSR $F1                  Save return and branch within page.
05:4E  02:8A9C 010A9C  ST R12, A                Copy without changing flags.
05:4F  02:8A9E 010A9E  LD A, R11                Copy without changing flags.
05:50  02:8AA0 010AA0  MUL A, R8                Signed product into MULH:MULL.
05:51  02:8AA2 010AA2  NOP                      No register change.
05:52  02:8AA4 010AA4  LD A, MULL               Copy without changing flags.
05:53  02:8AA6 010AA6  SHR A, #16               Shift or rotate A. Set NZ.
05:54  02:8AA8 010AA8  ST R13, A                Copy without changing flags.
05:55  02:8AAA 010AAA  LD A, MULH               Copy without changing flags.
05:56  02:8AAC 010AAC  ADD A<<8, R13            Add into A. Set NZCV.
05:57  02:8AAE 010AAE  ST R13, A                Copy without changing flags.
05:58  02:8AB0 010AB0  LD A, R12                Copy without changing flags.
05:59  02:8AB2 010AB2  MUL A, R7                Signed product into MULH:MULL.
05:5A  02:8AB4 010AB4  NOP                      No register change.
05:5B  02:8AB6 010AB6  LD A, MULL               Copy without changing flags.
05:5C  02:8AB8 010AB8  SHR A, #16               Shift or rotate A. Set NZ.
05:5D  02:8ABA 010ABA  ST R14, A                Copy without changing flags.
05:5E  02:8ABC 010ABC  LD A, MULH               Copy without changing flags.
05:5F  02:8ABE 010ABE  ADD A<<8, R14            Add into A. Set NZCV.
05:60  02:8AC0 010AC0  SUBR A, R13              Subtract left from right into A. Set NZCV.
05:61  02:8AC2 010AC2  JSR $E2                  Save return and branch within page.
05:62  02:8AC4 010AC4  LD A, R11                Copy without changing flags.
05:63  02:8AC6 010AC6  MUL A, R7                Signed product into MULH:MULL.
05:64  02:8AC8 010AC8  NOP                      No register change.
05:65  02:8ACA 010ACA  LD A, MULL               Copy without changing flags.
05:66  02:8ACC 010ACC  SHR A, #16               Shift or rotate A. Set NZ.
05:67  02:8ACE 010ACE  ST R13, A                Copy without changing flags.
05:68  02:8AD0 010AD0  LD A, MULH               Copy without changing flags.
05:69  02:8AD2 010AD2  ADD A<<8, R13            Add into A. Set NZCV.
05:6A  02:8AD4 010AD4  ST R13, A                Copy without changing flags.
05:6B  02:8AD6 010AD6  LD A, R12                Copy without changing flags.
05:6C  02:8AD8 010AD8  MUL A, R8                Signed product into MULH:MULL.
05:6D  02:8ADA 010ADA  NOP                      No register change.
05:6E  02:8ADC 010ADC  LD A, MULL               Copy without changing flags.
05:6F  02:8ADE 010ADE  SHR A, #16               Shift or rotate A. Set NZ.
05:70  02:8AE0 010AE0  ST R14, A                Copy without changing flags.
05:71  02:8AE2 010AE2  LD A, MULH               Copy without changing flags.
05:72  02:8AE4 010AE4  ADD A<<8, R14            Add into A. Set NZCV.
05:73  02:8AE6 010AE6  ADD A, R13               Add into A. Set NZCV.
05:74  02:8AE8 010AE8  JSR $F6                  Save return and branch within page.
05:75  02:8AEA 010AEA  JSR $DD                  Save return and branch within page.
05:76  02:8AEC 010AEC  ST R11, A                Copy without changing flags.
05:77  02:8AEE 010AEE  JSR $E7                  Save return and branch within page.
05:78  02:8AF0 010AF0  ST R12, A                Copy without changing flags.
05:79  02:8AF2 010AF2  LD A, R11                Copy without changing flags.
05:7A  02:8AF4 010AF4  MUL A, R10               Signed product into MULH:MULL.
05:7B  02:8AF6 010AF6  NOP                      No register change.
05:7C  02:8AF8 010AF8  LD A, MULL               Copy without changing flags.
05:7D  02:8AFA 010AFA  SHR A, #16               Shift or rotate A. Set NZ.
05:7E  02:8AFC 010AFC  ST R13, A                Copy without changing flags.
05:7F  02:8AFE 010AFE  LD A, MULH               Copy without changing flags.
05:80  02:8B00 010B00  ADD A<<8, R13            Add into A. Set NZCV.
05:81  02:8B02 010B02  ST R13, A                Copy without changing flags.
05:82  02:8B04 010B04  LD A, R12                Copy without changing flags.
05:83  02:8B06 010B06  MUL A, R9                Signed product into MULH:MULL.
05:84  02:8B08 010B08  NOP                      No register change.
05:85  02:8B0A 010B0A  LD A, MULL               Copy without changing flags.
05:86  02:8B0C 010B0C  SHR A, #16               Shift or rotate A. Set NZ.
05:87  02:8B0E 010B0E  ST R14, A                Copy without changing flags.
05:88  02:8B10 010B10  LD A, MULH               Copy without changing flags.
05:89  02:8B12 010B12  ADD A<<8, R14            Add into A. Set NZCV.
05:8A  02:8B14 010B14  ADD A, R13               Add into A. Set NZCV.
05:8B  02:8B16 010B16  JSR $E2                  Save return and branch within page.
05:8C  02:8B18 010B18  LD A, R11                Copy without changing flags.
05:8D  02:8B1A 010B1A  MUL A, R9                Signed product into MULH:MULL.
05:8E  02:8B1C 010B1C  NOP                      No register change.
05:8F  02:8B1E 010B1E  LD A, MULL               Copy without changing flags.
05:90  02:8B20 010B20  SHR A, #16               Shift or rotate A. Set NZ.
05:91  02:8B22 010B22  ST R13, A                Copy without changing flags.
05:92  02:8B24 010B24  LD A, MULH               Copy without changing flags.
05:93  02:8B26 010B26  ADD A<<8, R13            Add into A. Set NZCV.
05:94  02:8B28 010B28  ST R13, A                Copy without changing flags.
05:95  02:8B2A 010B2A  LD A, R12                Copy without changing flags.
05:96  02:8B2C 010B2C  MUL A, R10               Signed product into MULH:MULL.
05:97  02:8B2E 010B2E  NOP                      No register change.
05:98  02:8B30 010B30  LD A, MULL               Copy without changing flags.
05:99  02:8B32 010B32  SHR A, #16               Shift or rotate A. Set NZ.
05:9A  02:8B34 010B34  ST R14, A                Copy without changing flags.
05:9B  02:8B36 010B36  LD A, MULH               Copy without changing flags.
05:9C  02:8B38 010B38  ADD A<<8, R14            Add into A. Set NZCV.
05:9D  02:8B3A 010B3A  SUB A, R13               Subtract right from left into A. Set NZCV.
05:9E  02:8B3C 010B3C  JSR $EC                  Save return and branch within page.
05:9F  02:8B3E 010B3E  RDRAM RAM.1, [DPR+$09]   Read internal byte into latch.
05:A0  02:8B40 010B40  RDRAM RAM.2, [DPR+$0A]   Read internal byte into latch.
05:A1  02:8B42 010B42  LD A, RAM                Copy without changing flags.
05:A2  02:8B44 010B44  ASR A, #8                Shift or rotate A. Set NZ.
05:A3  02:8B46 010B46  ADD A, R3                Add into A. Set NZCV.
05:A4  02:8B48 010B48  ST RAM, A                Copy without changing flags.
05:A5  02:8B4A 010B4A  WRRAM [DPR+$09], RAM.0   Write internal byte from latch.
05:A6  02:8B4C 010B4C  WRRAM [DPR+$0A], RAM.1   Write internal byte from latch.
05:A7  02:8B4E 010B4E  JSR $F1                  Save return and branch within page.
05:A8  02:8B50 010B50  ST R15, A                Copy without changing flags.
05:A9  02:8B52 010B52  ASR A, #8                Shift or rotate A. Set NZ.
05:AA  02:8B54 010B54  SKIP N=1                 Skip one word on equality.
05:AB  02:8B56 010B56  JMP $AE                  Branch within page.
05:AC  02:8B58 010B58  XOR A, K$FFFFFF          Logical result in A. Set NZ.
05:AD  02:8B5A 010B5A  ADD A, #$01              Add into A. Set NZCV.
05:AE  02:8B5C 010B5C  LD PH, #$00              Replace only the indicated bits of P.
05:AF  02:8B5E 010B5E  LD PL, #$06              Replace only the indicated bits of P.
05:B0  02:8B60 010B60  JSR P:$00                Save return and branch via P.
05:B1  02:8B62 010B62  SHR A, #7                Shift or rotate A. Set NZ.
05:B2  02:8B64 010B64  MUL A, R4                Signed product into MULH:MULL.
05:B3  02:8B66 010B66  JSR $DD                  Save return and branch within page.
05:B4  02:8B68 010B68  LD A, R15                Copy without changing flags.
05:B5  02:8B6A 010B6A  ADD A, #$00              Add into A. Set NZCV.
05:B6  02:8B6C 010B6C  LD A, MULL               Copy without changing flags.
05:B7  02:8B6E 010B6E  SKIP N=1                 Skip one word on equality.
05:B8  02:8B70 010B70  JMP $BB                  Branch within page.
05:B9  02:8B72 010B72  XOR A, K$FFFFFF          Logical result in A. Set NZ.
05:BA  02:8B74 010B74  ADD A, #$01              Add into A. Set NZCV.
05:BB  02:8B76 010B76  ST R11, A                Copy without changing flags.
05:BC  02:8B78 010B78  MUL A, RAM               Signed product into MULH:MULL.
05:BD  02:8B7A 010B7A  NOP                      No register change.
05:BE  02:8B7C 010B7C  LD A, MULH               Copy without changing flags.
05:BF  02:8B7E 010B7E  ADD A, #$80              Add into A. Set NZCV.
05:C0  02:8B80 010B80  ST RAM, A                Copy without changing flags.
05:C1  02:8B82 010B82  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
05:C2  02:8B84 010B84  WRRAM [DPR+$02], RAM.1   Write internal byte from latch.
05:C3  02:8B86 010B86  JSR $E7                  Save return and branch within page.
05:C4  02:8B88 010B88  MUL A, R11               Signed product into MULH:MULL.
05:C5  02:8B8A 010B8A  NOP                      No register change.
05:C6  02:8B8C 010B8C  LD A, MULH               Copy without changing flags.
05:C7  02:8B8E 010B8E  ADD A, #$50              Add into A. Set NZCV.
05:C8  02:8B90 010B90  ST RAM, A                Copy without changing flags.
05:C9  02:8B92 010B92  WRRAM [DPR+$05], RAM.0   Write internal byte from latch.
05:CA  02:8B94 010B94  WRRAM [DPR+$06], RAM.1   Write internal byte from latch.
05:CB  02:8B96 010B96  JSR $F1                  Save return and branch within page.
05:CC  02:8B98 010B98  ASR A, #8                Shift or rotate A. Set NZ.
05:CD  02:8B9A 010B9A  SUB A, R4                Subtract right from left into A. Set NZCV.
05:CE  02:8B9C 010B9C  ST RAM, A                Copy without changing flags.
05:CF  02:8B9E 010B9E  WRRAM [DPR+$09], RAM.0   Write internal byte from latch.
05:D0  02:8BA0 010BA0  WRRAM [DPR+$0A], RAM.1   Write internal byte from latch.
05:D1  02:8BA2 010BA2  LD A, DPR                Copy without changing flags.
05:D2  02:8BA4 010BA4  ADD A, #$10              Add into A. Set NZCV.
05:D3  02:8BA6 010BA6  ST DPR, A                Copy without changing flags.
05:D4  02:8BA8 010BA8  LD A, R0                 Copy without changing flags.
05:D5  02:8BAA 010BAA  SUB A, #$01              Subtract right from left into A. Set NZCV.
05:D6  02:8BAC 010BAC  ST R0, A                 Copy without changing flags.
05:D7  02:8BAE 010BAE  SKIP Z=1                 Skip one word on equality.
05:D8  02:8BB0 010BB0  JMP $19                  Branch within page.
05:D9  02:8BB2 010BB2  LD PH, #$00              Replace only the indicated bits of P.
05:DA  02:8BB4 010BB4  LD PL, #$06              Replace only the indicated bits of P.
05:DB  02:8BB6 010BB6  JSR P:$67                Save return and branch via P.
05:DC  02:8BB8 010BB8  HALT                     Halt until next request.
05:DD  02:8BBA 010BBA  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
05:DE  02:8BBC 010BBC  RDRAM RAM.1, [DPR+$01]   Read internal byte into latch.
05:DF  02:8BBE 010BBE  RDRAM RAM.2, [DPR+$02]   Read internal byte into latch.
05:E0  02:8BC0 010BC0  LD A, RAM                Copy without changing flags.
05:E1  02:8BC2 010BC2  RTS                      Restore page and PC from stack.
05:E2  02:8BC4 010BC4  ST RAM, A                Copy without changing flags.
05:E3  02:8BC6 010BC6  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
05:E4  02:8BC8 010BC8  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
05:E5  02:8BCA 010BCA  WRRAM [DPR+$02], RAM.2   Write internal byte from latch.
05:E6  02:8BCC 010BCC  RTS                      Restore page and PC from stack.
05:E7  02:8BCE 010BCE  RDRAM RAM.0, [DPR+$04]   Read internal byte into latch.
05:E8  02:8BD0 010BD0  RDRAM RAM.1, [DPR+$05]   Read internal byte into latch.
05:E9  02:8BD2 010BD2  RDRAM RAM.2, [DPR+$06]   Read internal byte into latch.
05:EA  02:8BD4 010BD4  LD A, RAM                Copy without changing flags.
05:EB  02:8BD6 010BD6  RTS                      Restore page and PC from stack.
05:EC  02:8BD8 010BD8  ST RAM, A                Copy without changing flags.
05:ED  02:8BDA 010BDA  WRRAM [DPR+$04], RAM.0   Write internal byte from latch.
05:EE  02:8BDC 010BDC  WRRAM [DPR+$05], RAM.1   Write internal byte from latch.
05:EF  02:8BDE 010BDE  WRRAM [DPR+$06], RAM.2   Write internal byte from latch.
05:F0  02:8BE0 010BE0  RTS                      Restore page and PC from stack.
05:F1  02:8BE2 010BE2  RDRAM RAM.0, [DPR+$08]   Read internal byte into latch.
05:F2  02:8BE4 010BE4  RDRAM RAM.1, [DPR+$09]   Read internal byte into latch.
05:F3  02:8BE6 010BE6  RDRAM RAM.2, [DPR+$0A]   Read internal byte into latch.
05:F4  02:8BE8 010BE8  LD A, RAM                Copy without changing flags.
05:F5  02:8BEA 010BEA  RTS                      Restore page and PC from stack.
05:F6  02:8BEC 010BEC  ST RAM, A                Copy without changing flags.
05:F7  02:8BEE 010BEE  WRRAM [DPR+$08], RAM.0   Write internal byte from latch.
05:F8  02:8BF0 010BF0  WRRAM [DPR+$09], RAM.1   Write internal byte from latch.
05:F9  02:8BF2 010BF2  WRRAM [DPR+$0A], RAM.2   Write internal byte from latch.
05:FA  02:8BF4 010BF4  RTS                      Restore page and PC from stack.
```

## Page 06

```asm
CX4    SNES    File    Instruction              Effect
06:00  02:8C00 010C00  ST R11, A                Copy without changing flags.
06:01  02:8C02 010C02  SHR A, #8                Shift or rotate A. Set NZ.
06:02  02:8C04 010C04  SKIP Z=1                 Skip one word on equality.
06:03  02:8C06 010C06  JMP $09                  Branch within page.
06:04  02:8C08 010C08  LD A, R11                Copy without changing flags.
06:05  02:8C0A 010C0A  RDROM A                  Select a 24-bit data ROM word.
06:06  02:8C0C 010C0C  LD A, ROM                Copy without changing flags.
06:07  02:8C0E 010C0E  ST R12, A                Copy without changing flags.
06:08  02:8C10 010C10  RTS                      Restore page and PC from stack.
06:09  02:8C12 010C12  CMP A, K$000100          Test left minus right. Set NZCV.
06:0A  02:8C14 010C14  SKIP C=1                 Skip one word on equality.
06:0B  02:8C16 010C16  JMP $11                  Branch within page.
06:0C  02:8C18 010C18  SHR A, #8                Shift or rotate A. Set NZ.
06:0D  02:8C1A 010C1A  RDROM A                  Select a 24-bit data ROM word.
06:0E  02:8C1C 010C1C  LD A, ROM                Copy without changing flags.
06:0F  02:8C1E 010C1E  SHR A, #16               Shift or rotate A. Set NZ.
06:10  02:8C20 010C20  JMP $14                  Branch within page.
06:11  02:8C22 010C22  RDROM A                  Select a 24-bit data ROM word.
06:12  02:8C24 010C24  LD A, ROM                Copy without changing flags.
06:13  02:8C26 010C26  SHR A, #8                Shift or rotate A. Set NZ.
06:14  02:8C28 010C28  ST R12, A                Copy without changing flags.
06:15  02:8C2A 010C2A  LD A, #$02               Copy without changing flags.
06:16  02:8C2C 010C2C  ST R13, A                Copy without changing flags.
06:17  02:8C2E 010C2E  LD A, R12                Copy without changing flags.
06:18  02:8C30 010C30  SHL A, #1                Shift or rotate A. Set NZ.
06:19  02:8C32 010C32  ST R15, A                Copy without changing flags.
06:1A  02:8C34 010C34  LD A, R12                Copy without changing flags.
06:1B  02:8C36 010C36  MUL A, R11               Signed product into MULH:MULL.
06:1C  02:8C38 010C38  NOP                      No register change.
06:1D  02:8C3A 010C3A  LD A, MULL               Copy without changing flags.
06:1E  02:8C3C 010C3C  SHR A, #1                Shift or rotate A. Set NZ.
06:1F  02:8C3E 010C3E  MUL A, R12               Signed product into MULH:MULL.
06:20  02:8C40 010C40  NOP                      No register change.
06:21  02:8C42 010C42  LD A, MULL               Copy without changing flags.
06:22  02:8C44 010C44  ROR A, #22               Shift or rotate A. Set NZ.
06:23  02:8C46 010C46  AND A, #$03              Logical result in A. Set NZ.
06:24  02:8C48 010C48  ST R14, A                Copy without changing flags.
06:25  02:8C4A 010C4A  LD A, MULH               Copy without changing flags.
06:26  02:8C4C 010C4C  SHL A, #2                Shift or rotate A. Set NZ.
06:27  02:8C4E 010C4E  OR A, R14                Logical result in A. Set NZ.
06:28  02:8C50 010C50  SUBR A, R15              Subtract left from right into A. Set NZCV.
06:29  02:8C52 010C52  ST R12, A                Copy without changing flags.
06:2A  02:8C54 010C54  LD A, R13                Copy without changing flags.
06:2B  02:8C56 010C56  SUB A, #$01              Subtract right from left into A. Set NZCV.
06:2C  02:8C58 010C58  ST R13, A                Copy without changing flags.
06:2D  02:8C5A 010C5A  JMP.C $18                Branch if C is set within page.
06:2E  02:8C5C 010C5C  LD A, R12                Copy without changing flags.
06:2F  02:8C5E 010C5E  RTS                      Restore page and PC from stack.
06:30  02:8C60 010C60  AND A, #$FF              Logical result in A. Set NZ.
06:31  02:8C62 010C62  SHL A, #2                Shift or rotate A. Set NZ.
06:32  02:8C64 010C64  ST R15, A                Copy without changing flags.
06:33  02:8C66 010C66  AND A, #$7F              Logical result in A. Set NZ.
06:34  02:8C68 010C68  ST RAM, A                Copy without changing flags.
06:35  02:8C6A 010C6A  LD A, R15                Copy without changing flags.
06:36  02:8C6C 010C6C  AND A, #$80              Logical result in A. Set NZ.
06:37  02:8C6E 010C6E  JMP.Z $3C                Branch if Z is set within page.
06:38  02:8C70 010C70  LD A, RAM                Copy without changing flags.
06:39  02:8C72 010C72  SUBR A, #$80             Subtract left from right into A. Set NZCV.
06:3A  02:8C74 010C74  ST RAM, A                Copy without changing flags.
06:3B  02:8C76 010C76  JMP $3D                  Branch within page.
06:3C  02:8C78 010C78  LD A, RAM                Copy without changing flags.
06:3D  02:8C7A 010C7A  CMP A, #$80              Test left minus right. Set NZCV.
06:3E  02:8C7C 010C7C  JMP.Z $4E                Branch if Z is set within page.
06:3F  02:8C7E 010C7E  LD A, #$02               Copy without changing flags.
06:40  02:8C80 010C80  ADD A<<8, #$00           Add into A. Set NZCV.
06:41  02:8C82 010C82  OR A, RAM                Logical result in A. Set NZ.
06:42  02:8C84 010C84  RDROM A                  Select a 24-bit data ROM word.
06:43  02:8C86 010C86  LD A, ROM                Copy without changing flags.
06:44  02:8C88 010C88  SHR A, #8                Shift or rotate A. Set NZ.
06:45  02:8C8A 010C8A  ST R9, A                 Copy without changing flags.
06:46  02:8C8C 010C8C  LD A, #$03               Copy without changing flags.
06:47  02:8C8E 010C8E  ADD A<<8, #$80           Add into A. Set NZCV.
06:48  02:8C90 010C90  OR A, RAM                Logical result in A. Set NZ.
06:49  02:8C92 010C92  RDROM A                  Select a 24-bit data ROM word.
06:4A  02:8C94 010C94  LD A, ROM                Copy without changing flags.
06:4B  02:8C96 010C96  SHR A, #8                Shift or rotate A. Set NZ.
06:4C  02:8C98 010C98  ST R10, A                Copy without changing flags.
06:4D  02:8C9A 010C9A  JMP $53                  Branch within page.
06:4E  02:8C9C 010C9C  LD A, K$FFFFFF           Copy without changing flags.
06:4F  02:8C9E 010C9E  SHR A, #8                Shift or rotate A. Set NZ.
06:50  02:8CA0 010CA0  ST R9, A                 Copy without changing flags.
06:51  02:8CA2 010CA2  LD A, #$00               Copy without changing flags.
06:52  02:8CA4 010CA4  ST R10, A                Copy without changing flags.
06:53  02:8CA6 010CA6  LD A, R15                Copy without changing flags.
06:54  02:8CA8 010CA8  SHL A, #15               Shift or rotate A. Set NZ.
06:55  02:8CAA 010CAA  SKIP N=1                 Skip one word on equality.
06:56  02:8CAC 010CAC  JMP $5B                  Branch within page.
06:57  02:8CAE 010CAE  LD A, R9                 Copy without changing flags.
06:58  02:8CB0 010CB0  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:59  02:8CB2 010CB2  ADD A, #$01              Add into A. Set NZCV.
06:5A  02:8CB4 010CB4  ST R9, A                 Copy without changing flags.
06:5B  02:8CB6 010CB6  LD A, R15                Copy without changing flags.
06:5C  02:8CB8 010CB8  SHR A, #7                Shift or rotate A. Set NZ.
06:5D  02:8CBA 010CBA  ADD A, #$01              Add into A. Set NZCV.
06:5E  02:8CBC 010CBC  AND A, #$03              Logical result in A. Set NZ.
06:5F  02:8CBE 010CBE  CMP A, #$02              Test left minus right. Set NZCV.
06:60  02:8CC0 010CC0  SKIP C=1                 Skip one word on equality.
06:61  02:8CC2 010CC2  JMP $66                  Branch within page.
06:62  02:8CC4 010CC4  LD A, R10                Copy without changing flags.
06:63  02:8CC6 010CC6  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:64  02:8CC8 010CC8  ADD A, #$01              Add into A. Set NZCV.
06:65  02:8CCA 010CCA  ST R10, A                Copy without changing flags.
06:66  02:8CCC 010CCC  RTS                      Restore page and PC from stack.
06:67  02:8CCE 010CCE  LD A, #$06               Copy without changing flags.
06:68  02:8CD0 010CD0  ADD A<<8, #$00           Add into A. Set NZCV.
06:69  02:8CD2 010CD2  ST R1, A                 Copy without changing flags.
06:6A  02:8CD4 010CD4  LD A, #$0B               Copy without changing flags.
06:6B  02:8CD6 010CD6  ADD A<<8, #$00           Add into A. Set NZCV.
06:6C  02:8CD8 010CD8  ST DPR, A                Copy without changing flags.
06:6D  02:8CDA 010CDA  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
06:6E  02:8CDC 010CDC  LD A, RAM                Copy without changing flags.
06:6F  02:8CDE 010CDE  AND A, #$FF              Logical result in A. Set NZ.
06:70  02:8CE0 010CE0  ST R0, A                 Copy without changing flags.
06:71  02:8CE2 010CE2  LD A, DPR                Copy without changing flags.
06:72  02:8CE4 010CE4  ADD A, #$02              Add into A. Set NZCV.
06:73  02:8CE6 010CE6  ST DPR, A                Copy without changing flags.
06:74  02:8CE8 010CE8  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
06:75  02:8CEA 010CEA  LD A, RAM                Copy without changing flags.
06:76  02:8CEC 010CEC  AND A, #$FF              Logical result in A. Set NZ.
06:77  02:8CEE 010CEE  SHL A, #4                Shift or rotate A. Set NZ.
06:78  02:8CF0 010CF0  ADD A, #$01              Add into A. Set NZCV.
06:79  02:8CF2 010CF2  RDRAM RAM.0, [A]         Read internal byte into latch.
06:7A  02:8CF4 010CF4  ADD A, #$04              Add into A. Set NZCV.
06:7B  02:8CF6 010CF6  RDRAM RAM.1, [A]         Read internal byte into latch.
06:7C  02:8CF8 010CF8  LD A, RAM                Copy without changing flags.
06:7D  02:8CFA 010CFA  AND A, #$FF              Logical result in A. Set NZ.
06:7E  02:8CFC 010CFC  ST R2, A                 Copy without changing flags.
06:7F  02:8CFE 010CFE  LD A, RAM                Copy without changing flags.
06:80  02:8D00 010D00  SHR A, #8                Shift or rotate A. Set NZ.
06:81  02:8D02 010D02  AND A, #$FF              Logical result in A. Set NZ.
06:82  02:8D04 010D04  ST R3, A                 Copy without changing flags.
06:83  02:8D06 010D06  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
06:84  02:8D08 010D08  LD A, RAM                Copy without changing flags.
06:85  02:8D0A 010D0A  AND A, #$FF              Logical result in A. Set NZ.
06:86  02:8D0C 010D0C  SHL A, #4                Shift or rotate A. Set NZ.
06:87  02:8D0E 010D0E  ADD A, #$01              Add into A. Set NZCV.
06:88  02:8D10 010D10  RDRAM RAM.0, [A]         Read internal byte into latch.
06:89  02:8D12 010D12  ADD A, #$04              Add into A. Set NZCV.
06:8A  02:8D14 010D14  RDRAM RAM.1, [A]         Read internal byte into latch.
06:8B  02:8D16 010D16  LD A, RAM                Copy without changing flags.
06:8C  02:8D18 010D18  AND A, #$FF              Logical result in A. Set NZ.
06:8D  02:8D1A 010D1A  ST R4, A                 Copy without changing flags.
06:8E  02:8D1C 010D1C  LD A, RAM                Copy without changing flags.
06:8F  02:8D1E 010D1E  SHR A, #8                Shift or rotate A. Set NZ.
06:90  02:8D20 010D20  AND A, #$FF              Logical result in A. Set NZ.
06:91  02:8D22 010D22  ST R5, A                 Copy without changing flags.
06:92  02:8D24 010D24  LD A, #$00               Copy without changing flags.
06:93  02:8D26 010D26  ST MAR, A                Copy without changing flags.
06:94  02:8D28 010D28  LD A, R2                 Copy without changing flags.
06:95  02:8D2A 010D2A  SUB A, R4                Subtract right from left into A. Set NZCV.
06:96  02:8D2C 010D2C  JMP.C $9A                Branch if C is set within page.
06:97  02:8D2E 010D2E  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:98  02:8D30 010D30  ADD A, #$01              Add into A. Set NZCV.
06:99  02:8D32 010D32  INC MAR                  Advance external address by one byte.
06:9A  02:8D34 010D34  ST R6, A                 Copy without changing flags.
06:9B  02:8D36 010D36  LD A, R3                 Copy without changing flags.
06:9C  02:8D38 010D38  SUB A, R5                Subtract right from left into A. Set NZCV.
06:9D  02:8D3A 010D3A  JMP.C $A2                Branch if C is set within page.
06:9E  02:8D3C 010D3C  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:9F  02:8D3E 010D3E  ADD A, #$01              Add into A. Set NZCV.
06:A0  02:8D40 010D40  INC MAR                  Advance external address by one byte.
06:A1  02:8D42 010D42  INC MAR                  Advance external address by one byte.
06:A2  02:8D44 010D44  ST R7, A                 Copy without changing flags.
06:A3  02:8D46 010D46  CMP A, R6                Test left minus right. Set NZCV.
06:A4  02:8D48 010D48  JMP.C $AC                Branch if C is set within page.
06:A5  02:8D4A 010D4A  SWAP A, R6               Exchange A with a general register.
06:A6  02:8D4C 010D4C  ST R7, A                 Copy without changing flags.
06:A7  02:8D4E 010D4E  JSR $DA                  Save return and branch within page.
06:A8  02:8D50 010D50  ST R9, A                 Copy without changing flags.
06:A9  02:8D52 010D52  LD A, K$010000           Copy without changing flags.
06:AA  02:8D54 010D54  ST R8, A                 Copy without changing flags.
06:AB  02:8D56 010D56  JMP $B0                  Branch within page.
06:AC  02:8D58 010D58  JSR $DA                  Save return and branch within page.
06:AD  02:8D5A 010D5A  ST R8, A                 Copy without changing flags.
06:AE  02:8D5C 010D5C  LD A, K$010000           Copy without changing flags.
06:AF  02:8D5E 010D5E  ST R9, A                 Copy without changing flags.
06:B0  02:8D60 010D60  LD A, MAR                Copy without changing flags.
06:B1  02:8D62 010D62  SHL A, #23               Shift or rotate A. Set NZ.
06:B2  02:8D64 010D64  JMP.N $B7                Branch if N is set within page.
06:B3  02:8D66 010D66  LD A, R8                 Copy without changing flags.
06:B4  02:8D68 010D68  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:B5  02:8D6A 010D6A  ADD A, #$01              Add into A. Set NZCV.
06:B6  02:8D6C 010D6C  ST R8, A                 Copy without changing flags.
06:B7  02:8D6E 010D6E  LD A, MAR                Copy without changing flags.
06:B8  02:8D70 010D70  SHL A, #22               Shift or rotate A. Set NZ.
06:B9  02:8D72 010D72  JMP.N $BE                Branch if N is set within page.
06:BA  02:8D74 010D74  LD A, R9                 Copy without changing flags.
06:BB  02:8D76 010D76  XOR A, K$FFFFFF          Logical result in A. Set NZ.
06:BC  02:8D78 010D78  ADD A, #$01              Add into A. Set NZCV.
06:BD  02:8D7A 010D7A  ST R9, A                 Copy without changing flags.
06:BE  02:8D7C 010D7C  LD A, DPR                Copy without changing flags.
06:BF  02:8D7E 010D7E  SWAP A, R1               Exchange A with a general register.
06:C0  02:8D80 010D80  ST DPR, A                Copy without changing flags.
06:C1  02:8D82 010D82  LD A, R7                 Copy without changing flags.
06:C2  02:8D84 010D84  ADD A, #$01              Add into A. Set NZCV.
06:C3  02:8D86 010D86  ST RAM, A                Copy without changing flags.
06:C4  02:8D88 010D88  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
06:C5  02:8D8A 010D8A  LD A, R8                 Copy without changing flags.
06:C6  02:8D8C 010D8C  ST RAM, A                Copy without changing flags.
06:C7  02:8D8E 010D8E  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
06:C8  02:8D90 010D90  WRRAM [DPR+$02], RAM.1   Write internal byte from latch.
06:C9  02:8D92 010D92  WRRAM [DPR+$03], RAM.2   Write internal byte from latch.
06:CA  02:8D94 010D94  LD A, R9                 Copy without changing flags.
06:CB  02:8D96 010D96  ST RAM, A                Copy without changing flags.
06:CC  02:8D98 010D98  WRRAM [DPR+$04], RAM.0   Write internal byte from latch.
06:CD  02:8D9A 010D9A  WRRAM [DPR+$05], RAM.1   Write internal byte from latch.
06:CE  02:8D9C 010D9C  WRRAM [DPR+$06], RAM.2   Write internal byte from latch.
06:CF  02:8D9E 010D9E  LD A, DPR                Copy without changing flags.
06:D0  02:8DA0 010DA0  ADD A, #$08              Add into A. Set NZCV.
06:D1  02:8DA2 010DA2  SWAP A, R1               Exchange A with a general register.
06:D2  02:8DA4 010DA4  ADD A, #$02              Add into A. Set NZCV.
06:D3  02:8DA6 010DA6  ST DPR, A                Copy without changing flags.
06:D4  02:8DA8 010DA8  LD A, R0                 Copy without changing flags.
06:D5  02:8DAA 010DAA  SUB A, #$01              Subtract right from left into A. Set NZCV.
06:D6  02:8DAC 010DAC  ST R0, A                 Copy without changing flags.
06:D7  02:8DAE 010DAE  SKIP Z=1                 Skip one word on equality.
06:D8  02:8DB0 010DB0  JMP $74                  Branch within page.
06:D9  02:8DB2 010DB2  RTS                      Restore page and PC from stack.
06:DA  02:8DB4 010DB4  LD A, R6                 Copy without changing flags.
06:DB  02:8DB6 010DB6  CMP A, #$00              Test left minus right. Set NZCV.
06:DC  02:8DB8 010DB8  JMP.Z $E5                Branch if Z is set within page.
06:DD  02:8DBA 010DBA  LD A, #$00               Copy without changing flags.
06:DE  02:8DBC 010DBC  ADD A, R7                Add into A. Set NZCV.
06:DF  02:8DBE 010DBE  RDROM A                  Select a 24-bit data ROM word.
06:E0  02:8DC0 010DC0  LD A, ROM                Copy without changing flags.
06:E1  02:8DC2 010DC2  SHR A, #7                Shift or rotate A. Set NZ.
06:E2  02:8DC4 010DC4  MUL A, R6                Signed product into MULH:MULL.
06:E3  02:8DC6 010DC6  NOP                      No register change.
06:E4  02:8DC8 010DC8  LD A, MULL               Copy without changing flags.
06:E5  02:8DCA 010DCA  RTS                      Restore page and PC from stack.
```

## Page 07

```asm
CX4    SNES    File    Instruction              Effect
07:00  02:8E00 010E00  LD A, #$00               Copy without changing flags.
07:01  02:8E02 010E02  ST R8, A                 Copy without changing flags.
07:02  02:8E04 010E04  LD A, R7                 Copy without changing flags.
07:03  02:8E06 010E06  SHR A, #8                Shift or rotate A. Set NZ.
07:04  02:8E08 010E08  XOR A, K$FFFFFF          Logical result in A. Set NZ.
07:05  02:8E0A 010E0A  ADD A, #$01              Add into A. Set NZCV.
07:06  02:8E0C 010E0C  ST MAR, A                Copy without changing flags.
07:07  02:8E0E 010E0E  LD A, R7                 Copy without changing flags.
07:08  02:8E10 010E10  AND A, #$FF              Logical result in A. Set NZ.
07:09  02:8E12 010E12  ST R7, A                 Copy without changing flags.
07:0A  02:8E14 010E14  AND A, #$F8              Logical result in A. Set NZ.
07:0B  02:8E16 010E16  SHL A, #5                Shift or rotate A. Set NZ.
07:0C  02:8E18 010E18  ST DPR, A                Copy without changing flags.
07:0D  02:8E1A 010E1A  LD A, R0                 Copy without changing flags.
07:0E  02:8E1C 010E1C  ST R12, A                Copy without changing flags.
07:0F  02:8E1E 010E1E  AND A, #$7F              Logical result in A. Set NZ.
07:10  02:8E20 010E20  ST RAM, A                Copy without changing flags.
07:11  02:8E22 010E22  LD A, R12                Copy without changing flags.
07:12  02:8E24 010E24  AND A, #$80              Logical result in A. Set NZ.
07:13  02:8E26 010E26  JMP.Z $18                Branch if Z is set within page.
07:14  02:8E28 010E28  LD A, RAM                Copy without changing flags.
07:15  02:8E2A 010E2A  SUBR A, #$80             Subtract left from right into A. Set NZCV.
07:16  02:8E2C 010E2C  ST RAM, A                Copy without changing flags.
07:17  02:8E2E 010E2E  JMP $19                  Branch within page.
07:18  02:8E30 010E30  LD A, RAM                Copy without changing flags.
07:19  02:8E32 010E32  CMP A, #$80              Test left minus right. Set NZCV.
07:1A  02:8E34 010E34  JMP.Z $2A                Branch if Z is set within page.
07:1B  02:8E36 010E36  LD A, #$02               Copy without changing flags.
07:1C  02:8E38 010E38  ADD A<<8, #$00           Add into A. Set NZCV.
07:1D  02:8E3A 010E3A  OR A, RAM                Logical result in A. Set NZ.
07:1E  02:8E3C 010E3C  RDROM A                  Select a 24-bit data ROM word.
07:1F  02:8E3E 010E3E  LD A, ROM                Copy without changing flags.
07:20  02:8E40 010E40  SHR A, #12               Shift or rotate A. Set NZ.
07:21  02:8E42 010E42  ST R9, A                 Copy without changing flags.
07:22  02:8E44 010E44  LD A, #$03               Copy without changing flags.
07:23  02:8E46 010E46  ADD A<<8, #$80           Add into A. Set NZCV.
07:24  02:8E48 010E48  OR A, RAM                Logical result in A. Set NZ.
07:25  02:8E4A 010E4A  RDROM A                  Select a 24-bit data ROM word.
07:26  02:8E4C 010E4C  LD A, ROM                Copy without changing flags.
07:27  02:8E4E 010E4E  SHR A, #12               Shift or rotate A. Set NZ.
07:28  02:8E50 010E50  ST R10, A                Copy without changing flags.
07:29  02:8E52 010E52  JMP $2F                  Branch within page.
07:2A  02:8E54 010E54  LD A, K$FFFFFF           Copy without changing flags.
07:2B  02:8E56 010E56  SHR A, #12               Shift or rotate A. Set NZ.
07:2C  02:8E58 010E58  ST R9, A                 Copy without changing flags.
07:2D  02:8E5A 010E5A  LD A, #$00               Copy without changing flags.
07:2E  02:8E5C 010E5C  ST R10, A                Copy without changing flags.
07:2F  02:8E5E 010E5E  LD A, R12                Copy without changing flags.
07:30  02:8E60 010E60  SHL A, #15               Shift or rotate A. Set NZ.
07:31  02:8E62 010E62  SKIP N=1                 Skip one word on equality.
07:32  02:8E64 010E64  JMP $37                  Branch within page.
07:33  02:8E66 010E66  LD A, R9                 Copy without changing flags.
07:34  02:8E68 010E68  XOR A, K$FFFFFF          Logical result in A. Set NZ.
07:35  02:8E6A 010E6A  ADD A, #$01              Add into A. Set NZCV.
07:36  02:8E6C 010E6C  ST R9, A                 Copy without changing flags.
07:37  02:8E6E 010E6E  LD A, R12                Copy without changing flags.
07:38  02:8E70 010E70  SHR A, #7                Shift or rotate A. Set NZ.
07:39  02:8E72 010E72  ADD A, #$01              Add into A. Set NZCV.
07:3A  02:8E74 010E74  AND A, #$03              Logical result in A. Set NZ.
07:3B  02:8E76 010E76  CMP A, #$02              Test left minus right. Set NZCV.
07:3C  02:8E78 010E78  SKIP C=1                 Skip one word on equality.
07:3D  02:8E7A 010E7A  JMP $42                  Branch within page.
07:3E  02:8E7C 010E7C  LD A, R10                Copy without changing flags.
07:3F  02:8E7E 010E7E  XOR A, K$FFFFFF          Logical result in A. Set NZ.
07:40  02:8E80 010E80  ADD A, #$01              Add into A. Set NZCV.
07:41  02:8E82 010E82  ST R10, A                Copy without changing flags.
07:42  02:8E84 010E84  LD A, R7                 Copy without changing flags.
07:43  02:8E86 010E86  SUB A, R2                Subtract right from left into A. Set NZCV.
07:44  02:8E88 010E88  ST R12, A                Copy without changing flags.
07:45  02:8E8A 010E8A  LD A, R8                 Copy without changing flags.
07:46  02:8E8C 010E8C  SUB A, R1                Subtract right from left into A. Set NZCV.
07:47  02:8E8E 010E8E  ST R11, A                Copy without changing flags.
07:48  02:8E90 010E90  MUL A, R10               Signed product into MULH:MULL.
07:49  02:8E92 010E92  NOP                      No register change.
07:4A  02:8E94 010E94  LD A, MULL               Copy without changing flags.
07:4B  02:8E96 010E96  ST R13, A                Copy without changing flags.
07:4C  02:8E98 010E98  LD A, R12                Copy without changing flags.
07:4D  02:8E9A 010E9A  MUL A, R9                Signed product into MULH:MULL.
07:4E  02:8E9C 010E9C  LD A, R13                Copy without changing flags.
07:4F  02:8E9E 010E9E  SUB A, MULL              Subtract right from left into A. Set NZCV.
07:50  02:8EA0 010EA0  ASR A, #12               Shift or rotate A. Set NZ.
07:51  02:8EA2 010EA2  ADD A, R1                Add into A. Set NZCV.
07:52  02:8EA4 010EA4  ST R13, A                Copy without changing flags.
07:53  02:8EA6 010EA6  LD A, R11                Copy without changing flags.
07:54  02:8EA8 010EA8  MUL A, R9                Signed product into MULH:MULL.
07:55  02:8EAA 010EAA  NOP                      No register change.
07:56  02:8EAC 010EAC  LD A, MULL               Copy without changing flags.
07:57  02:8EAE 010EAE  ST R14, A                Copy without changing flags.
07:58  02:8EB0 010EB0  LD A, R12                Copy without changing flags.
07:59  02:8EB2 010EB2  MUL A, R10               Signed product into MULH:MULL.
07:5A  02:8EB4 010EB4  NOP                      No register change.
07:5B  02:8EB6 010EB6  LD A, MULL               Copy without changing flags.
07:5C  02:8EB8 010EB8  ADD A, R14               Add into A. Set NZCV.
07:5D  02:8EBA 010EBA  ASR A, #12               Shift or rotate A. Set NZ.
07:5E  02:8EBC 010EBC  ADD A, R2                Add into A. Set NZCV.
07:5F  02:8EBE 010EBE  ST R15, A                Copy without changing flags.
07:60  02:8EC0 010EC0  LD A, R8                 Copy without changing flags.
07:61  02:8EC2 010EC2  AND A, #$F8              Logical result in A. Set NZ.
07:62  02:8EC4 010EC4  SHL A, #2                Shift or rotate A. Set NZ.
07:63  02:8EC6 010EC6  ST R14, A                Copy without changing flags.
07:64  02:8EC8 010EC8  LD A, R7                 Copy without changing flags.
07:65  02:8ECA 010ECA  AND A, #$07              Logical result in A. Set NZ.
07:66  02:8ECC 010ECC  OR A<<1, R14             Logical result in A. Set NZ.
07:67  02:8ECE 010ECE  ST R14, A                Copy without changing flags.
07:68  02:8ED0 010ED0  LD A, R7                 Copy without changing flags.
07:69  02:8ED2 010ED2  AND A, #$F8              Logical result in A. Set NZ.
07:6A  02:8ED4 010ED4  SHL A, #5                Shift or rotate A. Set NZ.
07:6B  02:8ED6 010ED6  ADD A, R14               Add into A. Set NZCV.
07:6C  02:8ED8 010ED8  ST DPR, A                Copy without changing flags.
07:6D  02:8EDA 010EDA  LD A, R13                Copy without changing flags.
07:6E  02:8EDC 010EDC  CMP A, R3                Test left minus right. Set NZCV.
07:6F  02:8EDE 010EDE  JMP.C $74                Branch if C is set within page.
07:70  02:8EE0 010EE0  LD A, R15                Copy without changing flags.
07:71  02:8EE2 010EE2  CMP A, R4                Test left minus right. Set NZCV.
07:72  02:8EE4 010EE4  SKIP C=1                 Skip one word on equality.
07:73  02:8EE6 010EE6  JMP $76                  Branch within page.
07:74  02:8EE8 010EE8  LD A, #$00               Copy without changing flags.
07:75  02:8EEA 010EEA  JMP $85                  Branch within page.
07:76  02:8EEC 010EEC  MUL A, R3                Signed product into MULH:MULL.
07:77  02:8EEE 010EEE  LD A, R13                Copy without changing flags.
07:78  02:8EF0 010EF0  ADD A, MULL              Add into A. Set NZCV.
07:79  02:8EF2 010EF2  ST R13, A                Copy without changing flags.
07:7A  02:8EF4 010EF4  LD A, #$0C               Copy without changing flags.
07:7B  02:8EF6 010EF6  ADD A<<8, R13            Add into A. Set NZCV.
07:7C  02:8EF8 010EF8  SHR A, #1                Shift or rotate A. Set NZ.
07:7D  02:8EFA 010EFA  RDRAM RAM.0, [A]         Read internal byte into latch.
07:7E  02:8EFC 010EFC  LD A, RAM                Copy without changing flags.
07:7F  02:8EFE 010EFE  SWAP A, R13              Exchange A with a general register.
07:80  02:8F00 010F00  SHL A, #23               Shift or rotate A. Set NZ.
07:81  02:8F02 010F02  SWAP A, R13              Exchange A with a general register.
07:82  02:8F04 010F04  SKIP N=0                 Skip one word on equality.
07:83  02:8F06 010F06  SHR A, #4                Shift or rotate A. Set NZ.
07:84  02:8F08 010F08  AND A, #$0F              Logical result in A. Set NZ.
07:85  02:8F0A 010F0A  ST R13, A                Copy without changing flags.
07:86  02:8F0C 010F0C  RDRAM RAM.0, [DPR+$11]   Read internal byte into latch.
07:87  02:8F0E 010F0E  LD A, RAM                Copy without changing flags.
07:88  02:8F10 010F10  SHL A, #1                Shift or rotate A. Set NZ.
07:89  02:8F12 010F12  SWAP A, R13              Exchange A with a general register.
07:8A  02:8F14 010F14  SHL A, #20               Shift or rotate A. Set NZ.
07:8B  02:8F16 010F16  SWAP A, R13              Exchange A with a general register.
07:8C  02:8F18 010F18  SKIP N=0                 Skip one word on equality.
07:8D  02:8F1A 010F1A  OR A, #$01               Logical result in A. Set NZ.
07:8E  02:8F1C 010F1C  ST RAM, A                Copy without changing flags.
07:8F  02:8F1E 010F1E  WRRAM [DPR+$11], RAM.0   Write internal byte from latch.
07:90  02:8F20 010F20  RDRAM RAM.0, [DPR+$10]   Read internal byte into latch.
07:91  02:8F22 010F22  LD A, RAM                Copy without changing flags.
07:92  02:8F24 010F24  SHL A, #1                Shift or rotate A. Set NZ.
07:93  02:8F26 010F26  SWAP A, R13              Exchange A with a general register.
07:94  02:8F28 010F28  SHL A, #1                Shift or rotate A. Set NZ.
07:95  02:8F2A 010F2A  SWAP A, R13              Exchange A with a general register.
07:96  02:8F2C 010F2C  SKIP N=0                 Skip one word on equality.
07:97  02:8F2E 010F2E  OR A, #$01               Logical result in A. Set NZ.
07:98  02:8F30 010F30  ST RAM, A                Copy without changing flags.
07:99  02:8F32 010F32  WRRAM [DPR+$10], RAM.0   Write internal byte from latch.
07:9A  02:8F34 010F34  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
07:9B  02:8F36 010F36  LD A, RAM                Copy without changing flags.
07:9C  02:8F38 010F38  SHL A, #1                Shift or rotate A. Set NZ.
07:9D  02:8F3A 010F3A  SWAP A, R13              Exchange A with a general register.
07:9E  02:8F3C 010F3C  SHL A, #1                Shift or rotate A. Set NZ.
07:9F  02:8F3E 010F3E  SWAP A, R13              Exchange A with a general register.
07:A0  02:8F40 010F40  SKIP N=0                 Skip one word on equality.
07:A1  02:8F42 010F42  OR A, #$01               Logical result in A. Set NZ.
07:A2  02:8F44 010F44  ST RAM, A                Copy without changing flags.
07:A3  02:8F46 010F46  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
07:A4  02:8F48 010F48  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
07:A5  02:8F4A 010F4A  LD A, RAM                Copy without changing flags.
07:A6  02:8F4C 010F4C  SHL A, #1                Shift or rotate A. Set NZ.
07:A7  02:8F4E 010F4E  SWAP A, R13              Exchange A with a general register.
07:A8  02:8F50 010F50  SHL A, #1                Shift or rotate A. Set NZ.
07:A9  02:8F52 010F52  SWAP A, R13              Exchange A with a general register.
07:AA  02:8F54 010F54  SKIP N=0                 Skip one word on equality.
07:AB  02:8F56 010F56  OR A, #$01               Logical result in A. Set NZ.
07:AC  02:8F58 010F58  ST RAM, A                Copy without changing flags.
07:AD  02:8F5A 010F5A  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
07:AE  02:8F5C 010F5C  LD A, R8                 Copy without changing flags.
07:AF  02:8F5E 010F5E  ADD A, #$01              Add into A. Set NZCV.
07:B0  02:8F60 010F60  ST R8, A                 Copy without changing flags.
07:B1  02:8F62 010F62  CMP A, R3                Test left minus right. Set NZCV.
07:B2  02:8F64 010F64  SKIP Z=1                 Skip one word on equality.
07:B3  02:8F66 010F66  JMP $46                  Branch within page.
07:B4  02:8F68 010F68  LD A, #$00               Copy without changing flags.
07:B5  02:8F6A 010F6A  ST R8, A                 Copy without changing flags.
07:B6  02:8F6C 010F6C  LD A, R7                 Copy without changing flags.
07:B7  02:8F6E 010F6E  ADD A, #$01              Add into A. Set NZCV.
07:B8  02:8F70 010F70  ST R7, A                 Copy without changing flags.
07:B9  02:8F72 010F72  INC MAR                  Advance external address by one byte.
07:BA  02:8F74 010F74  LD A, MAR                Copy without changing flags.
07:BB  02:8F76 010F76  ADD A, #$00              Add into A. Set NZCV.
07:BC  02:8F78 010F78  SKIP Z=1                 Skip one word on equality.
07:BD  02:8F7A 010F7A  JMP $42                  Branch within page.
07:BE  02:8F7C 010F7C  HALT                     Halt until next request.
```

## Page 08

```asm
CX4    SNES    File    Instruction              Effect
08:00  02:9000 011000  JMP $15                  Append. Reuse the existing buffer and jump directly to setup.
08:01  02:9002 011002  LD A, #$03               Clear. Form an internal byte pointer to $300.
08:02  02:9004 011004  ADD A<<8, #$00           Add into A. Set NZCV.
08:03  02:9006 011006  ST DPR, A                Copy without changing flags.
08:04  02:9008 011008  LD A, #$02               Copy without changing flags.
08:05  02:900A 01100A  ADD A<<8, #$40           Add into A. Set NZCV.
08:06  02:900C 01100C  ST R13, A                R13 counts $240 groups of four consecutive bytes.
08:07  02:900E 01100E  LD A, #$00               Copy without changing flags.
08:08  02:9010 011010  ST RAM, A                Copy without changing flags.
08:09  02:9012 011012  WRRAM [DPR+$00], RAM.0   First store in one iteration of the 2304-byte clear.
08:0A  02:9014 011014  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
08:0B  02:9016 011016  WRRAM [DPR+$02], RAM.0   Write internal byte from latch.
08:0C  02:9018 011018  WRRAM [DPR+$03], RAM.0   Write internal byte from latch.
08:0D  02:901A 01101A  LD A, DPR                Copy without changing flags.
08:0E  02:901C 01101C  ADD A, #$04              Add into A. Set NZCV.
08:0F  02:901E 01101E  ST DPR, A                Copy without changing flags.
08:10  02:9020 011020  LD A, R13                Copy without changing flags.
08:11  02:9022 011022  SUB A, #$01              Subtract right from left into A. Set NZCV.
08:12  02:9024 011024  ST R13, A                Copy without changing flags.
08:13  02:9026 011026  SKIP Z=1                 Skip the loop back when R13 becomes zero.
08:14  02:9028 011028  JMP $09                  Branch within page.
08:15  02:902A 01102A  LD P, #$0A               Join both entries. Select page $0A for the far calls.
08:16  02:902C 01102C  LD A, #$02               Copy without changing flags.
08:17  02:902E 01102E  ADD A<<8, #$80           Add into A. Set NZCV.
08:18  02:9030 011030  ST DPR, A                DPR=$280 for local coordinates, saved registers and count.
08:19  02:9032 011032  LD A, R0                 Copy without changing flags.
08:1A  02:9034 011034  ST MAR, A                Start at the 24-bit segment list published by the host in R0.
08:1B  02:9036 011036  LD PH, #$00              Replace only the indicated bits of P.
08:1C  02:9038 011038  LD A, R2                 Copy without changing flags.
08:1D  02:903A 01103A  JSR P:$8C                Resolve low angle byte. Copy the factor pair to R6 and R7.
08:1E  02:903C 01103C  ST R6, A                 Copy without changing flags.
08:1F  02:903E 01103E  LD A, R11                Copy without changing flags.
08:20  02:9040 011040  ST R7, A                 Copy without changing flags.
08:21  02:9042 011042  LD A, R2                 Copy without changing flags.
08:22  02:9044 011044  SHR A, #8                Shift or rotate A. Set NZ.
08:23  02:9046 011046  JSR P:$8C                Resolve middle angle byte. Copy to R8 and R9.
08:24  02:9048 011048  ST R8, A                 Copy without changing flags.
08:25  02:904A 01104A  LD A, R11                Copy without changing flags.
08:26  02:904C 01104C  ST R9, A                 Copy without changing flags.
08:27  02:904E 01104E  LD A, R2                 Copy without changing flags.
08:28  02:9050 011050  SHR A, #16               Shift or rotate A. Set NZ.
08:29  02:9052 011052  JSR P:$8C                Resolve high angle byte. Keep the pair in R10 and R11.
08:2A  02:9054 011054  LD MDR, ROMBUS           Read the high byte of the first near pointer.
08:2B  02:9056 011056  INC MAR                  Advance external address by one byte.
08:2C  02:9058 011058  WAIT                     Finish pending external access.
08:2D  02:905A 01105A  ADD A<<8, MDR            Add into A. Set NZCV.
08:2E  02:905C 01105C  LD MDR, ROMBUS           Start external read at MAR.
08:2F  02:905E 01105E  INC MAR                  Advance external address by one byte.
08:30  02:9060 011060  WAIT                     Finish pending external access.
08:31  02:9062 011062  ADD A<<8, MDR            Add into A. Set NZCV.
08:32  02:9064 011064  SHL A, #8                Drop older bits and leave the near pointer in bits 23..8.
08:33  02:9066 011066  CMP A, K$FFFF00          Test left minus right. Set NZCV.
08:34  02:9068 011068  SKIP Z=1                 On $FFFF, skip the jump to the explicit first point.
08:35  02:906A 01106A  JMP $3B                  Branch within page.
08:36  02:906C 01106C  RDRAM RAM.0, [DPR+$06]   Reuse the last projected endpoint X from $286.
08:37  02:906E 01106E  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
08:38  02:9070 011070  RDRAM RAM.0, [DPR+$09]   Reuse the last projected endpoint Y from $289.
08:39  02:9072 011072  WRRAM [DPR+$03], RAM.0   Write internal byte from latch.
08:3A  02:9074 011074  JMP $44                  Branch within page.
08:3B  02:9076 011076  OR A, #$28               X2  Insert the revision-specific bank below the first near address.
08:3B  02:9076 011076  OR A, #$08               X3  Insert the revision-specific bank below the first near address.
08:3C  02:9078 011078  ROR A, #8                Rotate the bank into bits 23..16 and the near address into 15..0.
08:3D  02:907A 01107A  JSR P:$CD                Fetch the first point through 0A:CD and restore the record cursor.
08:3E  02:907C 01107C  JSR $61                  Transform the first point. R15 returns X and A returns Y.
08:3F  02:907E 01107E  ST RAM, A                Copy without changing flags.
08:40  02:9080 011080  WRRAM [DPR+$03], RAM.0   Write internal byte from latch.
08:41  02:9082 011082  LD A, R15                Copy without changing flags.
08:42  02:9084 011084  ST RAM, A                Copy without changing flags.
08:43  02:9086 011086  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
08:44  02:9088 011088  JSR P:$C4                Read the second address and its point through 0A:C4.
08:45  02:908A 01108A  JSR $61                  Save return and branch within page.
08:46  02:908C 01108C  ST RAM, A                Copy without changing flags.
08:47  02:908E 01108E  WRRAM [DPR+$09], RAM.0   Write internal byte from latch.
08:48  02:9090 011090  LD A, R15                Copy without changing flags.
08:49  02:9092 011092  ST RAM, A                Copy without changing flags.
08:4A  02:9094 011094  WRRAM [DPR+$06], RAM.0   Write internal byte from latch.
08:4B  02:9096 011096  LD MDR, ROMBUS           Read the fifth byte and advance to the next record.
08:4C  02:9098 011098  INC MAR                  Advance external address by one byte.
08:4D  02:909A 01109A  WAIT                     Finish pending external access.
08:4E  02:909C 01109C  LD A, MDR                Copy without changing flags.
08:4F  02:909E 01109E  AND A, #$01              Logical result in A. Set NZ.
08:50  02:90A0 0110A0  SHL A, #7                Shift or rotate A. Set NZ.
08:51  02:90A2 0110A2  ST R1, A                 Copy without changing flags.
08:52  02:90A4 0110A4  LD A, MDR                Copy without changing flags.
08:53  02:90A6 0110A6  AND A, #$02              Logical result in A. Set NZ.
08:54  02:90A8 0110A8  SHL A, #14               Shift or rotate A. Set NZ.
08:55  02:90AA 0110AA  OR A, R1                 Logical result in A. Set NZ.
08:56  02:90AC 0110AC  ST R1, A                 R1 positions input bits 0 and 1 at bits 7 and 15.
08:57  02:90AE 0110AE  JSR P:$00                Visit all samples on this segment including both ends.
08:58  02:90B0 0110B0  RDRAM RAM.0, [DPR+$15]   Read the low byte of the count at $295.
08:59  02:90B2 0110B2  LD A, RAM                Copy without changing flags.
08:5A  02:90B4 0110B4  SUB A, #$01              Subtract right from left into A. Set NZCV.
08:5B  02:90B6 0110B6  ST RAM, A                Copy without changing flags.
08:5C  02:90B8 0110B8  WRRAM [DPR+$15], RAM.0   Write the low byte only. The adjacent host write at $296 survives.
08:5D  02:90BA 0110BA  AND A, #$FF              Set Z from the remaining low byte independently of the upper latch.
08:5E  02:90BC 0110BC  SKIP Z=1                 Skip one word on equality.
08:5F  02:90BE 0110BE  JMP $2A                  Branch within page.
08:60  02:90C0 0110C0  HALT                     Return control to the host after the last record.
08:61  02:90C2 0110C2  LD A, R4                 Move the depth origin by R12 before the three rotations.
08:62  02:90C4 0110C4  SUB A, R12               Subtract right from left into A. Set NZCV.
08:63  02:90C6 0110C6  ST R4, A                 Copy without changing flags.
08:64  02:90C8 0110C8  LD A, R3                 Copy without changing flags.
08:65  02:90CA 0110CA  MUL A, R7                Signed product into MULH:MULL.
08:66  02:90CC 0110CC  NOP                      No register change.
08:67  02:90CE 0110CE  LD A, MULL               Copy without changing flags.
08:68  02:90D0 0110D0  SHR A, #16               Shift or rotate A. Set NZ.
08:69  02:90D2 0110D2  ST R14, A                Copy without changing flags.
08:6A  02:90D4 0110D4  LD A, MULH               Copy without changing flags.
08:6B  02:90D6 0110D6  ADD A<<8, R14            Combine the product halves for a signed product shifted right 16.
08:6C  02:90D8 0110D8  ST R14, A                Copy without changing flags.
08:6D  02:90DA 0110DA  LD A, R4                 Copy without changing flags.
08:6E  02:90DC 0110DC  MUL A, R6                Signed product into MULH:MULL.
08:6F  02:90DE 0110DE  NOP                      No register change.
08:70  02:90E0 0110E0  LD A, MULL               Copy without changing flags.
08:71  02:90E2 0110E2  SHR A, #16               Shift or rotate A. Set NZ.
08:72  02:90E4 0110E4  ST R15, A                Copy without changing flags.
08:73  02:90E6 0110E6  LD A, MULH               Copy without changing flags.
08:74  02:90E8 0110E8  ADD A<<8, R15            Add into A. Set NZCV.
08:75  02:90EA 0110EA  ADD A, R14               Add into A. Set NZCV.
08:76  02:90EC 0110EC  ST R13, A                Copy without changing flags.
08:77  02:90EE 0110EE  LD A, R3                 Copy without changing flags.
08:78  02:90F0 0110F0  MUL A, R6                Signed product into MULH:MULL.
08:79  02:90F2 0110F2  NOP                      No register change.
08:7A  02:90F4 0110F4  LD A, MULL               Copy without changing flags.
08:7B  02:90F6 0110F6  SHR A, #16               Shift or rotate A. Set NZ.
08:7C  02:90F8 0110F8  ST R14, A                Copy without changing flags.
08:7D  02:90FA 0110FA  LD A, MULH               Copy without changing flags.
08:7E  02:90FC 0110FC  ADD A<<8, R14            Add into A. Set NZCV.
08:7F  02:90FE 0110FE  ST R14, A                Copy without changing flags.
08:80  02:9100 011100  LD A, R4                 Copy without changing flags.
08:81  02:9102 011102  MUL A, R7                Signed product into MULH:MULL.
08:82  02:9104 011104  NOP                      No register change.
08:83  02:9106 011106  LD A, MULL               Copy without changing flags.
08:84  02:9108 011108  SHR A, #16               Shift or rotate A. Set NZ.
08:85  02:910A 01110A  ST R15, A                Copy without changing flags.
08:86  02:910C 01110C  LD A, MULH               Copy without changing flags.
08:87  02:910E 01110E  ADD A<<8, R15            Add into A. Set NZCV.
08:88  02:9110 011110  SUB A, R14               Subtract right from left into A. Set NZCV.
08:89  02:9112 011112  ST R4, A                 Copy without changing flags.
08:8A  02:9114 011114  LD A, R13                Copy without changing flags.
08:8B  02:9116 011116  ST R3, A                 Finish Y/Z. Each product was truncated before the sum or difference.
08:8C  02:9118 011118  LD A, R2                 Copy without changing flags.
08:8D  02:911A 01111A  MUL A, R9                Signed product into MULH:MULL.
08:8E  02:911C 01111C  NOP                      No register change.
08:8F  02:911E 01111E  LD A, MULL               Copy without changing flags.
08:90  02:9120 011120  SHR A, #16               Shift or rotate A. Set NZ.
08:91  02:9122 011122  ST R14, A                Copy without changing flags.
08:92  02:9124 011124  LD A, MULH               Copy without changing flags.
08:93  02:9126 011126  ADD A<<8, R14            Add into A. Set NZCV.
08:94  02:9128 011128  ST R14, A                Copy without changing flags.
08:95  02:912A 01112A  LD A, R4                 Copy without changing flags.
08:96  02:912C 01112C  MUL A, R8                Signed product into MULH:MULL.
08:97  02:912E 01112E  NOP                      No register change.
08:98  02:9130 011130  LD A, MULL               Copy without changing flags.
08:99  02:9132 011132  SHR A, #16               Shift or rotate A. Set NZ.
08:9A  02:9134 011134  ST R15, A                Copy without changing flags.
08:9B  02:9136 011136  LD A, MULH               Copy without changing flags.
08:9C  02:9138 011138  ADD A<<8, R15            Add into A. Set NZCV.
08:9D  02:913A 01113A  SUBR A, R14              Subtract left from right into A. Set NZCV.
08:9E  02:913C 01113C  ST R13, A                Copy without changing flags.
08:9F  02:913E 01113E  LD A, R2                 Copy without changing flags.
08:A0  02:9140 011140  MUL A, R8                Signed product into MULH:MULL.
08:A1  02:9142 011142  NOP                      No register change.
08:A2  02:9144 011144  LD A, MULL               Copy without changing flags.
08:A3  02:9146 011146  SHR A, #16               Shift or rotate A. Set NZ.
08:A4  02:9148 011148  ST R14, A                Copy without changing flags.
08:A5  02:914A 01114A  LD A, MULH               Copy without changing flags.
08:A6  02:914C 01114C  ADD A<<8, R14            Add into A. Set NZCV.
08:A7  02:914E 01114E  ST R14, A                Copy without changing flags.
08:A8  02:9150 011150  LD A, R4                 Copy without changing flags.
08:A9  02:9152 011152  MUL A, R9                Signed product into MULH:MULL.
08:AA  02:9154 011154  NOP                      No register change.
08:AB  02:9156 011156  LD A, MULL               Copy without changing flags.
08:AC  02:9158 011158  SHR A, #16               Shift or rotate A. Set NZ.
08:AD  02:915A 01115A  ST R15, A                Copy without changing flags.
08:AE  02:915C 01115C  LD A, MULH               Copy without changing flags.
08:AF  02:915E 01115E  ADD A<<8, R15            Add into A. Set NZCV.
08:B0  02:9160 011160  ADD A, R14               Add into A. Set NZCV.
08:B1  02:9162 011162  ST R4, A                 Copy without changing flags.
08:B2  02:9164 011164  LD A, R13                Copy without changing flags.
08:B3  02:9166 011166  ST R2, A                 Finish X/Z, keeping the new depth in R4.
08:B4  02:9168 011168  LD A, R2                 Copy without changing flags.
08:B5  02:916A 01116A  MUL A, R11               Signed product into MULH:MULL.
08:B6  02:916C 01116C  NOP                      No register change.
08:B7  02:916E 01116E  LD A, MULL               Copy without changing flags.
08:B8  02:9170 011170  SHR A, #16               Shift or rotate A. Set NZ.
08:B9  02:9172 011172  ST R14, A                Copy without changing flags.
08:BA  02:9174 011174  LD A, MULH               Copy without changing flags.
08:BB  02:9176 011176  ADD A<<8, R14            Add into A. Set NZCV.
08:BC  02:9178 011178  ST R14, A                Copy without changing flags.
08:BD  02:917A 01117A  LD A, R3                 Copy without changing flags.
08:BE  02:917C 01117C  MUL A, R10               Signed product into MULH:MULL.
08:BF  02:917E 01117E  NOP                      No register change.
08:C0  02:9180 011180  LD A, MULL               Copy without changing flags.
08:C1  02:9182 011182  SHR A, #16               Shift or rotate A. Set NZ.
08:C2  02:9184 011184  ST R15, A                Copy without changing flags.
08:C3  02:9186 011186  LD A, MULH               Copy without changing flags.
08:C4  02:9188 011188  ADD A<<8, R15            Add into A. Set NZCV.
08:C5  02:918A 01118A  ADD A, R14               Add into A. Set NZCV.
08:C6  02:918C 01118C  ST R13, A                Copy without changing flags.
08:C7  02:918E 01118E  LD A, R2                 Copy without changing flags.
08:C8  02:9190 011190  MUL A, R10               Signed product into MULH:MULL.
08:C9  02:9192 011192  NOP                      No register change.
08:CA  02:9194 011194  LD A, MULL               Copy without changing flags.
08:CB  02:9196 011196  SHR A, #16               Shift or rotate A. Set NZ.
08:CC  02:9198 011198  ST R14, A                Copy without changing flags.
08:CD  02:919A 01119A  LD A, MULH               Copy without changing flags.
08:CE  02:919C 01119C  ADD A<<8, R14            Add into A. Set NZCV.
08:CF  02:919E 01119E  ST R14, A                Copy without changing flags.
08:D0  02:91A0 0111A0  LD A, R3                 Copy without changing flags.
08:D1  02:91A2 0111A2  MUL A, R11               Signed product into MULH:MULL.
08:D2  02:91A4 0111A4  NOP                      No register change.
08:D3  02:91A6 0111A6  LD A, MULL               Copy without changing flags.
08:D4  02:91A8 0111A8  SHR A, #16               Shift or rotate A. Set NZ.
08:D5  02:91AA 0111AA  ST R15, A                Copy without changing flags.
08:D6  02:91AC 0111AC  LD A, MULH               Copy without changing flags.
08:D7  02:91AE 0111AE  ADD A<<8, R15            Add into A. Set NZCV.
08:D8  02:91B0 0111B0  SUB A, R14               Subtract right from left into A. Set NZCV.
08:D9  02:91B2 0111B2  ST R3, A                 Copy without changing flags.
08:DA  02:91B4 0111B4  LD A, R13                Copy without changing flags.
08:DB  02:91B6 0111B6  ST R2, A                 Finish X/Y. R2 and R3 now hold the rotated coordinates.
08:DC  02:91B8 0111B8  LD A, R4                 Copy without changing flags.
08:DD  02:91BA 0111BA  ADD A, R12               Add into A. Set NZCV.
08:DE  02:91BC 0111BC  ST R4, A                 Restore the depth origin. Neither output uses a divide by Z.
08:DF  02:91BE 0111BE  LD A, R2                 Copy without changing flags.
08:E0  02:91C0 0111C0  MUL A, R5                Signed product into MULH:MULL.
08:E1  02:91C2 0111C2  LD A, #$30               Copy without changing flags.
08:E2  02:91C4 0111C4  ADD A, MULH              Add into A. Set NZCV.
08:E3  02:91C6 0111C6  ST R15, A                R15 = 48 plus the high half of the signed horizontal product.
08:E4  02:91C8 0111C8  LD A, R3                 Copy without changing flags.
08:E5  02:91CA 0111CA  MUL A, R5                Signed product into MULH:MULL.
08:E6  02:91CC 0111CC  LD A, #$30               Copy without changing flags.
08:E7  02:91CE 0111CE  ADD A, MULH              Add into A. Set NZCV.
08:E8  02:91D0 0111D0  RTS                      A returns the vertical result with the same scale and bias.
08:E9  02:91D2 0111D2  LD A, R4                 Restore the cursor and saved factors after a segment.
08:EA  02:91D4 0111D4  ST MAR, A                Copy without changing flags.
08:EB  02:91D6 0111D6  RDRAM RAM.0, [DPR+$0C]   Read internal byte into latch.
08:EC  02:91D8 0111D8  RDRAM RAM.1, [DPR+$0D]   Read internal byte into latch.
08:ED  02:91DA 0111DA  RDRAM RAM.2, [DPR+$0E]   Read internal byte into latch.
08:EE  02:91DC 0111DC  LD A, RAM                Copy without changing flags.
08:EF  02:91DE 0111DE  ST R6, A                 Copy without changing flags.
08:F0  02:91E0 0111E0  RDRAM RAM.0, [DPR+$0F]   Read internal byte into latch.
08:F1  02:91E2 0111E2  RDRAM RAM.1, [DPR+$10]   Read internal byte into latch.
08:F2  02:91E4 0111E4  RDRAM RAM.2, [DPR+$11]   Read internal byte into latch.
08:F3  02:91E6 0111E6  LD A, RAM                Copy without changing flags.
08:F4  02:91E8 0111E8  ST R7, A                 Copy without changing flags.
08:F5  02:91EA 0111EA  RDRAM RAM.0, [DPR+$12]   Read internal byte into latch.
08:F6  02:91EC 0111EC  RDRAM RAM.1, [DPR+$13]   Read internal byte into latch.
08:F7  02:91EE 0111EE  RDRAM RAM.2, [DPR+$14]   Read internal byte into latch.
08:F8  02:91F0 0111F0  LD A, RAM                Copy without changing flags.
08:F9  02:91F2 0111F2  ST R8, A                 Copy without changing flags.
08:FA  02:91F4 0111F4  RTS                      Restore page and PC from stack.
```

## Page 09

```asm
CX4    SNES    File    Instruction              Effect
09:00  02:9200 011200  LD P, #$02               Command 0D. Preserve sign-extended components in R8 and R9.
09:01  02:9202 011202  LD A, R0                 Copy without changing flags.
09:02  02:9204 011204  SXW A                    Sign extend 16 bits. Set NZ.
09:03  02:9206 011206  ST R8, A                 Copy without changing flags.
09:04  02:9208 011208  LD A, R1                 Copy without changing flags.
09:05  02:920A 01120A  SXW A                    Sign extend 16 bits. Set NZ.
09:06  02:920C 01120C  ST R9, A                 Copy without changing flags.
09:07  02:920E 01120E  LD A, R2                 Copy without changing flags.
09:08  02:9210 011210  ST R10, A                Copy without changing flags.
09:09  02:9212 011212  MUL A, R8                Signed product into MULH:MULL.
09:0A  02:9214 011214  NOP                      No register change.
09:0B  02:9216 011216  LD A, MULL               Copy without changing flags.
09:0C  02:9218 011218  SHR A, #4                Shift or rotate A. Set NZ.
09:0D  02:921A 01121A  ST R11, A                Copy without changing flags.
09:0E  02:921C 01121C  LD A, MULH               Copy without changing flags.
09:0F  02:921E 01121E  SHL A, #20               Shift or rotate A. Set NZ.
09:10  02:9220 011220  ADD A, R11               Add into A. Set NZCV.
09:11  02:9222 011222  ST R11, A                R11 receives bits 4 through 27 of X times the input scale.
09:12  02:9224 011224  LD A, R9                 Copy without changing flags.
09:13  02:9226 011226  MUL A, R10               Signed product into MULH:MULL.
09:14  02:9228 011228  NOP                      No register change.
09:15  02:922A 01122A  LD A, MULL               Copy without changing flags.
09:16  02:922C 01122C  SHR A, #4                Shift or rotate A. Set NZ.
09:17  02:922E 01122E  ST R12, A                Copy without changing flags.
09:18  02:9230 011230  LD A, MULH               Copy without changing flags.
09:19  02:9232 011232  SHL A, #20               Shift or rotate A. Set NZ.
09:1A  02:9234 011234  ADD A, R12               Add into A. Set NZCV.
09:1B  02:9236 011236  ST R12, A                R12 receives the second product reduced in the same way.
09:1C  02:9238 011238  LD A, R8                 Copy without changing flags.
09:1D  02:923A 01123A  ST R0, A                 Copy without changing flags.
09:1E  02:923C 01123C  LD A, R9                 Copy without changing flags.
09:1F  02:923E 01123E  ST R1, A                 Copy without changing flags.
09:20  02:9240 011240  JSR $8E                  Recompute the fixed-point length from the two input words.
09:21  02:9242 011242  ST R13, A                Copy without changing flags.
09:22  02:9244 011244  CMP A, K$010000          Test left minus right. Set NZCV.
09:23  02:9246 011246  JMP.Z $37                A length of exactly 16 uses the products already shifted by four.
09:24  02:9248 011248  LD A, R11                Copy without changing flags.
09:25  02:924A 01124A  SHL A, #4                Shift or rotate A. Set NZ.
09:26  02:924C 01124C  ST R0, A                 Copy without changing flags.
09:27  02:924E 01124E  LD A, R13                Copy without changing flags.
09:28  02:9250 011250  ASR A, #12               Shift or rotate A. Set NZ.
09:29  02:9252 011252  ST R1, A                 Copy without changing flags.
09:2A  02:9254 011254  JSR P:$8C                First scaled component divided by the integer length.
09:2B  02:9256 011256  ST R11, A                Copy without changing flags.
09:2C  02:9258 011258  LD A, R12                Copy without changing flags.
09:2D  02:925A 01125A  SHL A, #4                Shift or rotate A. Set NZ.
09:2E  02:925C 01125C  ST R0, A                 Copy without changing flags.
09:2F  02:925E 01125E  LD A, R13                Copy without changing flags.
09:30  02:9260 011260  ASR A, #12               Shift or rotate A. Set NZ.
09:31  02:9262 011262  ST R1, A                 Copy without changing flags.
09:32  02:9264 011264  JSR P:$8C                Save return and branch via P.
09:33  02:9266 011266  ST R4, A                 Return second component in R4 and the saved first component in R3.
09:34  02:9268 011268  LD A, R11                Copy without changing flags.
09:35  02:926A 01126A  ST R3, A                 Copy without changing flags.
09:36  02:926C 01126C  JMP $3B                  Branch within page.
09:37  02:926E 01126E  LD A, R11                Copy without changing flags.
09:38  02:9270 011270  ST R3, A                 Copy without changing flags.
09:39  02:9272 011272  LD A, R12                Copy without changing flags.
09:3A  02:9274 011274  ST R4, A                 Copy without changing flags.
09:3B  02:9276 011276  RTS                      Restore page and PC from stack.
09:3C  02:9278 011278  LD P, #$02               Command 10 treats the speed as a signed 16-bit word.
09:3D  02:927A 01127A  LD A, R1                 Copy without changing flags.
09:3E  02:927C 01127C  AND A, K$00FFFF          Logical result in A. Set NZ.
09:3F  02:927E 01127E  SXW A                    Sign extend 16 bits. Set NZ.
09:40  02:9280 011280  ST R1, A                 Copy without changing flags.
09:41  02:9282 011282  LD A, #$01               Copy without changing flags.
09:42  02:9284 011284  ADD A<<8, #$FF           Add into A. Set NZCV.
09:43  02:9286 011286  AND A, R0                Logical result in A. Set NZ.
09:44  02:9288 011288  ST R4, A                 Copy without changing flags.
09:45  02:928A 01128A  JSR P:$B9                Save return and branch via P.
09:46  02:928C 01128C  ASR A, #7                Arithmetic shift after the X coefficient has acquired its sign.
09:47  02:928E 01128E  MUL A, R1                Signed product into MULH:MULL.
09:48  02:9290 011290  NOP                      No register change.
09:49  02:9292 011292  LD A, MULL               Copy without changing flags.
09:4A  02:9294 011294  SHR A, #16               Shift or rotate A. Set NZ.
09:4B  02:9296 011296  ST R5, A                 Copy without changing flags.
09:4C  02:9298 011298  LD A, MULH               Copy without changing flags.
09:4D  02:929A 01129A  ADD A<<8, R5             Add into A. Set NZCV.
09:4E  02:929C 01129C  ST R2, A                 R2 receives bits 16 through 39 of the signed X product.
09:4F  02:929E 01129E  LD A, R4                 Copy without changing flags.
09:50  02:92A0 0112A0  JSR P:$BA                Save return and branch via P.
09:51  02:92A2 0112A2  ASR A, #7                Shift or rotate A. Set NZ.
09:52  02:92A4 0112A4  MUL A, R1                Signed product into MULH:MULL.
09:53  02:92A6 0112A6  NOP                      No register change.
09:54  02:92A8 0112A8  LD A, MULL               Copy without changing flags.
09:55  02:92AA 0112AA  SHR A, #16               Shift or rotate A. Set NZ.
09:56  02:92AC 0112AC  ST R5, A                 Copy without changing flags.
09:57  02:92AE 0112AE  LD A, MULH               Copy without changing flags.
09:58  02:92B0 0112B0  ADD A<<8, R5             Add into A. Set NZCV.
09:59  02:92B2 0112B2  ST R3, A                 R3 receives bits 16 through 39 of the signed up product.
09:5A  02:92B4 0112B4  RTS                      Restore page and PC from stack.
09:5B  02:92B6 0112B6  LD P, #$02               Command 1F preserves signs in R8 and R9 for quadrant selection.
09:5C  02:92B8 0112B8  LD A, R0                 Copy without changing flags.
09:5D  02:92BA 0112BA  SXW A                    Sign extend 16 bits. Set NZ.
09:5E  02:92BC 0112BC  ST R0, A                 Copy without changing flags.
09:5F  02:92BE 0112BE  ST R8, A                 Copy without changing flags.
09:60  02:92C0 0112C0  LD A, R1                 Copy without changing flags.
09:61  02:92C2 0112C2  SXW A                    Sign extend 16 bits. Set NZ.
09:62  02:92C4 0112C4  ST R1, A                 Copy without changing flags.
09:63  02:92C6 0112C6  ST R9, A                 Copy without changing flags.
09:64  02:92C8 0112C8  JSR $8E                  Save return and branch within page.
09:65  02:92CA 0112CA  SHR A, #12               Shift or rotate A. Set NZ.
09:66  02:92CC 0112CC  ST R1, A                 Use the truncated nonnegative length as divisor.
09:67  02:92CE 0112CE  LD A, R9                 Copy without changing flags.
09:68  02:92D0 0112D0  CMP A, K$000000          Test left minus right. Set NZCV.
09:69  02:92D2 0112D2  SKIP N=1                 Skip one word on equality.
09:6A  02:92D4 0112D4  JMP $6C                  Branch within page.
09:6B  02:92D6 0112D6  SUBR A, K$000000         Subtract left from right into A. Set NZCV.
09:6C  02:92D8 0112D8  SHL A, #7                Shift or rotate A. Set NZ.
09:6D  02:92DA 0112DA  SUB A, #$01              Subtract one even when up is zero. At radius one the quotient is -1.
09:6E  02:92DC 0112DC  ST R0, A                 Copy without changing flags.
09:6F  02:92DE 0112DE  JSR P:$8C                Save return and branch via P.
09:70  02:92E0 0112E0  ADD A, #$80              Add into A. Set NZCV.
09:71  02:92E2 0112E2  ST R0, A                 Copy without changing flags.
09:72  02:92E4 0112E4  LD A, #$02               Copy without changing flags.
09:73  02:92E6 0112E6  ADD A<<8, R0             Add into A. Set NZCV.
09:74  02:92E8 0112E8  RDROM A                  Read the low ten address bits of $280 plus the signed quotient.
09:75  02:92EA 0112EA  LD A, ROM                Copy without changing flags.
09:76  02:92EC 0112EC  SHR A, #16               The high byte supplies the first-quadrant angle.
09:77  02:92EE 0112EE  ST R0, A                 Copy without changing flags.
09:78  02:92F0 0112F0  LD A, R9                 Copy without changing flags.
09:79  02:92F2 0112F2  CMP A, K$000000          Test left minus right. Set NZCV.
09:7A  02:92F4 0112F4  JMP.N $84                Branch if N is set within page.
09:7B  02:92F6 0112F6  LD A, R8                 Copy without changing flags.
09:7C  02:92F8 0112F8  CMP A, K$000000          Test left minus right. Set NZCV.
09:7D  02:92FA 0112FA  JMP.N $81                Branch if N is set within page.
09:7E  02:92FC 0112FC  LD A, R0                 Copy without changing flags.
09:7F  02:92FE 0112FE  ST R2, A                 Copy without changing flags.
09:80  02:9300 011300  JMP $8C                  Branch within page.
09:81  02:9302 011302  LD A, K$000100           Copy without changing flags.
09:82  02:9304 011304  SUB A, R0                Negative X with nonnegative up selects 256 minus the angle.
09:83  02:9306 011306  JMP $8C                  Branch within page.
09:84  02:9308 011308  LD A, R8                 Copy without changing flags.
09:85  02:930A 01130A  CMP A, K$000000          Test left minus right. Set NZCV.
09:86  02:930C 01130C  JMP.N $8A                Branch if N is set within page.
09:87  02:930E 01130E  LD A, K$000100           Copy without changing flags.
09:88  02:9310 011310  SUB A<<1, R0             Nonnegative X with negative up selects 512 minus the angle.
09:89  02:9312 011312  JMP $8C                  Branch within page.
09:8A  02:9314 011314  LD A, R0                 Copy without changing flags.
09:8B  02:9316 011316  ADD A, K$000100          Add into A. Set NZCV.
09:8C  02:9318 011318  ST R2, A                 Return the raw heading. 512 remains distinct from zero for the host.
09:8D  02:931A 01131A  RTS                      Restore page and PC from stack.
09:8E  02:931C 01131C  LD P, #$02               Sum of the two low 24-bit squares. The caller chooses the output scale.
09:8F  02:931E 01131E  LD A, R0                 Copy without changing flags.
09:90  02:9320 011320  MUL A, R0                Signed product into MULH:MULL.
09:91  02:9322 011322  NOP                      No register change.
09:92  02:9324 011324  LD A, MULL               Copy without changing flags.
09:93  02:9326 011326  ST R0, A                 Copy without changing flags.
09:94  02:9328 011328  LD A, R1                 Copy without changing flags.
09:95  02:932A 01132A  MUL A, R1                Signed product into MULH:MULL.
09:96  02:932C 01132C  NOP                      No register change.
09:97  02:932E 01132E  LD A, MULL               Copy without changing flags.
09:98  02:9330 011330  ADD A, R0                The sum wraps here before taking the square root.
09:99  02:9332 011332  JSR P:$32                Save return and branch via P.
09:9A  02:9334 011334  RTS                      Restore page and PC from stack.
```

## Page 0A

```asm
CX4    SNES    File    Instruction              Effect
0A:00  02:9400 011400  LD A, R6                 Save R6 through R8 and MAR before finding coordinate differences.
0A:01  02:9402 011402  ST RAM, A                Copy without changing flags.
0A:02  02:9404 011404  WRRAM [DPR+$0C], RAM.0   Write internal byte from latch.
0A:03  02:9406 011406  WRRAM [DPR+$0D], RAM.1   Write internal byte from latch.
0A:04  02:9408 011408  WRRAM [DPR+$0E], RAM.2   Write internal byte from latch.
0A:05  02:940A 01140A  LD A, R7                 Copy without changing flags.
0A:06  02:940C 01140C  ST RAM, A                Copy without changing flags.
0A:07  02:940E 01140E  WRRAM [DPR+$0F], RAM.0   Write internal byte from latch.
0A:08  02:9410 011410  WRRAM [DPR+$10], RAM.1   Write internal byte from latch.
0A:09  02:9412 011412  WRRAM [DPR+$11], RAM.2   Write internal byte from latch.
0A:0A  02:9414 011414  LD A, R8                 Copy without changing flags.
0A:0B  02:9416 011416  ST RAM, A                Copy without changing flags.
0A:0C  02:9418 011418  WRRAM [DPR+$12], RAM.0   Write internal byte from latch.
0A:0D  02:941A 01141A  WRRAM [DPR+$13], RAM.1   Write internal byte from latch.
0A:0E  02:941C 01141C  WRRAM [DPR+$14], RAM.2   Write internal byte from latch.
0A:0F  02:941E 01141E  LD A, MAR                Copy without changing flags.
0A:10  02:9420 011420  ST R4, A                 Copy without changing flags.
0A:11  02:9422 011422  LD A, #$00               Copy without changing flags.
0A:12  02:9424 011424  ST MAR, A                Copy without changing flags.
0A:13  02:9426 011426  RDRAM RAM.0, [DPR+$06]   Read internal byte into latch.
0A:14  02:9428 011428  LD A, RAM                Copy without changing flags.
0A:15  02:942A 01142A  AND A, #$FF              Logical result in A. Set NZ.
0A:16  02:942C 01142C  ST R15, A                Copy without changing flags.
0A:17  02:942E 01142E  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0A:18  02:9430 011430  LD A, RAM                Copy without changing flags.
0A:19  02:9432 011432  AND A, #$FF              Logical result in A. Set NZ.
0A:1A  02:9434 011434  SUB A, R15               Subtract right from left into A. Set NZCV.
0A:1B  02:9436 011436  JMP.C $1F                Branch if C is set within page.
0A:1C  02:9438 011438  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:1D  02:943A 01143A  ADD A, #$01              Add into A. Set NZCV.
0A:1E  02:943C 01143C  INC MAR                  Negative X difference sets direction bit zero in MAR.
0A:1F  02:943E 01143E  ST R14, A                Copy without changing flags.
0A:20  02:9440 011440  RDRAM RAM.0, [DPR+$09]   Read internal byte into latch.
0A:21  02:9442 011442  LD A, RAM                Copy without changing flags.
0A:22  02:9444 011444  AND A, #$FF              Logical result in A. Set NZ.
0A:23  02:9446 011446  ST R15, A                Copy without changing flags.
0A:24  02:9448 011448  RDRAM RAM.0, [DPR+$03]   Read internal byte into latch.
0A:25  02:944A 01144A  LD A, RAM                Copy without changing flags.
0A:26  02:944C 01144C  AND A, #$FF              Logical result in A. Set NZ.
0A:27  02:944E 01144E  SUB A, R15               Subtract right from left into A. Set NZCV.
0A:28  02:9450 011450  JMP.C $2D                Branch if C is set within page.
0A:29  02:9452 011452  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:2A  02:9454 011454  ADD A, #$01              Add into A. Set NZCV.
0A:2B  02:9456 011456  INC MAR                  Two increments encode positive travel along Y in bit one.
0A:2C  02:9458 011458  INC MAR                  Advance external address by one byte.
0A:2D  02:945A 01145A  ST R13, A                Copy without changing flags.
0A:2E  02:945C 01145C  CMP A, R14               Test left minus right. Set NZCV.
0A:2F  02:945E 01145E  JMP.C $37                Y is dominant on equal absolute differences.
0A:30  02:9460 011460  SWAP A, R14              Exchange A with a general register.
0A:31  02:9462 011462  ST R13, A                Copy without changing flags.
0A:32  02:9464 011464  JSR $F2                  Save return and branch within page.
0A:33  02:9466 011466  ST R3, A                 Copy without changing flags.
0A:34  02:9468 011468  LD A, K$000100           Copy without changing flags.
0A:35  02:946A 01146A  ST R2, A                 Copy without changing flags.
0A:36  02:946C 01146C  JMP $3B                  Branch within page.
0A:37  02:946E 01146E  JSR $F2                  Compute the minor X step for a Y-major segment.
0A:38  02:9470 011470  ST R2, A                 Copy without changing flags.
0A:39  02:9472 011472  LD A, K$000100           Copy without changing flags.
0A:3A  02:9474 011474  ST R3, A                 Copy without changing flags.
0A:3B  02:9476 011476  LD A, MAR                Copy without changing flags.
0A:3C  02:9478 011478  SHL A, #23               Shift or rotate A. Set NZ.
0A:3D  02:947A 01147A  JMP.N $42                Branch if N is set within page.
0A:3E  02:947C 01147C  LD A, R2                 Copy without changing flags.
0A:3F  02:947E 01147E  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:40  02:9480 011480  ADD A, #$01              Add into A. Set NZCV.
0A:41  02:9482 011482  ST R2, A                 Copy without changing flags.
0A:42  02:9484 011484  LD A, MAR                Copy without changing flags.
0A:43  02:9486 011486  SHL A, #22               Shift or rotate A. Set NZ.
0A:44  02:9488 011488  JMP.N $49                Branch if N is set within page.
0A:45  02:948A 01148A  LD A, R3                 Copy without changing flags.
0A:46  02:948C 01148C  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:47  02:948E 01148E  ADD A, #$01              Add into A. Set NZCV.
0A:48  02:9490 011490  ST R3, A                 Copy without changing flags.
0A:49  02:9492 011492  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0A:4A  02:9494 011494  LD A, RAM                Copy without changing flags.
0A:4B  02:9496 011496  AND A<<8, K$00FFFF       Logical result in A. Set NZ.
0A:4C  02:9498 011498  ST R14, A                Copy without changing flags.
0A:4D  02:949A 01149A  RDRAM RAM.0, [DPR+$03]   Read internal byte into latch.
0A:4E  02:949C 01149C  LD A, RAM                Copy without changing flags.
0A:4F  02:949E 01149E  AND A<<8, K$00FFFF       Logical result in A. Set NZ.
0A:50  02:94A0 0114A0  ST R15, A                Copy without changing flags.
0A:51  02:94A2 0114A2  LD A, #$FF               Copy without changing flags.
0A:52  02:94A4 0114A4  ST R0, A                 Copy without changing flags.
0A:53  02:94A6 0114A6  LD A, R14                Start or continue the inclusive fixed-point walk.
0A:54  02:94A8 0114A8  SHR A, #11               Shift or rotate A. Set NZ.
0A:55  02:94AA 0114AA  SHL A, #8                Shift or rotate A. Set NZ.
0A:56  02:94AC 0114AC  ST R6, A                 Copy without changing flags.
0A:57  02:94AE 0114AE  LD A, R15                Copy without changing flags.
0A:58  02:94B0 0114B0  SHR A, #11               Shift or rotate A. Set NZ.
0A:59  02:94B2 0114B2  ADD A, R6                Add into A. Set NZCV.
0A:5A  02:94B4 0114B4  CMP A, R0                Test left minus right. Set NZCV.
0A:5B  02:94B6 0114B6  JMP.Z $68                Reuse the cached tile base when both tile indices match.
0A:5C  02:94B8 0114B8  ST R0, A                 Copy without changing flags.
0A:5D  02:94BA 0114BA  LD A, R15                Copy without changing flags.
0A:5E  02:94BC 0114BC  SHR A, #11               Shift or rotate A. Set NZ.
0A:5F  02:94BE 0114BE  MUL A, #$C0              Signed product into MULH:MULL.
0A:60  02:94C0 0114C0  LD A, R14                Copy without changing flags.
0A:61  02:94C2 0114C2  SHR A, #8                Shift or rotate A. Set NZ.
0A:62  02:94C4 0114C4  AND A, #$F8              Logical result in A. Set NZ.
0A:63  02:94C6 0114C6  ADD A<<1, MULL           Add into A. Set NZCV.
0A:64  02:94C8 0114C8  ST R7, A                 Copy without changing flags.
0A:65  02:94CA 0114CA  LD A, #$03               Copy without changing flags.
0A:66  02:94CC 0114CC  ADD A<<8, R7             Add into A. Set NZCV.
0A:67  02:94CE 0114CE  ST R7, A                 R7 addresses a tile inside the region at $300.
0A:68  02:94D0 0114D0  LD A, R15                Copy without changing flags.
0A:69  02:94D2 0114D2  SHR A, #7                Shift or rotate A. Set NZ.
0A:6A  02:94D4 0114D4  AND A, #$0E              Logical result in A. Set NZ.
0A:6B  02:94D6 0114D6  ADD A, R7                Add into A. Set NZCV.
0A:6C  02:94D8 0114D8  ST DPR, A                DPR selects the two-plane row inside this tile.
0A:6D  02:94DA 0114DA  LD A, R14                Copy without changing flags.
0A:6E  02:94DC 0114DC  SHR A, #8                Shift or rotate A. Set NZ.
0A:6F  02:94DE 0114DE  AND A, #$07              Logical result in A. Set NZ.
0A:70  02:94E0 0114E0  ST R8, A                 Copy without changing flags.
0A:71  02:94E2 0114E2  LD A, R1                 Copy without changing flags.
0A:72  02:94E4 0114E4  SHR A, R8                Position the two mask bits at the destination column.
0A:73  02:94E6 0114E6  ST R8, A                 Copy without changing flags.
0A:74  02:94E8 0114E8  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0A:75  02:94EA 0114EA  RDRAM RAM.1, [DPR+$01]   Read internal byte into latch.
0A:76  02:94EC 0114EC  LD A, RAM                Copy without changing flags.
0A:77  02:94EE 0114EE  OR A, R8                 Preserve bits already present in the row.
0A:78  02:94F0 0114F0  ST RAM, A                Copy without changing flags.
0A:79  02:94F2 0114F2  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0A:7A  02:94F4 0114F4  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
0A:7B  02:94F6 0114F6  LD A, R14                Copy without changing flags.
0A:7C  02:94F8 0114F8  ADD A, R2                Add into A. Set NZCV.
0A:7D  02:94FA 0114FA  ST R14, A                Copy without changing flags.
0A:7E  02:94FC 0114FC  LD A, R15                Copy without changing flags.
0A:7F  02:94FE 0114FE  ADD A, R3                Add into A. Set NZCV.
0A:80  02:9500 011500  ST R15, A                Copy without changing flags.
0A:81  02:9502 011502  LD A, R13                Copy without changing flags.
0A:82  02:9504 011504  SUB A, #$01              Subtract right from left into A. Set NZCV.
0A:83  02:9506 011506  ST R13, A                Copy without changing flags.
0A:84  02:9508 011508  JMP.C $53                Repeat while the decrement has no borrow, including the zero visit.
0A:85  02:950A 01150A  LD A, #$02               Copy without changing flags.
0A:86  02:950C 01150C  ADD A<<8, #$80           Add into A. Set NZCV.
0A:87  02:950E 01150E  ST DPR, A                Copy without changing flags.
0A:88  02:9510 011510  LD P, #$08               Load next far page.
0A:89  02:9512 011512  JSR P:$E9                Call page $08 to restore MAR and R6 through R8.
0A:8A  02:9514 011514  LD P, #$0A               Load next far page.
0A:8B  02:9516 011516  RTS                      Restore page and PC from stack.
0A:8C  02:9518 011518  AND A, #$FF              Keep one control byte before scaling the angle by four.
0A:8D  02:951A 01151A  SHL A, #2                Shift or rotate A. Set NZ.
0A:8E  02:951C 01151C  ST R15, A                Copy without changing flags.
0A:8F  02:951E 01151E  AND A, #$7F              Logical result in A. Set NZ.
0A:90  02:9520 011520  ST RAM, A                Copy without changing flags.
0A:91  02:9522 011522  LD A, R15                Copy without changing flags.
0A:92  02:9524 011524  AND A, #$80              Logical result in A. Set NZ.
0A:93  02:9526 011526  JMP.Z $98                Mirror the index in odd quadrants.
0A:94  02:9528 011528  LD A, RAM                Copy without changing flags.
0A:95  02:952A 01152A  SUBR A, #$80             Subtract left from right into A. Set NZCV.
0A:96  02:952C 01152C  ST RAM, A                Copy without changing flags.
0A:97  02:952E 01152E  JMP $99                  Branch within page.
0A:98  02:9530 011530  LD A, RAM                Copy without changing flags.
0A:99  02:9532 011532  CMP A, #$80              Test left minus right. Set NZCV.
0A:9A  02:9534 011534  JMP.Z $AA                Handle the exact quarter turn without a data ROM lookup.
0A:9B  02:9536 011536  LD A, #$02               Copy without changing flags.
0A:9C  02:9538 011538  ADD A<<8, #$00           Add into A. Set NZCV.
0A:9D  02:953A 01153A  OR A, RAM                Logical result in A. Set NZ.
0A:9E  02:953C 01153C  RDROM A                  Read the first factor at data ROM $200 plus the folded index.
0A:9F  02:953E 01153E  LD A, ROM                Copy without changing flags.
0A:A0  02:9540 011540  SHR A, #8                Shift or rotate A. Set NZ.
0A:A1  02:9542 011542  ST R10, A                Copy without changing flags.
0A:A2  02:9544 011544  LD A, #$03               Copy without changing flags.
0A:A3  02:9546 011546  ADD A<<8, #$80           Add into A. Set NZCV.
0A:A4  02:9548 011548  OR A, RAM                Logical result in A. Set NZ.
0A:A5  02:954A 01154A  RDROM A                  Read the second factor from the $380 region.
0A:A6  02:954C 01154C  LD A, ROM                Copy without changing flags.
0A:A7  02:954E 01154E  SHR A, #8                Shift or rotate A. Set NZ.
0A:A8  02:9550 011550  ST R11, A                Copy without changing flags.
0A:A9  02:9552 011552  JMP $AF                  Branch within page.
0A:AA  02:9554 011554  LD A, K$FFFFFF           Special maximum magnitude. R10 becomes $00FFFF and R11 zero.
0A:AB  02:9556 011556  SHR A, #8                Shift or rotate A. Set NZ.
0A:AC  02:9558 011558  ST R10, A                Copy without changing flags.
0A:AD  02:955A 01155A  LD A, #$00               Copy without changing flags.
0A:AE  02:955C 01155C  ST R11, A                Copy without changing flags.
0A:AF  02:955E 01155E  LD A, R15                Copy without changing flags.
0A:B0  02:9560 011560  SHL A, #15               Shift or rotate A. Set NZ.
0A:B1  02:9562 011562  SKIP N=1                 Skip one word on equality.
0A:B2  02:9564 011564  JMP $B7                  Branch within page.
0A:B3  02:9566 011566  LD A, R10                Copy without changing flags.
0A:B4  02:9568 011568  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:B5  02:956A 01156A  ADD A, #$01              Add into A. Set NZCV.
0A:B6  02:956C 01156C  ST R10, A                Copy without changing flags.
0A:B7  02:956E 01156E  LD A, R15                Copy without changing flags.
0A:B8  02:9570 011570  SHR A, #7                Shift or rotate A. Set NZ.
0A:B9  02:9572 011572  ADD A, #$01              Add into A. Set NZCV.
0A:BA  02:9574 011574  AND A, #$03              Logical result in A. Set NZ.
0A:BB  02:9576 011576  CMP A, #$02              Test left minus right. Set NZCV.
0A:BC  02:9578 011578  SKIP C=1                 Skip one word on equality.
0A:BD  02:957A 01157A  JMP $C2                  Branch within page.
0A:BE  02:957C 01157C  LD A, R11                Copy without changing flags.
0A:BF  02:957E 01157E  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0A:C0  02:9580 011580  ADD A, #$01              Add into A. Set NZCV.
0A:C1  02:9582 011582  ST R11, A                Copy without changing flags.
0A:C2  02:9584 011584  LD A, R10                Copy without changing flags.
0A:C3  02:9586 011586  RTS                      Restore page and PC from stack.
0A:C4  02:9588 011588  LD A, #$28               X2  Start the second address with the revision-specific bank.
0A:C4  02:9588 011588  LD A, #$08               X3  Start the second address with the revision-specific bank.
0A:C5  02:958A 01158A  LD MDR, ROMBUS           Start external read at MAR.
0A:C6  02:958C 01158C  INC MAR                  Advance external address by one byte.
0A:C7  02:958E 01158E  WAIT                     Finish pending external access.
0A:C8  02:9590 011590  ADD A<<8, MDR            Add into A. Set NZCV.
0A:C9  02:9592 011592  LD MDR, ROMBUS           Start external read at MAR.
0A:CA  02:9594 011594  INC MAR                  Advance external address by one byte.
0A:CB  02:9596 011596  WAIT                     Finish pending external access.
0A:CC  02:9598 011598  ADD A<<8, MDR            Add into A. Set NZCV.
0A:CD  02:959A 01159A  ST R15, A                A holds the complete point address for either endpoint.
0A:CE  02:959C 01159C  LD A, MAR                Copy without changing flags.
0A:CF  02:959E 01159E  SWAP A, R15              R15 saves the record cursor. A takes the point pointer.
0A:D0  02:95A0 0115A0  ST MAR, A                Copy without changing flags.
0A:D1  02:95A2 0115A2  LD MDR, ROMBUS           Start external read at MAR.
0A:D2  02:95A4 0115A4  INC MAR                  Advance external address by one byte.
0A:D3  02:95A6 0115A6  WAIT                     Finish pending external access.
0A:D4  02:95A8 0115A8  LD A, MDR                Copy without changing flags.
0A:D5  02:95AA 0115AA  LD MDR, ROMBUS           Start external read at MAR.
0A:D6  02:95AC 0115AC  INC MAR                  Advance external address by one byte.
0A:D7  02:95AE 0115AE  WAIT                     Finish pending external access.
0A:D8  02:95B0 0115B0  ADD A<<8, MDR            Add into A. Set NZCV.
0A:D9  02:95B2 0115B2  SHL A, #8                Shift or rotate A. Set NZ.
0A:DA  02:95B4 0115B4  ST R2, A                 First signed big-endian component shifted left by eight.
0A:DB  02:95B6 0115B6  LD MDR, ROMBUS           Start external read at MAR.
0A:DC  02:95B8 0115B8  INC MAR                  Advance external address by one byte.
0A:DD  02:95BA 0115BA  WAIT                     Finish pending external access.
0A:DE  02:95BC 0115BC  LD A, MDR                Copy without changing flags.
0A:DF  02:95BE 0115BE  LD MDR, ROMBUS           Start external read at MAR.
0A:E0  02:95C0 0115C0  INC MAR                  Advance external address by one byte.
0A:E1  02:95C2 0115C2  WAIT                     Finish pending external access.
0A:E2  02:95C4 0115C4  ADD A<<8, MDR            Add into A. Set NZCV.
0A:E3  02:95C6 0115C6  SHL A, #8                Shift or rotate A. Set NZ.
0A:E4  02:95C8 0115C8  ST R3, A                 Second signed big-endian component shifted left by eight.
0A:E5  02:95CA 0115CA  LD MDR, ROMBUS           Start external read at MAR.
0A:E6  02:95CC 0115CC  INC MAR                  Advance external address by one byte.
0A:E7  02:95CE 0115CE  WAIT                     Finish pending external access.
0A:E8  02:95D0 0115D0  LD A, MDR                Copy without changing flags.
0A:E9  02:95D2 0115D2  LD MDR, ROMBUS           Start external read at MAR.
0A:EA  02:95D4 0115D4  INC MAR                  Advance external address by one byte.
0A:EB  02:95D6 0115D6  WAIT                     Finish pending external access.
0A:EC  02:95D8 0115D8  ADD A<<8, MDR            Add into A. Set NZCV.
0A:ED  02:95DA 0115DA  SHL A, #8                Shift or rotate A. Set NZ.
0A:EE  02:95DC 0115DC  ST R4, A                 Third signed big-endian component shifted left by eight.
0A:EF  02:95DE 0115DE  LD A, R15                Copy without changing flags.
0A:F0  02:95E0 0115E0  ST MAR, A                Resume reading the five-byte record at its saved position.
0A:F1  02:95E2 0115E2  RTS                      Restore page and PC from stack.
0A:F2  02:95E4 0115E4  LD A, R14                Copy without changing flags.
0A:F3  02:95E6 0115E6  CMP A, #$00              Test left minus right. Set NZCV.
0A:F4  02:95E8 0115E8  JMP.Z $FD                A zero minor length returns zero without a reciprocal lookup.
0A:F5  02:95EA 0115EA  LD A, #$00               Copy without changing flags.
0A:F6  02:95EC 0115EC  ADD A, R13               Add into A. Set NZCV.
0A:F7  02:95EE 0115EE  RDROM A                  Index the data ROM with the dominant length.
0A:F8  02:95F0 0115F0  LD A, ROM                Copy without changing flags.
0A:F9  02:95F2 0115F2  SHR A, #15               Shift or rotate A. Set NZ.
0A:FA  02:95F4 0115F4  MUL A, R14               Signed product into MULH:MULL.
0A:FB  02:95F6 0115F6  NOP                      No register change.
0A:FC  02:95F8 0115F8  LD A, MULL               Return the low product after reducing the reciprocal by 15 bits.
0A:FD  02:95FA 0115FA  RTS                      Restore page and PC from stack.
```

## Page 0B

```asm
CX4    SNES    File    Instruction              Effect
0B:00  02:9600 011600  JSR $80                  Save return and branch within page.
0B:01  02:9602 011602  LD A, K$000000           Copy without changing flags.
0B:02  02:9604 011604  ST R15, A                Copy without changing flags.
0B:03  02:9606 011606  LD A, K$000000           Copy without changing flags.
0B:04  02:9608 011608  ST R12, A                Copy without changing flags.
0B:05  02:960A 01160A  LD A, R12                Copy without changing flags.
0B:06  02:960C 01160C  SUB A, R0                Subtract right from left into A. Set NZCV.
0B:07  02:960E 01160E  MUL A, R2                Signed product into MULH:MULL.
0B:08  02:9610 011610  NOP                      No register change.
0B:09  02:9612 011612  LD A, MULL               Copy without changing flags.
0B:0A  02:9614 011614  ASR A, #8                Shift or rotate A. Set NZ.
0B:0B  02:9616 011616  ADD A, R0                Add into A. Set NZCV.
0B:0C  02:9618 011618  ST R8, A                 Copy without changing flags.
0B:0D  02:961A 01161A  CMP A, K$000000          Test left minus right. Set NZCV.
0B:0E  02:961C 01161C  JMP.N $20                Branch if N is set within page.
0B:0F  02:961E 01161E  CMP A, R3                Test left minus right. Set NZCV.
0B:10  02:9620 011620  JMP.C $20                Branch if C is set within page.
0B:11  02:9622 011622  LD A, R15                Copy without changing flags.
0B:12  02:9624 011624  SUB A, R1                Subtract right from left into A. Set NZCV.
0B:13  02:9626 011626  MUL A, R5                Signed product into MULH:MULL.
0B:14  02:9628 011628  NOP                      No register change.
0B:15  02:962A 01162A  LD A, MULL               Copy without changing flags.
0B:16  02:962C 01162C  ASR A, #8                Shift or rotate A. Set NZ.
0B:17  02:962E 01162E  ADD A, R1                Add into A. Set NZCV.
0B:18  02:9630 011630  ST R7, A                 Copy without changing flags.
0B:19  02:9632 011632  CMP A, K$000000          Test left minus right. Set NZCV.
0B:1A  02:9634 011634  JMP.N $20                Branch if N is set within page.
0B:1B  02:9636 011636  CMP A, R4                Test left minus right. Set NZCV.
0B:1C  02:9638 011638  JMP.C $20                Branch if C is set within page.
0B:1D  02:963A 01163A  LD A, R12                Copy without changing flags.
0B:1E  02:963C 01163C  ST R13, A                Copy without changing flags.
0B:1F  02:963E 01163E  JSR $2D                  Save return and branch within page.
0B:20  02:9640 011640  LD A, R12                Copy without changing flags.
0B:21  02:9642 011642  ADD A, #$01              Add into A. Set NZCV.
0B:22  02:9644 011644  ST R12, A                Copy without changing flags.
0B:23  02:9646 011646  CMP A, R3                Test left minus right. Set NZCV.
0B:24  02:9648 011648  SKIP C=1                 Skip one word on equality.
0B:25  02:964A 01164A  JMP $05                  Branch within page.
0B:26  02:964C 01164C  LD A, R15                Copy without changing flags.
0B:27  02:964E 01164E  ADD A, #$01              Add into A. Set NZCV.
0B:28  02:9650 011650  ST R15, A                Copy without changing flags.
0B:29  02:9652 011652  CMP A, R4                Test left minus right. Set NZCV.
0B:2A  02:9654 011654  SKIP C=1                 Skip one word on equality.
0B:2B  02:9656 011656  JMP $03                  Branch within page.
0B:2C  02:9658 011658  HALT                     Halt until next request.
0B:2D  02:965A 01165A  LD A, R8                 Copy without changing flags.
0B:2E  02:965C 01165C  AND A, #$F8              Logical result in A. Set NZ.
0B:2F  02:965E 01165E  SHL A, #2                Shift or rotate A. Set NZ.
0B:30  02:9660 011660  ST R14, A                Copy without changing flags.
0B:31  02:9662 011662  LD A, R7                 Copy without changing flags.
0B:32  02:9664 011664  AND A, #$07              Logical result in A. Set NZ.
0B:33  02:9666 011666  OR A<<1, R14             Logical result in A. Set NZ.
0B:34  02:9668 011668  ST R14, A                Copy without changing flags.
0B:35  02:966A 01166A  LD A, R7                 Copy without changing flags.
0B:36  02:966C 01166C  AND A, #$F8              Logical result in A. Set NZ.
0B:37  02:966E 01166E  SHR A, #3                Shift or rotate A. Set NZ.
0B:38  02:9670 011670  MUL A, R3                Signed product into MULH:MULL.
0B:39  02:9672 011672  NOP                      No register change.
0B:3A  02:9674 011674  LD A, MULL               Copy without changing flags.
0B:3B  02:9676 011676  SHL A, #2                Shift or rotate A. Set NZ.
0B:3C  02:9678 011678  ADD A, R14               Add into A. Set NZCV.
0B:3D  02:967A 01167A  ST DPR, A                Copy without changing flags.
0B:3E  02:967C 01167C  LD A, R13                Copy without changing flags.
0B:3F  02:967E 01167E  CMP A, R3                Test left minus right. Set NZCV.
0B:40  02:9680 011680  JMP.C $45                Branch if C is set within page.
0B:41  02:9682 011682  LD A, R15                Copy without changing flags.
0B:42  02:9684 011684  CMP A, R4                Test left minus right. Set NZCV.
0B:43  02:9686 011686  SKIP C=1                 Skip one word on equality.
0B:44  02:9688 011688  JMP $47                  Branch within page.
0B:45  02:968A 01168A  LD A, #$00               Copy without changing flags.
0B:46  02:968C 01168C  JMP $56                  Branch within page.
0B:47  02:968E 01168E  MUL A, R3                Signed product into MULH:MULL.
0B:48  02:9690 011690  LD A, R13                Copy without changing flags.
0B:49  02:9692 011692  ADD A, MULL              Add into A. Set NZCV.
0B:4A  02:9694 011694  ST R13, A                Copy without changing flags.
0B:4B  02:9696 011696  LD A, #$0C               Copy without changing flags.
0B:4C  02:9698 011698  ADD A<<8, R13            Add into A. Set NZCV.
0B:4D  02:969A 01169A  SHR A, #1                Shift or rotate A. Set NZ.
0B:4E  02:969C 01169C  RDRAM RAM.0, [A]         Read internal byte into latch.
0B:4F  02:969E 01169E  LD A, RAM                Copy without changing flags.
0B:50  02:96A0 0116A0  SWAP A, R13              Exchange A with a general register.
0B:51  02:96A2 0116A2  SHL A, #23               Shift or rotate A. Set NZ.
0B:52  02:96A4 0116A4  SWAP A, R13              Exchange A with a general register.
0B:53  02:96A6 0116A6  SKIP N=0                 Skip one word on equality.
0B:54  02:96A8 0116A8  SHR A, #4                Shift or rotate A. Set NZ.
0B:55  02:96AA 0116AA  AND A, #$0F              Logical result in A. Set NZ.
0B:56  02:96AC 0116AC  ST R13, A                Copy without changing flags.
0B:57  02:96AE 0116AE  RDRAM RAM.0, [DPR+$11]   Read internal byte into latch.
0B:58  02:96B0 0116B0  LD A, RAM                Copy without changing flags.
0B:59  02:96B2 0116B2  SHL A, #1                Shift or rotate A. Set NZ.
0B:5A  02:96B4 0116B4  SWAP A, R13              Exchange A with a general register.
0B:5B  02:96B6 0116B6  SHL A, #20               Shift or rotate A. Set NZ.
0B:5C  02:96B8 0116B8  SWAP A, R13              Exchange A with a general register.
0B:5D  02:96BA 0116BA  SKIP N=0                 Skip one word on equality.
0B:5E  02:96BC 0116BC  OR A, #$01               Logical result in A. Set NZ.
0B:5F  02:96BE 0116BE  ST RAM, A                Copy without changing flags.
0B:60  02:96C0 0116C0  WRRAM [DPR+$11], RAM.0   Write internal byte from latch.
0B:61  02:96C2 0116C2  RDRAM RAM.0, [DPR+$10]   Read internal byte into latch.
0B:62  02:96C4 0116C4  LD A, RAM                Copy without changing flags.
0B:63  02:96C6 0116C6  SHL A, #1                Shift or rotate A. Set NZ.
0B:64  02:96C8 0116C8  SWAP A, R13              Exchange A with a general register.
0B:65  02:96CA 0116CA  SHL A, #1                Shift or rotate A. Set NZ.
0B:66  02:96CC 0116CC  SWAP A, R13              Exchange A with a general register.
0B:67  02:96CE 0116CE  SKIP N=0                 Skip one word on equality.
0B:68  02:96D0 0116D0  OR A, #$01               Logical result in A. Set NZ.
0B:69  02:96D2 0116D2  ST RAM, A                Copy without changing flags.
0B:6A  02:96D4 0116D4  WRRAM [DPR+$10], RAM.0   Write internal byte from latch.
0B:6B  02:96D6 0116D6  RDRAM RAM.0, [DPR+$01]   Read internal byte into latch.
0B:6C  02:96D8 0116D8  LD A, RAM                Copy without changing flags.
0B:6D  02:96DA 0116DA  SHL A, #1                Shift or rotate A. Set NZ.
0B:6E  02:96DC 0116DC  SWAP A, R13              Exchange A with a general register.
0B:6F  02:96DE 0116DE  SHL A, #1                Shift or rotate A. Set NZ.
0B:70  02:96E0 0116E0  SWAP A, R13              Exchange A with a general register.
0B:71  02:96E2 0116E2  SKIP N=0                 Skip one word on equality.
0B:72  02:96E4 0116E4  OR A, #$01               Logical result in A. Set NZ.
0B:73  02:96E6 0116E6  ST RAM, A                Copy without changing flags.
0B:74  02:96E8 0116E8  WRRAM [DPR+$01], RAM.0   Write internal byte from latch.
0B:75  02:96EA 0116EA  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0B:76  02:96EC 0116EC  LD A, RAM                Copy without changing flags.
0B:77  02:96EE 0116EE  SHL A, #1                Shift or rotate A. Set NZ.
0B:78  02:96F0 0116F0  SWAP A, R13              Exchange A with a general register.
0B:79  02:96F2 0116F2  SHL A, #1                Shift or rotate A. Set NZ.
0B:7A  02:96F4 0116F4  SWAP A, R13              Exchange A with a general register.
0B:7B  02:96F6 0116F6  SKIP N=0                 Skip one word on equality.
0B:7C  02:96F8 0116F8  OR A, #$01               Logical result in A. Set NZ.
0B:7D  02:96FA 0116FA  ST RAM, A                Copy without changing flags.
0B:7E  02:96FC 0116FC  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0B:7F  02:96FE 0116FE  RTS                      Restore page and PC from stack.
0B:80  02:9700 011700  LD A, K$000000           Copy without changing flags.
0B:81  02:9702 011702  ST RAM, A                Copy without changing flags.
0B:82  02:9704 011704  LD A, #$00               Copy without changing flags.
0B:83  02:9706 011706  ADD A<<8, #$05           Add into A. Set NZCV.
0B:84  02:9708 011708  ADD A<<8, #$FE           Add into A. Set NZCV.
0B:85  02:970A 01170A  ST DPR, A                Copy without changing flags.
0B:86  02:970C 01170C  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0B:87  02:970E 01170E  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
0B:88  02:9710 011710  LD A, DPR                Copy without changing flags.
0B:89  02:9712 011712  SUB A, #$02              Subtract right from left into A. Set NZCV.
0B:8A  02:9714 011714  ST DPR, A                Copy without changing flags.
0B:8B  02:9716 011716  JMP.C $86                Branch if C is set within page.
0B:8C  02:9718 011718  RTS                      Restore page and PC from stack.
```

## Page 0C

```asm
CX4    SNES    File    Instruction              Effect
0C:00  02:9800 011800  LD A, #$00               Copy without changing flags.
0C:01  02:9802 011802  ST R6, A                 Copy without changing flags.
0C:02  02:9804 011804  LD A, #$3F               Copy without changing flags.
0C:03  02:9806 011806  ADD A<<8, #$3F           Add into A. Set NZCV.
0C:04  02:9808 011808  ADD A<<8, #$3F           Add into A. Set NZCV.
0C:05  02:980A 01180A  ST R8, A                 Copy without changing flags.
0C:06  02:980C 01180C  LD A, #$C0               Copy without changing flags.
0C:07  02:980E 01180E  ADD A<<8, #$C0           Add into A. Set NZCV.
0C:08  02:9810 011810  ADD A<<8, #$C0           Add into A. Set NZCV.
0C:09  02:9812 011812  ST R10, A                Copy without changing flags.
0C:0A  02:9814 011814  LD A, #$02               Copy without changing flags.
0C:0B  02:9816 011816  SHL A, #8                Shift or rotate A. Set NZ.
0C:0C  02:9818 011818  ST R9, A                 Copy without changing flags.
0C:0D  02:981A 01181A  LD A, #$0A               Copy without changing flags.
0C:0E  02:981C 01181C  ADD A<<8, #$00           Add into A. Set NZCV.
0C:0F  02:981E 01181E  ST R13, A                Copy without changing flags.
0C:10  02:9820 011820  LD A, R0                 Copy without changing flags.
0C:11  02:9822 011822  ST RAM, A                Copy without changing flags.
0C:12  02:9824 011824  LD A, #$0B               Copy without changing flags.
0C:13  02:9826 011826  ADD A<<8, #$00           Add into A. Set NZCV.
0C:14  02:9828 011828  ADD A, R1                Add into A. Set NZCV.
0C:15  02:982A 01182A  WRRAM [A], RAM.0         Write internal byte from latch.
0C:16  02:982C 01182C  LD A, #$09               Copy without changing flags.
0C:17  02:982E 01182E  ADD A<<8, #$F0           Add into A. Set NZCV.
0C:18  02:9830 011830  ST DPR, A                Copy without changing flags.
0C:19  02:9832 011832  LD A, #$FF               Copy without changing flags.
0C:1A  02:9834 011834  ADD A<<8, #$00           Add into A. Set NZCV.
0C:1B  02:9836 011836  ST RAM, A                Copy without changing flags.
0C:1C  02:9838 011838  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0C:1D  02:983A 01183A  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
0C:1E  02:983C 01183C  WRRAM [DPR+$02], RAM.0   Write internal byte from latch.
0C:1F  02:983E 01183E  WRRAM [DPR+$03], RAM.1   Write internal byte from latch.
0C:20  02:9840 011840  WRRAM [DPR+$04], RAM.0   Write internal byte from latch.
0C:21  02:9842 011842  WRRAM [DPR+$05], RAM.1   Write internal byte from latch.
0C:22  02:9844 011844  WRRAM [DPR+$06], RAM.0   Write internal byte from latch.
0C:23  02:9846 011846  WRRAM [DPR+$07], RAM.1   Write internal byte from latch.
0C:24  02:9848 011848  WRRAM [DPR+$08], RAM.0   Write internal byte from latch.
0C:25  02:984A 01184A  WRRAM [DPR+$09], RAM.1   Write internal byte from latch.
0C:26  02:984C 01184C  WRRAM [DPR+$0A], RAM.0   Write internal byte from latch.
0C:27  02:984E 01184E  WRRAM [DPR+$0B], RAM.1   Write internal byte from latch.
0C:28  02:9850 011850  WRRAM [DPR+$0C], RAM.0   Write internal byte from latch.
0C:29  02:9852 011852  WRRAM [DPR+$0D], RAM.1   Write internal byte from latch.
0C:2A  02:9854 011854  WRRAM [DPR+$0E], RAM.0   Write internal byte from latch.
0C:2B  02:9856 011856  WRRAM [DPR+$0F], RAM.1   Write internal byte from latch.
0C:2C  02:9858 011858  LD A, DPR                Copy without changing flags.
0C:2D  02:985A 01185A  SUB A, #$10              Subtract right from left into A. Set NZCV.
0C:2E  02:985C 01185C  ST DPR, A                Copy without changing flags.
0C:2F  02:985E 01185E  JMP.C $1C                Branch if C is set within page.
0C:30  02:9860 011860  LD A, #$80               Copy without changing flags.
0C:31  02:9862 011862  ST R3, A                 Copy without changing flags.
0C:32  02:9864 011864  LD A, #$00               Copy without changing flags.
0C:33  02:9866 011866  ST R11, A                Copy without changing flags.
0C:34  02:9868 011868  LD A, #$0B               Copy without changing flags.
0C:35  02:986A 01186A  OR A<<8, R1              Logical result in A. Set NZ.
0C:36  02:986C 01186C  RDRAM RAM.0, [A]         Read internal byte into latch.
0C:37  02:986E 01186E  LD A, RAM                Copy without changing flags.
0C:38  02:9870 011870  ADD A, #$10              Add into A. Set NZCV.
0C:39  02:9872 011872  AND A, #$FF              Logical result in A. Set NZ.
0C:3A  02:9874 011874  JMP.Z $80                Branch if Z is set within page.
0C:3B  02:9876 011876  ST R5, A                 Copy without changing flags.
0C:3C  02:9878 011878  LD A, #$00               Copy without changing flags.
0C:3D  02:987A 01187A  ST MAR, A                Copy without changing flags.
0C:3E  02:987C 01187C  LD A, R6                 Copy without changing flags.
0C:3F  02:987E 01187E  ST R7, A                 Copy without changing flags.
0C:40  02:9880 011880  ST DPR, A                Copy without changing flags.
0C:41  02:9882 011882  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0C:42  02:9884 011884  RDRAM RAM.1, [DPR+$01]   Read internal byte into latch.
0C:43  02:9886 011886  LD A, RAM                Copy without changing flags.
0C:44  02:9888 011888  AND A, R8                Logical result in A. Set NZ.
0C:45  02:988A 01188A  ST RAM, A                Copy without changing flags.
0C:46  02:988C 01188C  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0C:47  02:988E 01188E  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
0C:48  02:9890 011890  LD A, DPR                Copy without changing flags.
0C:49  02:9892 011892  ADD A, #$02              Add into A. Set NZCV.
0C:4A  02:9894 011894  ST DPR, A                Copy without changing flags.
0C:4B  02:9896 011896  AND A, #$0F              Logical result in A. Set NZ.
0C:4C  02:9898 011898  SKIP Z=1                 Skip one word on equality.
0C:4D  02:989A 01189A  JMP $52                  Branch within page.
0C:4E  02:989C 01189C  LD A, R7                 Copy without changing flags.
0C:4F  02:989E 01189E  ADD A, R9                Add into A. Set NZCV.
0C:50  02:98A0 0118A0  ST R7, A                 Copy without changing flags.
0C:51  02:98A2 0118A2  ST DPR, A                Copy without changing flags.
0C:52  02:98A4 0118A4  INC MAR                  Advance external address by one byte.
0C:53  02:98A6 0118A6  LD A, MAR                Copy without changing flags.
0C:54  02:98A8 0118A8  CMP A, R5                Test left minus right. Set NZCV.
0C:55  02:98AA 0118AA  SKIP Z=1                 Skip one word on equality.
0C:56  02:98AC 0118AC  JMP $41                  Branch within page.
0C:57  02:98AE 0118AE  LD A, #$00               Copy without changing flags.
0C:58  02:98B0 0118B0  ST MAR, A                Copy without changing flags.
0C:59  02:98B2 0118B2  LD A, R11                Copy without changing flags.
0C:5A  02:98B4 0118B4  AND A, #$08              Logical result in A. Set NZ.
0C:5B  02:98B6 0118B6  LD A, #$00               Copy without changing flags.
0C:5C  02:98B8 0118B8  SKIP Z=1                 Skip one word on equality.
0C:5D  02:98BA 0118BA  LD A, #$10               Copy without changing flags.
0C:5E  02:98BC 0118BC  OR A, R13                Logical result in A. Set NZ.
0C:5F  02:98BE 0118BE  ST R12, A                Copy without changing flags.
0C:60  02:98C0 0118C0  LD A, R12                Copy without changing flags.
0C:61  02:98C2 0118C2  RDRAM RAM.0, [A]         Read internal byte into latch.
0C:62  02:98C4 0118C4  ADD A, #$01              Add into A. Set NZCV.
0C:63  02:98C6 0118C6  RDRAM RAM.1, [A]         Read internal byte into latch.
0C:64  02:98C8 0118C8  ADD A, #$01              Add into A. Set NZCV.
0C:65  02:98CA 0118CA  ST R12, A                Copy without changing flags.
0C:66  02:98CC 0118CC  LD A, RAM                Copy without changing flags.
0C:67  02:98CE 0118CE  AND A, R10               Logical result in A. Set NZ.
0C:68  02:98D0 0118D0  ST R15, A                Copy without changing flags.
0C:69  02:98D2 0118D2  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0C:6A  02:98D4 0118D4  RDRAM RAM.1, [DPR+$01]   Read internal byte into latch.
0C:6B  02:98D6 0118D6  LD A, RAM                Copy without changing flags.
0C:6C  02:98D8 0118D8  AND A, R8                Logical result in A. Set NZ.
0C:6D  02:98DA 0118DA  OR A, R15                Logical result in A. Set NZ.
0C:6E  02:98DC 0118DC  ST RAM, A                Copy without changing flags.
0C:6F  02:98DE 0118DE  WRRAM [DPR+$00], RAM.0   Write internal byte from latch.
0C:70  02:98E0 0118E0  WRRAM [DPR+$01], RAM.1   Write internal byte from latch.
0C:71  02:98E2 0118E2  LD A, DPR                Copy without changing flags.
0C:72  02:98E4 0118E4  ADD A, #$02              Add into A. Set NZCV.
0C:73  02:98E6 0118E6  ST DPR, A                Copy without changing flags.
0C:74  02:98E8 0118E8  AND A, #$0F              Logical result in A. Set NZ.
0C:75  02:98EA 0118EA  SKIP Z=1                 Skip one word on equality.
0C:76  02:98EC 0118EC  JMP $7B                  Branch within page.
0C:77  02:98EE 0118EE  LD A, R7                 Copy without changing flags.
0C:78  02:98F0 0118F0  ADD A, R9                Add into A. Set NZCV.
0C:79  02:98F2 0118F2  ST R7, A                 Copy without changing flags.
0C:7A  02:98F4 0118F4  ST DPR, A                Copy without changing flags.
0C:7B  02:98F6 0118F6  INC MAR                  Advance external address by one byte.
0C:7C  02:98F8 0118F8  LD A, MAR                Copy without changing flags.
0C:7D  02:98FA 0118FA  CMP A, #$08              Test left minus right. Set NZCV.
0C:7E  02:98FC 0118FC  SKIP Z=1                 Skip one word on equality.
0C:7F  02:98FE 0118FE  JMP $60                  Branch within page.
0C:80  02:9900 011900  LD A, R1                 Copy without changing flags.
0C:81  02:9902 011902  ADD A, #$01              Add into A. Set NZCV.
0C:82  02:9904 011904  AND A, #$7F              Logical result in A. Set NZ.
0C:83  02:9906 011906  ST R1, A                 Copy without changing flags.
0C:84  02:9908 011908  LD A, R8                 Copy without changing flags.
0C:85  02:990A 01190A  ROR A, #2                Shift or rotate A. Set NZ.
0C:86  02:990C 01190C  ST R8, A                 Copy without changing flags.
0C:87  02:990E 01190E  LD A, R10                Copy without changing flags.
0C:88  02:9910 011910  ROR A, #2                Shift or rotate A. Set NZ.
0C:89  02:9912 011912  ST R10, A                Copy without changing flags.
0C:8A  02:9914 011914  LD A, R11                Copy without changing flags.
0C:8B  02:9916 011916  ADD A, #$02              Add into A. Set NZCV.
0C:8C  02:9918 011918  ST R11, A                Copy without changing flags.
0C:8D  02:991A 01191A  AND A, #$07              Logical result in A. Set NZ.
0C:8E  02:991C 01191C  SKIP Z=1                 Skip one word on equality.
0C:8F  02:991E 01191E  JMP $93                  Branch within page.
0C:90  02:9920 011920  LD A, R6                 Copy without changing flags.
0C:91  02:9922 011922  ADD A, #$10              Add into A. Set NZCV.
0C:92  02:9924 011924  ST R6, A                 Copy without changing flags.
0C:93  02:9926 011926  LD A, R3                 Copy without changing flags.
0C:94  02:9928 011928  SUB A, #$01              Subtract right from left into A. Set NZCV.
0C:95  02:992A 01192A  ST R3, A                 Copy without changing flags.
0C:96  02:992C 01192C  JMP.C $34                Branch if C is set within page.
0C:97  02:992E 01192E  HALT                     Halt until next request.
```

## Page 0D

```asm
CX4    SNES    File    Instruction              Effect
0D:00  02:9A00 011A00  LD A, R3                 Copy without changing flags.
0D:01  02:9A02 011A02  JSR $97                  Save return and branch within page.
0D:02  02:9A04 011A04  ST R6, A                 Copy without changing flags.
0D:03  02:9A06 011A06  LD A, R11                Copy without changing flags.
0D:04  02:9A08 011A08  ST R7, A                 Copy without changing flags.
0D:05  02:9A0A 011A0A  LD A, R3                 Copy without changing flags.
0D:06  02:9A0C 011A0C  SHR A, #8                Shift or rotate A. Set NZ.
0D:07  02:9A0E 011A0E  JSR $97                  Save return and branch within page.
0D:08  02:9A10 011A10  ST R8, A                 Copy without changing flags.
0D:09  02:9A12 011A12  LD A, R11                Copy without changing flags.
0D:0A  02:9A14 011A14  ST R9, A                 Copy without changing flags.
0D:0B  02:9A16 011A16  LD A, R3                 Copy without changing flags.
0D:0C  02:9A18 011A18  SHR A, #16               Shift or rotate A. Set NZ.
0D:0D  02:9A1A 011A1A  JSR $97                  Save return and branch within page.
0D:0E  02:9A1C 011A1C  LD A, R2                 Copy without changing flags.
0D:0F  02:9A1E 011A1E  SUB A, R4                Subtract right from left into A. Set NZCV.
0D:10  02:9A20 011A20  ST R2, A                 Copy without changing flags.
0D:11  02:9A22 011A22  LD A, R1                 Copy without changing flags.
0D:12  02:9A24 011A24  MUL A, R7                Signed product into MULH:MULL.
0D:13  02:9A26 011A26  NOP                      No register change.
0D:14  02:9A28 011A28  LD A, MULL               Copy without changing flags.
0D:15  02:9A2A 011A2A  SHR A, #16               Shift or rotate A. Set NZ.
0D:16  02:9A2C 011A2C  ST R14, A                Copy without changing flags.
0D:17  02:9A2E 011A2E  LD A, MULH               Copy without changing flags.
0D:18  02:9A30 011A30  ADD A<<8, R14            Add into A. Set NZCV.
0D:19  02:9A32 011A32  ST R14, A                Copy without changing flags.
0D:1A  02:9A34 011A34  LD A, R2                 Copy without changing flags.
0D:1B  02:9A36 011A36  MUL A, R6                Signed product into MULH:MULL.
0D:1C  02:9A38 011A38  NOP                      No register change.
0D:1D  02:9A3A 011A3A  LD A, MULL               Copy without changing flags.
0D:1E  02:9A3C 011A3C  SHR A, #16               Shift or rotate A. Set NZ.
0D:1F  02:9A3E 011A3E  ST R15, A                Copy without changing flags.
0D:20  02:9A40 011A40  LD A, MULH               Copy without changing flags.
0D:21  02:9A42 011A42  ADD A<<8, R15            Add into A. Set NZCV.
0D:22  02:9A44 011A44  ADD A, R14               Add into A. Set NZCV.
0D:23  02:9A46 011A46  ST R13, A                Copy without changing flags.
0D:24  02:9A48 011A48  LD A, R1                 Copy without changing flags.
0D:25  02:9A4A 011A4A  MUL A, R6                Signed product into MULH:MULL.
0D:26  02:9A4C 011A4C  NOP                      No register change.
0D:27  02:9A4E 011A4E  LD A, MULL               Copy without changing flags.
0D:28  02:9A50 011A50  SHR A, #16               Shift or rotate A. Set NZ.
0D:29  02:9A52 011A52  ST R14, A                Copy without changing flags.
0D:2A  02:9A54 011A54  LD A, MULH               Copy without changing flags.
0D:2B  02:9A56 011A56  ADD A<<8, R14            Add into A. Set NZCV.
0D:2C  02:9A58 011A58  ST R14, A                Copy without changing flags.
0D:2D  02:9A5A 011A5A  LD A, R2                 Copy without changing flags.
0D:2E  02:9A5C 011A5C  MUL A, R7                Signed product into MULH:MULL.
0D:2F  02:9A5E 011A5E  NOP                      No register change.
0D:30  02:9A60 011A60  LD A, MULL               Copy without changing flags.
0D:31  02:9A62 011A62  SHR A, #16               Shift or rotate A. Set NZ.
0D:32  02:9A64 011A64  ST R15, A                Copy without changing flags.
0D:33  02:9A66 011A66  LD A, MULH               Copy without changing flags.
0D:34  02:9A68 011A68  ADD A<<8, R15            Add into A. Set NZCV.
0D:35  02:9A6A 011A6A  SUB A, R14               Subtract right from left into A. Set NZCV.
0D:36  02:9A6C 011A6C  ST R2, A                 Copy without changing flags.
0D:37  02:9A6E 011A6E  LD A, R13                Copy without changing flags.
0D:38  02:9A70 011A70  ST R1, A                 Copy without changing flags.
0D:39  02:9A72 011A72  LD A, R0                 Copy without changing flags.
0D:3A  02:9A74 011A74  MUL A, R9                Signed product into MULH:MULL.
0D:3B  02:9A76 011A76  NOP                      No register change.
0D:3C  02:9A78 011A78  LD A, MULL               Copy without changing flags.
0D:3D  02:9A7A 011A7A  SHR A, #16               Shift or rotate A. Set NZ.
0D:3E  02:9A7C 011A7C  ST R14, A                Copy without changing flags.
0D:3F  02:9A7E 011A7E  LD A, MULH               Copy without changing flags.
0D:40  02:9A80 011A80  ADD A<<8, R14            Add into A. Set NZCV.
0D:41  02:9A82 011A82  ST R14, A                Copy without changing flags.
0D:42  02:9A84 011A84  LD A, R2                 Copy without changing flags.
0D:43  02:9A86 011A86  MUL A, R8                Signed product into MULH:MULL.
0D:44  02:9A88 011A88  NOP                      No register change.
0D:45  02:9A8A 011A8A  LD A, MULL               Copy without changing flags.
0D:46  02:9A8C 011A8C  SHR A, #16               Shift or rotate A. Set NZ.
0D:47  02:9A8E 011A8E  ST R15, A                Copy without changing flags.
0D:48  02:9A90 011A90  LD A, MULH               Copy without changing flags.
0D:49  02:9A92 011A92  ADD A<<8, R15            Add into A. Set NZCV.
0D:4A  02:9A94 011A94  SUBR A, R14              Subtract left from right into A. Set NZCV.
0D:4B  02:9A96 011A96  ST R13, A                Copy without changing flags.
0D:4C  02:9A98 011A98  LD A, R0                 Copy without changing flags.
0D:4D  02:9A9A 011A9A  MUL A, R8                Signed product into MULH:MULL.
0D:4E  02:9A9C 011A9C  NOP                      No register change.
0D:4F  02:9A9E 011A9E  LD A, MULL               Copy without changing flags.
0D:50  02:9AA0 011AA0  SHR A, #16               Shift or rotate A. Set NZ.
0D:51  02:9AA2 011AA2  ST R14, A                Copy without changing flags.
0D:52  02:9AA4 011AA4  LD A, MULH               Copy without changing flags.
0D:53  02:9AA6 011AA6  ADD A<<8, R14            Add into A. Set NZCV.
0D:54  02:9AA8 011AA8  ST R14, A                Copy without changing flags.
0D:55  02:9AAA 011AAA  LD A, R2                 Copy without changing flags.
0D:56  02:9AAC 011AAC  MUL A, R9                Signed product into MULH:MULL.
0D:57  02:9AAE 011AAE  NOP                      No register change.
0D:58  02:9AB0 011AB0  LD A, MULL               Copy without changing flags.
0D:59  02:9AB2 011AB2  SHR A, #16               Shift or rotate A. Set NZ.
0D:5A  02:9AB4 011AB4  ST R15, A                Copy without changing flags.
0D:5B  02:9AB6 011AB6  LD A, MULH               Copy without changing flags.
0D:5C  02:9AB8 011AB8  ADD A<<8, R15            Add into A. Set NZCV.
0D:5D  02:9ABA 011ABA  ADD A, R14               Add into A. Set NZCV.
0D:5E  02:9ABC 011ABC  ST R2, A                 Copy without changing flags.
0D:5F  02:9ABE 011ABE  LD A, R13                Copy without changing flags.
0D:60  02:9AC0 011AC0  ST R0, A                 Copy without changing flags.
0D:61  02:9AC2 011AC2  LD A, R0                 Copy without changing flags.
0D:62  02:9AC4 011AC4  MUL A, R11               Signed product into MULH:MULL.
0D:63  02:9AC6 011AC6  NOP                      No register change.
0D:64  02:9AC8 011AC8  LD A, MULL               Copy without changing flags.
0D:65  02:9ACA 011ACA  SHR A, #16               Shift or rotate A. Set NZ.
0D:66  02:9ACC 011ACC  ST R14, A                Copy without changing flags.
0D:67  02:9ACE 011ACE  LD A, MULH               Copy without changing flags.
0D:68  02:9AD0 011AD0  ADD A<<8, R14            Add into A. Set NZCV.
0D:69  02:9AD2 011AD2  ST R14, A                Copy without changing flags.
0D:6A  02:9AD4 011AD4  LD A, R1                 Copy without changing flags.
0D:6B  02:9AD6 011AD6  MUL A, R10               Signed product into MULH:MULL.
0D:6C  02:9AD8 011AD8  NOP                      No register change.
0D:6D  02:9ADA 011ADA  LD A, MULL               Copy without changing flags.
0D:6E  02:9ADC 011ADC  SHR A, #16               Shift or rotate A. Set NZ.
0D:6F  02:9ADE 011ADE  ST R15, A                Copy without changing flags.
0D:70  02:9AE0 011AE0  LD A, MULH               Copy without changing flags.
0D:71  02:9AE2 011AE2  ADD A<<8, R15            Add into A. Set NZCV.
0D:72  02:9AE4 011AE4  ADD A, R14               Add into A. Set NZCV.
0D:73  02:9AE6 011AE6  ST R13, A                Copy without changing flags.
0D:74  02:9AE8 011AE8  LD A, R0                 Copy without changing flags.
0D:75  02:9AEA 011AEA  MUL A, R10               Signed product into MULH:MULL.
0D:76  02:9AEC 011AEC  NOP                      No register change.
0D:77  02:9AEE 011AEE  LD A, MULL               Copy without changing flags.
0D:78  02:9AF0 011AF0  SHR A, #16               Shift or rotate A. Set NZ.
0D:79  02:9AF2 011AF2  ST R14, A                Copy without changing flags.
0D:7A  02:9AF4 011AF4  LD A, MULH               Copy without changing flags.
0D:7B  02:9AF6 011AF6  ADD A<<8, R14            Add into A. Set NZCV.
0D:7C  02:9AF8 011AF8  ST R14, A                Copy without changing flags.
0D:7D  02:9AFA 011AFA  LD A, R1                 Copy without changing flags.
0D:7E  02:9AFC 011AFC  MUL A, R11               Signed product into MULH:MULL.
0D:7F  02:9AFE 011AFE  NOP                      No register change.
0D:80  02:9B00 011B00  LD A, MULL               Copy without changing flags.
0D:81  02:9B02 011B02  SHR A, #16               Shift or rotate A. Set NZ.
0D:82  02:9B04 011B04  ST R15, A                Copy without changing flags.
0D:83  02:9B06 011B06  LD A, MULH               Copy without changing flags.
0D:84  02:9B08 011B08  ADD A<<8, R15            Add into A. Set NZCV.
0D:85  02:9B0A 011B0A  SUB A, R14               Subtract right from left into A. Set NZCV.
0D:86  02:9B0C 011B0C  ST R1, A                 Copy without changing flags.
0D:87  02:9B0E 011B0E  LD A, R13                Copy without changing flags.
0D:88  02:9B10 011B10  ST R0, A                 Copy without changing flags.
0D:89  02:9B12 011B12  LD A, R2                 Copy without changing flags.
0D:8A  02:9B14 011B14  ADD A, R4                Add into A. Set NZCV.
0D:8B  02:9B16 011B16  ST R2, A                 Copy without changing flags.
0D:8C  02:9B18 011B18  LD A, R0                 Copy without changing flags.
0D:8D  02:9B1A 011B1A  MUL A, R5                Signed product into MULH:MULL.
0D:8E  02:9B1C 011B1C  NOP                      No register change.
0D:8F  02:9B1E 011B1E  LD A, MULH               Copy without changing flags.
0D:90  02:9B20 011B20  ST R0, A                 Copy without changing flags.
0D:91  02:9B22 011B22  LD A, R1                 Copy without changing flags.
0D:92  02:9B24 011B24  MUL A, R5                Signed product into MULH:MULL.
0D:93  02:9B26 011B26  NOP                      No register change.
0D:94  02:9B28 011B28  LD A, MULH               Copy without changing flags.
0D:95  02:9B2A 011B2A  ST R1, A                 Copy without changing flags.
0D:96  02:9B2C 011B2C  RTS                      Restore page and PC from stack.
0D:97  02:9B2E 011B2E  AND A, #$FF              Logical result in A. Set NZ.
0D:98  02:9B30 011B30  SHL A, #2                Shift or rotate A. Set NZ.
0D:99  02:9B32 011B32  ST R15, A                Copy without changing flags.
0D:9A  02:9B34 011B34  AND A, #$7F              Logical result in A. Set NZ.
0D:9B  02:9B36 011B36  ST RAM, A                Copy without changing flags.
0D:9C  02:9B38 011B38  LD A, R15                Copy without changing flags.
0D:9D  02:9B3A 011B3A  AND A, #$80              Logical result in A. Set NZ.
0D:9E  02:9B3C 011B3C  JMP.Z $A3                Branch if Z is set within page.
0D:9F  02:9B3E 011B3E  LD A, RAM                Copy without changing flags.
0D:A0  02:9B40 011B40  SUBR A, #$80             Subtract left from right into A. Set NZCV.
0D:A1  02:9B42 011B42  ST RAM, A                Copy without changing flags.
0D:A2  02:9B44 011B44  JMP $A4                  Branch within page.
0D:A3  02:9B46 011B46  LD A, RAM                Copy without changing flags.
0D:A4  02:9B48 011B48  CMP A, #$80              Test left minus right. Set NZCV.
0D:A5  02:9B4A 011B4A  JMP.Z $B5                Branch if Z is set within page.
0D:A6  02:9B4C 011B4C  LD A, #$02               Copy without changing flags.
0D:A7  02:9B4E 011B4E  ADD A<<8, #$00           Add into A. Set NZCV.
0D:A8  02:9B50 011B50  OR A, RAM                Logical result in A. Set NZ.
0D:A9  02:9B52 011B52  RDROM A                  Select a 24-bit data ROM word.
0D:AA  02:9B54 011B54  LD A, ROM                Copy without changing flags.
0D:AB  02:9B56 011B56  SHR A, #8                Shift or rotate A. Set NZ.
0D:AC  02:9B58 011B58  ST R10, A                Copy without changing flags.
0D:AD  02:9B5A 011B5A  LD A, #$03               Copy without changing flags.
0D:AE  02:9B5C 011B5C  ADD A<<8, #$80           Add into A. Set NZCV.
0D:AF  02:9B5E 011B5E  OR A, RAM                Logical result in A. Set NZ.
0D:B0  02:9B60 011B60  RDROM A                  Select a 24-bit data ROM word.
0D:B1  02:9B62 011B62  LD A, ROM                Copy without changing flags.
0D:B2  02:9B64 011B64  SHR A, #8                Shift or rotate A. Set NZ.
0D:B3  02:9B66 011B66  ST R11, A                Copy without changing flags.
0D:B4  02:9B68 011B68  JMP $BA                  Branch within page.
0D:B5  02:9B6A 011B6A  LD A, K$FFFFFF           Copy without changing flags.
0D:B6  02:9B6C 011B6C  SHR A, #8                Shift or rotate A. Set NZ.
0D:B7  02:9B6E 011B6E  ST R10, A                Copy without changing flags.
0D:B8  02:9B70 011B70  LD A, #$00               Copy without changing flags.
0D:B9  02:9B72 011B72  ST R11, A                Copy without changing flags.
0D:BA  02:9B74 011B74  LD A, R15                Copy without changing flags.
0D:BB  02:9B76 011B76  SHL A, #15               Shift or rotate A. Set NZ.
0D:BC  02:9B78 011B78  SKIP N=1                 Skip one word on equality.
0D:BD  02:9B7A 011B7A  JMP $C2                  Branch within page.
0D:BE  02:9B7C 011B7C  LD A, R10                Copy without changing flags.
0D:BF  02:9B7E 011B7E  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0D:C0  02:9B80 011B80  ADD A, #$01              Add into A. Set NZCV.
0D:C1  02:9B82 011B82  ST R10, A                Copy without changing flags.
0D:C2  02:9B84 011B84  LD A, R15                Copy without changing flags.
0D:C3  02:9B86 011B86  SHR A, #7                Shift or rotate A. Set NZ.
0D:C4  02:9B88 011B88  ADD A, #$01              Add into A. Set NZCV.
0D:C5  02:9B8A 011B8A  AND A, #$03              Logical result in A. Set NZ.
0D:C6  02:9B8C 011B8C  CMP A, #$02              Test left minus right. Set NZCV.
0D:C7  02:9B8E 011B8E  SKIP C=1                 Skip one word on equality.
0D:C8  02:9B90 011B90  JMP $CD                  Branch within page.
0D:C9  02:9B92 011B92  LD A, R11                Copy without changing flags.
0D:CA  02:9B94 011B94  XOR A, K$FFFFFF          Logical result in A. Set NZ.
0D:CB  02:9B96 011B96  ADD A, #$01              Add into A. Set NZCV.
0D:CC  02:9B98 011B98  ST R11, A                Copy without changing flags.
0D:CD  02:9B9A 011B9A  LD A, R10                Copy without changing flags.
0D:CE  02:9B9C 011B9C  RTS                      Restore page and PC from stack.
```

## Page 0E

```asm
CX4    SNES    File    Instruction              Effect
0E:00  02:9C00 011C00  LD A, #$00               Copy without changing flags.
0E:01  02:9C02 011C02  ST R0, A                 Copy without changing flags.
0E:02  02:9C04 011C04  NOP                      No register change.
0E:03  02:9C06 011C06  HALT                     Halt until next request.
0E:04  02:9C08 011C08  LD A, #$01               Copy without changing flags.
0E:05  02:9C0A 011C0A  ST R0, A                 Copy without changing flags.
0E:06  02:9C0C 011C0C  NOP                      No register change.
0E:07  02:9C0E 011C0E  HALT                     Halt until next request.
0E:08  02:9C10 011C10  LD A, #$02               Copy without changing flags.
0E:09  02:9C12 011C12  ST R0, A                 Copy without changing flags.
0E:0A  02:9C14 011C14  NOP                      No register change.
0E:0B  02:9C16 011C16  HALT                     Halt until next request.
0E:0C  02:9C18 011C18  LD A, #$03               Copy without changing flags.
0E:0D  02:9C1A 011C1A  ST R0, A                 Copy without changing flags.
0E:0E  02:9C1C 011C1C  NOP                      No register change.
0E:0F  02:9C1E 011C1E  HALT                     Halt until next request.
0E:10  02:9C20 011C20  LD A, #$04               Copy without changing flags.
0E:11  02:9C22 011C22  ST R0, A                 Copy without changing flags.
0E:12  02:9C24 011C24  NOP                      No register change.
0E:13  02:9C26 011C26  HALT                     Halt until next request.
0E:14  02:9C28 011C28  LD A, #$05               Copy without changing flags.
0E:15  02:9C2A 011C2A  ST R0, A                 Copy without changing flags.
0E:16  02:9C2C 011C2C  NOP                      No register change.
0E:17  02:9C2E 011C2E  HALT                     Halt until next request.
0E:18  02:9C30 011C30  LD A, #$06               Copy without changing flags.
0E:19  02:9C32 011C32  ST R0, A                 Copy without changing flags.
0E:1A  02:9C34 011C34  NOP                      No register change.
0E:1B  02:9C36 011C36  HALT                     Halt until next request.
0E:1C  02:9C38 011C38  LD A, #$07               Copy without changing flags.
0E:1D  02:9C3A 011C3A  ST R0, A                 Copy without changing flags.
0E:1E  02:9C3C 011C3C  NOP                      No register change.
0E:1F  02:9C3E 011C3E  HALT                     Halt until next request.
0E:20  02:9C40 011C40  LD A, #$08               Copy without changing flags.
0E:21  02:9C42 011C42  ST R0, A                 Copy without changing flags.
0E:22  02:9C44 011C44  NOP                      No register change.
0E:23  02:9C46 011C46  HALT                     Halt until next request.
0E:24  02:9C48 011C48  LD A, #$09               Copy without changing flags.
0E:25  02:9C4A 011C4A  ST R0, A                 Copy without changing flags.
0E:26  02:9C4C 011C4C  NOP                      No register change.
0E:27  02:9C4E 011C4E  HALT                     Halt until next request.
0E:28  02:9C50 011C50  LD A, #$0A               Copy without changing flags.
0E:29  02:9C52 011C52  ST R0, A                 Copy without changing flags.
0E:2A  02:9C54 011C54  NOP                      No register change.
0E:2B  02:9C56 011C56  HALT                     Halt until next request.
0E:2C  02:9C58 011C58  LD A, #$0B               Copy without changing flags.
0E:2D  02:9C5A 011C5A  ST R0, A                 Copy without changing flags.
0E:2E  02:9C5C 011C5C  NOP                      No register change.
0E:2F  02:9C5E 011C5E  HALT                     Halt until next request.
0E:30  02:9C60 011C60  LD A, #$0C               Copy without changing flags.
0E:31  02:9C62 011C62  ST R0, A                 Copy without changing flags.
0E:32  02:9C64 011C64  NOP                      No register change.
0E:33  02:9C66 011C66  HALT                     Halt until next request.
0E:34  02:9C68 011C68  LD A, #$0D               Copy without changing flags.
0E:35  02:9C6A 011C6A  ST R0, A                 Copy without changing flags.
0E:36  02:9C6C 011C6C  NOP                      No register change.
0E:37  02:9C6E 011C6E  HALT                     Halt until next request.
0E:38  02:9C70 011C70  LD A, #$0E               Copy without changing flags.
0E:39  02:9C72 011C72  ST R0, A                 Copy without changing flags.
0E:3A  02:9C74 011C74  NOP                      No register change.
0E:3B  02:9C76 011C76  HALT                     Halt until next request.
0E:3C  02:9C78 011C78  LD A, #$0F               Copy without changing flags.
0E:3D  02:9C7A 011C7A  ST R0, A                 Copy without changing flags.
0E:3E  02:9C7C 011C7C  NOP                      No register change.
0E:3F  02:9C7E 011C7E  HALT                     Halt until next request.
0E:40  02:9C80 011C80  LD A, #$00               Copy without changing flags.
0E:41  02:9C82 011C82  ST R0, A                 Copy without changing flags.
0E:42  02:9C84 011C84  ST DPR, A                Copy without changing flags.
0E:43  02:9C86 011C86  ST RAM, A                Copy without changing flags.
0E:44  02:9C88 011C88  LD A, #$08               Copy without changing flags.
0E:45  02:9C8A 011C8A  ADD A<<8, #$00           Add into A. Set NZCV.
0E:46  02:9C8C 011C8C  ST R2, A                 Copy without changing flags.
0E:47  02:9C8E 011C8E  RDRAM RAM.0, [DPR+$00]   Read internal byte into latch.
0E:48  02:9C90 011C90  LD A, RAM                Copy without changing flags.
0E:49  02:9C92 011C92  ADD A, R0                Add into A. Set NZCV.
0E:4A  02:9C94 011C94  ST R0, A                 Copy without changing flags.
0E:4B  02:9C96 011C96  LD A, DPR                Copy without changing flags.
0E:4C  02:9C98 011C98  ADD A, #$01              Add into A. Set NZCV.
0E:4D  02:9C9A 011C9A  ST DPR, A                Copy without changing flags.
0E:4E  02:9C9C 011C9C  LD A, R2                 Copy without changing flags.
0E:4F  02:9C9E 011C9E  SUB A, #$01              Subtract right from left into A. Set NZCV.
0E:50  02:9CA0 011CA0  ST R2, A                 Copy without changing flags.
0E:51  02:9CA2 011CA2  SKIP Z=1                 Skip one word on equality.
0E:52  02:9CA4 011CA4  JMP $47                  Branch within page.
0E:53  02:9CA6 011CA6  HALT                     Halt until next request.
0E:54  02:9CA8 011CA8  LD A, R0                 Copy without changing flags.
0E:55  02:9CAA 011CAA  MUL A, R0                Signed product into MULH:MULL.
0E:56  02:9CAC 011CAC  NOP                      No register change.
0E:57  02:9CAE 011CAE  LD A, MULL               Copy without changing flags.
0E:58  02:9CB0 011CB0  ST R1, A                 Copy without changing flags.
0E:59  02:9CB2 011CB2  LD A, MULH               Copy without changing flags.
0E:5A  02:9CB4 011CB4  ST R2, A                 Copy without changing flags.
0E:5B  02:9CB6 011CB6  HALT                     Halt until next request.
0E:5C  02:9CB8 011CB8  LD A, #$00               Copy without changing flags.
0E:5D  02:9CBA 011CBA  ST R0, A                 Copy without changing flags.
0E:5E  02:9CBC 011CBC  LD A, K$000000           Copy without changing flags.
0E:5F  02:9CBE 011CBE  JSR $7F                  Save return and branch within page.
0E:60  02:9CC0 011CC0  LD A, K$FFFFFF           Copy without changing flags.
0E:61  02:9CC2 011CC2  JSR $7F                  Save return and branch within page.
0E:62  02:9CC4 011CC4  LD A, K$00FF00           Copy without changing flags.
0E:63  02:9CC6 011CC6  JSR $7F                  Save return and branch within page.
0E:64  02:9CC8 011CC8  LD A, K$FF0000           Copy without changing flags.
0E:65  02:9CCA 011CCA  JSR $7F                  Save return and branch within page.
0E:66  02:9CCC 011CCC  LD A, K$00FFFF           Copy without changing flags.
0E:67  02:9CCE 011CCE  JSR $7F                  Save return and branch within page.
0E:68  02:9CD0 011CD0  LD A, K$FFFF00           Copy without changing flags.
0E:69  02:9CD2 011CD2  JSR $7F                  Save return and branch within page.
0E:6A  02:9CD4 011CD4  LD A, K$800000           Copy without changing flags.
0E:6B  02:9CD6 011CD6  JSR $7F                  Save return and branch within page.
0E:6C  02:9CD8 011CD8  LD A, K$7FFFFF           Copy without changing flags.
0E:6D  02:9CDA 011CDA  JSR $7F                  Save return and branch within page.
0E:6E  02:9CDC 011CDC  LD A, K$008000           Copy without changing flags.
0E:6F  02:9CDE 011CDE  JSR $7F                  Save return and branch within page.
0E:70  02:9CE0 011CE0  LD A, K$007FFF           Copy without changing flags.
0E:71  02:9CE2 011CE2  JSR $7F                  Save return and branch within page.
0E:72  02:9CE4 011CE4  LD A, K$FF7FFF           Copy without changing flags.
0E:73  02:9CE6 011CE6  JSR $7F                  Save return and branch within page.
0E:74  02:9CE8 011CE8  LD A, K$FFFF7F           Copy without changing flags.
0E:75  02:9CEA 011CEA  JSR $7F                  Save return and branch within page.
0E:76  02:9CEC 011CEC  LD A, K$010000           Copy without changing flags.
0E:77  02:9CEE 011CEE  JSR $7F                  Save return and branch within page.
0E:78  02:9CF0 011CF0  LD A, K$FEFFFF           Copy without changing flags.
0E:79  02:9CF2 011CF2  JSR $7F                  Save return and branch within page.
0E:7A  02:9CF4 011CF4  LD A, K$000100           Copy without changing flags.
0E:7B  02:9CF6 011CF6  JSR $7F                  Save return and branch within page.
0E:7C  02:9CF8 011CF8  LD A, K$00FEFF           Copy without changing flags.
0E:7D  02:9CFA 011CFA  JSR $7F                  Save return and branch within page.
0E:7E  02:9CFC 011CFC  HALT                     Halt until next request.
0E:7F  02:9CFE 011CFE  ST RAM, A                Copy without changing flags.
0E:80  02:9D00 011D00  LD A, R0                 Copy without changing flags.
0E:81  02:9D02 011D02  WRRAM [A], RAM.0         Write internal byte from latch.
0E:82  02:9D04 011D04  ADD A, #$01              Add into A. Set NZCV.
0E:83  02:9D06 011D06  WRRAM [A], RAM.1         Write internal byte from latch.
0E:84  02:9D08 011D08  ADD A, #$01              Add into A. Set NZCV.
0E:85  02:9D0A 011D0A  WRRAM [A], RAM.2         Write internal byte from latch.
0E:86  02:9D0C 011D0C  ADD A, #$01              Add into A. Set NZCV.
0E:87  02:9D0E 011D0E  ST R0, A                 Copy without changing flags.
0E:88  02:9D10 011D10  RTS                      Restore page and PC from stack.
0E:89  02:9D12 011D12  LD A, #$00               Copy without changing flags.
0E:8A  02:9D14 011D14  ST R0, A                 Copy without changing flags.
0E:8B  02:9D16 011D16  LD A, #$03               Copy without changing flags.
0E:8C  02:9D18 011D18  ADD A<<8, #$FF           Add into A. Set NZCV.
0E:8D  02:9D1A 011D1A  ST R1, A                 Copy without changing flags.
0E:8E  02:9D1C 011D1C  LD A, R1                 Copy without changing flags.
0E:8F  02:9D1E 011D1E  RDROM A                  Select a 24-bit data ROM word.
0E:90  02:9D20 011D20  LD A, ROM                Copy without changing flags.
0E:91  02:9D22 011D22  AND A, #$FF              Logical result in A. Set NZ.
0E:92  02:9D24 011D24  ADD A, R0                Add into A. Set NZCV.
0E:93  02:9D26 011D26  ST R0, A                 Copy without changing flags.
0E:94  02:9D28 011D28  LD A, ROM                Copy without changing flags.
0E:95  02:9D2A 011D2A  SHR A, #8                Shift or rotate A. Set NZ.
0E:96  02:9D2C 011D2C  AND A, #$FF              Logical result in A. Set NZ.
0E:97  02:9D2E 011D2E  ADD A, R0                Add into A. Set NZCV.
0E:98  02:9D30 011D30  ST R0, A                 Copy without changing flags.
0E:99  02:9D32 011D32  LD A, ROM                Copy without changing flags.
0E:9A  02:9D34 011D34  SHR A, #16               Shift or rotate A. Set NZ.
0E:9B  02:9D36 011D36  AND A, #$FF              Logical result in A. Set NZ.
0E:9C  02:9D38 011D38  ADD A, R0                Add into A. Set NZCV.
0E:9D  02:9D3A 011D3A  ST R0, A                 Copy without changing flags.
0E:9E  02:9D3C 011D3C  LD A, R1                 Copy without changing flags.
0E:9F  02:9D3E 011D3E  SUB A, #$01              Subtract right from left into A. Set NZCV.
0E:A0  02:9D40 011D40  ST R1, A                 Copy without changing flags.
0E:A1  02:9D42 011D42  SKIP N=1                 Skip one word on equality.
0E:A2  02:9D44 011D44  JMP $8E                  Branch within page.
0E:A3  02:9D46 011D46  HALT                     Halt until next request.
```
