# X3 — Two palette snapshots and different refill bounds for Vile and Doppler

$02:DFF7 (headerless file offset $015FF7). The same long call saves 112 and 32 palette words in bank $7F before the two bosses initialize their targets to $7FFF. The helper does not touch D, the targets or the completion mask. PHP, REP and PLP restore P including the incoming widths, and PHB and PLB restore DBR after MVN. The full accumulator ends at $FFFF. Before PLP, X=$04C0 and Y=$CD00. The byte-index callers therefore observe A=$FF with hidden B=$FF, X=$C0 and Y=0. Later both restore the first target from $7F:CB60 but rebuild the second from live $00:0480. Vile skips word zero when whitening that live row. Doppler includes it.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM mirror in bank $00 | $0320 | 224 | First live range. The forward copy includes $03FF. | `02:DFFB`, `02:E004` |
| WRAM mirror in bank $00 | $0480 | 64 | Second live range. Also the later source for the second target before whitening. | `02:E007`, `02:E010`, `05:AFA4`, `13:DAFF`, `05:AFAF`, `13:DB0A` |
| WRAM bank $7F | $CB60 | 224 | First saved range. Later used to refill the first target. | `02:DFFE`, `02:E004`, `05:AF98`, `13:DAF3` |
| WRAM bank $7F | $CCC0 | 64 | Second saved range. A later reader is not established in either of the two refill paths. | `02:E00A`, `02:E010` |
| WRAM bank $7F | $C960 | 224 | First target range used by $02:E016 with X=$0020. | `05:AF3C`, `13:DA8C`, `05:AF98`, `13:DAF3` |
| WRAM bank $7F | $CAC0 | 64 | Second target range used by $02:E016 with X=$0180. | `05:AF47`, `13:DA97`, `05:AFA4`, `13:DAFF` |
| Low WRAM | $1F57 | 1 | Two completion bits reset by the callers. The snapshot alone does not advance either channel. | `05:AF51`, `13:DAA1` |
| Low WRAM | $00A1 | 1 | Set after rebuilding the live palette range. | `05:AFBA`, `13:DB15` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:AF31` | `F7 DF 02` | encoded | `02:DFF7` | `05:AF30` | Save the current colors for Vile Mk-II. |
| `13:DA81` | `F7 DF 02` | encoded | `02:DFF7` | `13:DA80` | Save the current colors for Dr. Doppler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:DFF7

Save two disjoint intervals. MVN uses A+1 bytes, increments X and Y, and sets DBR to the destination bank.

```asm
; Source    M   X   Instruction       Interpretation
02:DFF7   8   8   PHP               ; Save the original flags and width bits.
02:DFF8   8   8   REP #$30          ; Use 16-bit A, X and Y for both moves.
02:DFFA  16  16   PHB               ; The destination bank must not escape this helper.
02:DFFB  16  16   LDX #$0320        ; First source is low WRAM at $00:0320.
02:DFFE  16  16   LDY #$CB60        ; First backup begins at $7F:CB60.
02:E001  16  16   LDA #$00DF        ; $DF + 1 bytes, 112 words.
02:E004  16  16   MVN $00,$7F       ; Copy through $00:03FF to $7F:CC3F. DBR becomes $7F.
02:E007  16  16   LDX #$0480        ; Skip the live middle $80 bytes.
02:E00A  16  16   LDY #$CCC0        ; Leave the same gap in the backup.
02:E00D  16  16   LDA #$003F        ; $3F + 1 bytes, 32 words.
02:E010  16  16   MVN $00,$7F       ; Copy through $00:04BF to $7F:CCFF. The explicit source bank is still zero.
02:E013  16  16   PLB               ; Restore DBR.
02:E014  16  16   PLP               ; Restore P. Setting the X flag clears both high index bytes.
```

### 02:E015

Return with the original widths shown for both callers.

```asm
; Source    M   X   Instruction       Interpretation
02:E015   8   8   RTL               ; No success or progress flag is produced.
```

### 05:AF30

Vile Mk-II builds the same two targets with descending word stores.

```asm
; Source    M   X   Instruction       Interpretation
05:AF30   8   8   JSL $02DFF7       ; Save before touching either target.
05:AF34   8   8   REP #$30
05:AF36  16  16   LDX #$00DE        ; Offset $DE is the last word in the larger set.
05:AF39  16  16   LDA #$7FFF
05:AF3C  16  16   STA $7FC960,X     ; Write $7FFF to the first target row.
05:AF40  16  16   DEX
05:AF41  16  16   DEX
05:AF42  16  16   BPL $05:AF3C      ; BPL includes the word at offset zero.
05:AF44  16  16   LDX #$003E        ; Start the smaller row at offset $3E.
05:AF47  16  16   STA $7FCAC0,X     ; Write $7FFF to the second target row.
05:AF4B  16  16   DEX
05:AF4C  16  16   DEX
05:AF4D  16  16   BPL $05:AF47      ; Include the first word here too.
05:AF4F  16  16   SEP #$20          ; Narrow only A for Vile.
05:AF51   8  16   STZ $1F57         ; Clear both completion bits in the caller.
05:AF54   8  16   BRA $05:AF7B      ; Join the caller-specific update path.
```

### 13:DA80

Dr. Doppler builds the same two targets with descending word stores.

```asm
; Source    M   X   Instruction       Interpretation
13:DA80   8   8   JSL $02DFF7       ; Save before touching either target.
13:DA84   8   8   REP #$30
13:DA86  16  16   LDX #$00DE        ; Offset $DE is the last word in the larger set.
13:DA89  16  16   LDA #$7FFF
13:DA8C  16  16   STA $7FC960,X     ; Write $7FFF to the first target row.
13:DA90  16  16   DEX
13:DA91  16  16   DEX
13:DA92  16  16   BPL $13:DA8C      ; BPL includes the word at offset zero.
13:DA94  16  16   LDX #$003E        ; Start the smaller row at offset $3E.
13:DA97  16  16   STA $7FCAC0,X     ; Write $7FFF to the second target row.
13:DA9B  16  16   DEX
13:DA9C  16  16   DEX
13:DA9D  16  16   BPL $13:DA97      ; Include the first word here too.
13:DA9F  16  16   SEP #$30          ; Narrow both register groups for Doppler.
13:DAA1   8   8   STZ $1F57         ; Clear both completion bits in the caller.
13:DAA4   8   8   BRA $13:DACC      ; Join the caller-specific update path.
```

### 05:AF8C

Vile Mk-II after the phase-four transfer wait. The two source banks differ.

```asm
; Source    M   X   Instruction       Interpretation
05:AF8C   8   8   REP #$30          ; Use word counts and offsets again.
05:AF8E  16  16   PHB
05:AF8F  16  16   LDX #$CB60        ; The first backup is read here.
05:AF92  16  16   LDY #$C960
05:AF95  16  16   LDA #$00DF
05:AF98  16  16   MVN $7F,$7F       ; Restore the first target row from $7F:CB60.
05:AF9B  16  16   LDX #$0480        ; Live low WRAM is the second source.
05:AF9E  16  16   LDY #$CAC0
05:AFA1  16  16   LDA #$003F
05:AFA4  16  16   MVN $00,$7F       ; Copy $00:0480 to $7F:CAC0. The second backup at $7F:CCC0 is not the source.
05:AFA7  16  16   PLB               ; Restore DBR before accessing $0480,X.
05:AFA8  16  16   SEP #$10          ; Keep A wide but narrow X and Y.
05:AFAA  16   8   LDX #$3E
05:AFAC  16   8   LDA #$7FFF
05:AFAF  16   8   STA $0480,X       ; Descending word stores from $04BE.
05:AFB2  16   8   DEX
05:AFB3  16   8   DEX
05:AFB4  16   8   BNE $05:AFAF      ; BNE stops at X=0. This leaves $0480..0481 unchanged after 31 stores.
05:AFB6  16   8   SEP #$20          ; Narrow A for the update flag.
05:AFB8   8   8   LDA #$01
05:AFBA   8   8   STA $00A1         ; Request palette upload.
```

### 13:DAE7

Dr. Doppler after the phase-four transfer wait. The two source banks differ.

```asm
; Source    M   X   Instruction       Interpretation
13:DAE7   8   8   REP #$30          ; Use word counts and offsets again.
13:DAE9  16  16   PHB
13:DAEA  16  16   LDX #$CB60        ; The first backup is read here.
13:DAED  16  16   LDY #$C960
13:DAF0  16  16   LDA #$00DF
13:DAF3  16  16   MVN $7F,$7F       ; Restore the first target row from $7F:CB60.
13:DAF6  16  16   LDX #$0480        ; Live low WRAM is the second source.
13:DAF9  16  16   LDY #$CAC0
13:DAFC  16  16   LDA #$003F
13:DAFF  16  16   MVN $00,$7F       ; Copy $00:0480 to $7F:CAC0. The second backup at $7F:CCC0 is not the source.
13:DB02  16  16   PLB               ; Restore DBR before accessing $0480,X.
13:DB03  16  16   SEP #$10          ; Keep A wide but narrow X and Y.
13:DB05  16   8   LDX #$3E
13:DB07  16   8   LDA #$7FFF
13:DB0A  16   8   STA $0480,X       ; Descending word stores from $04BE.
13:DB0D  16   8   DEX
13:DB0E  16   8   DEX
13:DB0F  16   8   BPL $13:DB0A      ; BPL includes X=0. This writes $0480..0481 in store 32.
13:DB11  16   8   SEP #$20          ; Narrow A for the update flag.
13:DB13   8   8   LDA #$01
13:DB15   8   8   STA $00A1         ; Request palette upload.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-63.md`
- `docs/parity/native-code/x3/x3-actor-48.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/bosses/X3.md`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`

## Open questions

- Regression boundary. Give the backup and live $0480 rows distinct sentinels after the first call. Both second targets must use the live row. With a first word other than $7FFF, Vile preserves that word and Doppler overwrites it. Check the gap and both bytes outside each range.
- See the existing $02:E016 service and the actor notes for the equality test, $09CB modulo eight and separate resource wait. XSharp VileMkII uses a per-sprite 1 − Timer / 256 white blend during Wreck. VileMkIIControl times the two phases independently of these rows. Dr. Doppler is recorded as absent in docs/bosses/X3.md. The exact visible consequence of preserving word zero needs a capture, including the palette loaded before the refill.
