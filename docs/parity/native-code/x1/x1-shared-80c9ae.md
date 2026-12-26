# X1 — Pause display snapshot, window overrides and four actor view bytes

X1 USA v1.0, $80:C9AE at headerless file offset $0049AE. The opening path stores eight control bytes and four actor view bytes in the pause record. It substitutes menu settings, writes six hardware registers and clears just the four view bytes. The inverse at $80:CA31 uses the live register shadows for those six ports before restoring the twelve saved bytes. Changing a shadow while paused can therefore change the return write without changing the retained snapshot.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C0 | 2 | Layer masks. Restored after stage resources. | `80:C9AE`, `80:CA57` |
| D = $1EC8 | +$0C | 2 | Layer masks backup. | `80:C9B1`, `80:CA55` |
| Low WRAM | $00C9 | 2 | Color math controls. Restored after stage resources. | `80:C9B8`, `80:CA61` |
| D = $1EC8 | +$14 | 2 | Color math controls backup. | `80:C9BB`, `80:CA5F` |
| Low WRAM | $00CB | 3 | Fixed color components. Restored after stage resources. | `80:C9C2`, `80:CA6B` |
| D = $1EC8 | +$16 | 3 | Fixed color components backup. | `80:C9C5`, `80:CA69` |
| Low WRAM | $0BA1 | 1 | Display selector. Restored after stage resources. | `80:C9D1`, `80:CA7A` |
| D = $1EC8 | +$19 | 1 | Display selector backup. | `80:C9D4`, `80:CA78` |
| Low WRAM | $0BB6 | 1 | Player view state at record +$0E. | `80:CA0C`, `80:CA24`, `80:CA80` |
| D = $1EC8 | +$13 | 1 | Player view backup. Absolute access on both paths. | `80:CA0F`, `80:CA7D` |
| Low WRAM | $0C46 | 1 | First armor view state at record +$0E. | `80:CA12`, `80:CA27`, `80:CA86` |
| D = $1EC8 | +$1A | 1 | First armor view backup. Absolute access on both paths. | `80:CA15`, `80:CA83` |
| Low WRAM | $0C66 | 1 | Second armor view state at record +$0E. | `80:CA18`, `80:CA2A`, `80:CA8C` |
| D = $1EC8 | +$1B | 1 | Second armor view backup. Absolute access on both paths. | `80:CA1B`, `80:CA89` |
| Low WRAM | $0C86 | 1 | Third armor view state at record +$0E. | `80:CA1E`, `80:CA2D`, `80:CA92` |
| D = $1EC8 | +$1C | 1 | Third armor view backup. Absolute access on both paths. | `80:CA21`, `80:CA8F` |
| Low WRAM | $00C6 | 3 | Current window selector shadows. | `80:CA31`, `80:CA37`, `80:CA3D` |
| Low WRAM | $00CE | 3 | Current main and sub window masks followed by BGMODE. | `80:CA43`, `80:CA49`, `80:CA4F` |
| PPU register | $2105 | 1 | BGMODE. | `80:C9E0`, `80:CA52` |
| PPU register | $2123 | 3 | Window selectors. | `80:C9F7`, `80:C9FA`, `80:C9FF`, `80:CA34`, `80:CA3A`, `80:CA40` |
| PPU register | $212E | 2 | Window masks. | `80:C9F1`, `80:C9F4`, `80:CA46`, `80:CA4C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C485` | `6E C9` | `80` | `80:C96E` | `80:C484` | HDMA save. |
| `80:C488` | `AE C9` | `80` | `80:C9AE` | `80:C487` | Apply overrides. |
| `80:C498` | `90 C5` | `80` | `80:C590` | `80:C497` | Stage menu resources. |
| `80:C562` | `17 C6` | `80` | `80:C617` | `80:C561` | Restore stage resources. |
| `80:C570` | `9B C9` | `80` | `80:C99B` | `80:C56F` | HDMA restore. |
| `80:C573` | `31 CA` | `80` | `80:CA31` | `80:C572` | Undo overrides. |
| `80:C576` | `3E CE` | `80` | `80:CE3E` | `80:C575` | Commit selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C482

Open under D = $1EC8 and DBR $86. The earlier word path in x1-pause-open has saved the camera and reset scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:C482  16  16   SEP #$30          ; Normalize both register groups to bytes.
80:C484   8   8   JSR $C96E         ; First back up seven HDMA records.
80:C487   8   8   JSR $C9AE         ; Now save display state.
80:C48A   8   8   LDA #$04
80:C48C   8   8   STA $1F11
80:C48F   8   8   STA $1F12         ; Use phase four for both HUD preparation paths.
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10
80:C497   8   8   JSR $C590         ; The resource load can suspend after the overrides.
```

### 80:C561

Close. Earlier stage-resource restoration and later selection commit bound this call.

```asm
; Source    M   X   Instruction       Interpretation
80:C561   8   8   JSR $C617         ; Restore stage resources before the snapshot.
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80
80:C568   8   8   STA $1F24
80:C56B   8   8   STZ $01           ; Clear local phase and nested step only.
80:C56D   8   8   STZ $02
80:C56F   8   8   JSR $C99B         ; Restore the seven HDMA records.
80:C572   8   8   JSR $CA31         ; Now undo the display overrides.
80:C575   8   8   JSR $CE3E         ; Apply the selection afterward.
```

### 80:C9AE

M8 required. D = $1EC8, DBR $86. X and Y unused. No conditional path.

```asm
; Source    M   X   Instruction       Interpretation
80:C9AE   8   8   LDA $00C0
80:C9B1   8   8   STA $0C           ; Main screen mask to local +$0C.
80:C9B3   8   8   LDA $00C1
80:C9B6   8   8   STA $0D           ; Sub screen mask follows.
80:C9B8   8   8   LDA $00C9
80:C9BB   8   8   STA $14           ; Color math control pair to +$14 and +$15.
80:C9BD   8   8   LDA $00CA
80:C9C0   8   8   STA $15
80:C9C2   8   8   LDA $00CB
80:C9C5   8   8   STA $16           ; Three fixed color components to +$16..18.
80:C9C7   8   8   LDA $00CC
80:C9CA   8   8   STA $17
80:C9CC   8   8   LDA $00CD
80:C9CF   8   8   STA $18
80:C9D1   8   8   LDA $0BA1
80:C9D4   8   8   STA $19           ; NMI display selector to +$19.
```

### 80:C9D6

Menu overrides. Window controls are direct writes without editing the shadows that will feed the return path.

```asm
; Source    M   X   Instruction       Interpretation
80:C9D6   8   8   LDA #$13
80:C9D8   8   8   STA $00C0         ; Main screen mask $13.
80:C9DB   8   8   STZ $00C1         ; Sub screen mask zero.
80:C9DE   8   8   LDA #$09
80:C9E0   8   8   STA $2105         ; BGMODE $09.
80:C9E3   8   8   LDA #$08
80:C9E5   8   8   STA $00CB
80:C9E8   8   8   STA $00CC
80:C9EB   8   8   STA $00CD         ; All three color components become eight.
80:C9EE   8   8   STZ $0BA1         ; Choose display selector zero.
80:C9F1   8   8   STZ $212E         ; Clear both window layer masks.
80:C9F4   8   8   STZ $212F
80:C9F7   8   8   STZ $2123         ; Clear both background window selectors.
80:C9FA   8   8   STZ $2124
80:C9FD   8   8   LDA #$20
80:C9FF   8   8   STA $2125         ; OBJ and color window selector $20.
80:CA02   8   8   LDA #$20
80:CA04   8   8   STA $00C9
80:CA07   8   8   LDA #$81
80:CA09   8   8   STA $00CA         ; Color math pair $20, $81.
```

### 80:CA0C

The four actor backups are absolute stores, still within the pause record.

```asm
; Source    M   X   Instruction       Interpretation
80:CA0C   8   8   LDA $0BB6
80:CA0F   8   8   STA $1EDB         ; Player +$0E to pause +$13.
80:CA12   8   8   LDA $0C46
80:CA15   8   8   STA $1EE2         ; First armor +$0E to pause +$1A.
80:CA18   8   8   LDA $0C66
80:CA1B   8   8   STA $1EE3         ; Second to +$1B.
80:CA1E   8   8   LDA $0C86
80:CA21   8   8   STA $1EE4         ; Third to +$1C.
80:CA24   8   8   STZ $0BB6         ; Clear just the four view bytes. Actor status bytes and pose pointers survive.
80:CA27   8   8   STZ $0C46
80:CA2A   8   8   STZ $0C66
80:CA2D   8   8   STZ $0C86
80:CA30   8   8   RTS               ; A low and N/Z reflect the previous $0C86. STZ did not change those flags. X, Y, C, V, D, DBR and widths unchanged.
```

### 80:CA31

Inverse at file offset $004A31. The register prefix in x1-shared-80891b is included here to separate live and saved sources.

```asm
; Source    M   X   Instruction       Interpretation
80:CA31   8   8   LDA $00C6         ; Read the current $C6..$C8 shadows for the three window selectors.
80:CA34   8   8   STA $2123
80:CA37   8   8   LDA $00C7
80:CA3A   8   8   STA $2124
80:CA3D   8   8   LDA $00C8
80:CA40   8   8   STA $2125
80:CA43   8   8   LDA $00CE         ; Read $CE and $CF for the two window masks.
80:CA46   8   8   STA $212E
80:CA49   8   8   LDA $00CF
80:CA4C   8   8   STA $212F
80:CA4F   8   8   LDA $00D0         ; BGMODE comes from $D0.
80:CA52   8   8   STA $2105         ; All six register writes precede any snapshot restoration.
```

### 80:CA55

Restore the saved bytes. Same M8, D and DBR constraints as the opening path.

```asm
; Source    M   X   Instruction       Interpretation
80:CA55   8   8   LDA $0C
80:CA57   8   8   STA $00C0         ; Restore the layer pair.
80:CA5A   8   8   LDA $0D
80:CA5C   8   8   STA $00C1
80:CA5F   8   8   LDA $14
80:CA61   8   8   STA $00C9         ; Restore the color controls.
80:CA64   8   8   LDA $15
80:CA66   8   8   STA $00CA
80:CA69   8   8   LDA $16
80:CA6B   8   8   STA $00CB         ; Restore the first of the three fixed color components.
80:CA6E   8   8   LDA $17
80:CA70   8   8   STA $00CC
80:CA73   8   8   LDA $18
80:CA75   8   8   STA $00CD
80:CA78   8   8   LDA $19
80:CA7A   8   8   STA $0BA1         ; Restore the selector for later NMI dispatch.
80:CA7D   8   8   LDA $1EDB
80:CA80   8   8   STA $0BB6         ; Return the player view byte.
80:CA83   8   8   LDA $1EE2
80:CA86   8   8   STA $0C46         ; Restore each of the three armor view bytes.
80:CA89   8   8   LDA $1EE3
80:CA8C   8   8   STA $0C66
80:CA8F   8   8   LDA $1EE4
80:CA92   8   8   STA $0C86         ; Last view byte, completing the older listing.
80:CA95   8   8   RTS               ; A low and N/Z from the saved third armor byte. C/V unchanged. None of the twelve backups are cleared.
```

## Sources

- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-shared-80c8db.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `docs/native-pause-menus.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. Seed all twelve controls and view bytes with distinct sentinels. Change the six live shadows between calls. Only the PPU writes should use those new values. Check that even an inactive armor slot has its +$0E saved and restored, leaving its status unchanged.
- BaseEngine.OpenNativePauseMenu initializes a NativePauseMenuVideo state from an initial view and brightness. CaptureNativePauseMenuSnapshot keeps that video state and controller data. The native split between stored actor view bytes and live register shadows needs an explicit comparison when restoring a suspended menu.
- The X1 pause record uses $1EC8. The X3 dispatcher uses $1ED8 and X2 uses even cursor offsets, so these X1 storage offsets are not portable without further tracing. Test the actual display after the NMI pass to determine which actors are visible.
