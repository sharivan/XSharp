; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01B915_M8X8: LDX $01          ; A6 01 @ file $00B915
L_01B917_M8X8: JMP ($B91A,X)    ; 7C 1A B9 @ file $00B917
L_01B926_M8X8: LDA #$02         ; A9 02 @ file $00B926
L_01B928_M8X8: STA $01          ; 85 01 @ file $00B928
L_01B92A_M8X8: INC $0A55        ; EE 55 0A @ file $00B92A
L_01B92D_M8X8: LDA #$FF         ; A9 FF @ file $00B92D
L_01B92F_M8X8: STA $10          ; 85 10 @ file $00B92F
L_01B931_M8X8: STA $27          ; 85 27 @ file $00B931
L_01B933_M8X8: STZ $18          ; 64 18 @ file $00B933
L_01B935_M8X8: STZ $12          ; 64 12 @ file $00B935
L_01B937_M8X8: INC $30          ; E6 30 @ file $00B937
L_01B939_M8X8: LDA $09E9        ; AD E9 09 @ file $00B939
L_01B93C_M8X8: AND #$70         ; 29 70 @ file $00B93C
L_01B93E_M8X8: ORA #$06         ; 09 06 @ file $00B93E
L_01B940_M8X8: STA $11          ; 85 11 @ file $00B940
L_01B942_M8X8: LDA #$1D         ; A9 1D @ file $00B942
L_01B944_M8X8: STA $31          ; 85 31 @ file $00B944
L_01B946_M8X8: LDA #$E3         ; A9 E3 @ file $00B946
L_01B948_M8X8: STA $32          ; 85 32 @ file $00B948
L_01B94A_M8X8: LDA #$0F         ; A9 0F @ file $00B94A
L_01B94C_M8X8: STA $16          ; 85 16 @ file $00B94C
L_01B94E_M8X8: LDA #$04         ; A9 04 @ file $00B94E
L_01B950_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00B950
L_01B954_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00B954
L_01B958_M8X8: STZ $1F          ; 64 1F @ file $00B958
L_01B95A_M8X8: LDA #$C0         ; A9 C0 @ file $00B95A
L_01B95C_M8X8: STA $1E          ; 85 1E @ file $00B95C
L_01B95E_M8X8: REP #$20         ; C2 20 @ file $00B95E
L_01B960_M16X8: LDA #$012C       ; A9 2C 01 @ file $00B960
L_01B963_M16X8: STA $37          ; 85 37 @ file $00B963
L_01B965_M16X8: STZ $1A          ; 64 1A @ file $00B965
L_01B967_M16X8: STZ $1C          ; 64 1C @ file $00B967
L_01B969_M16X8: SEP #$20         ; E2 20 @ file $00B969
L_01B96B_M8X8: RTL              ; 6B @ file $00B96B
L_01B96C_M8X8: LDX $02          ; A6 02 @ file $00B96C
L_01B96E_M8X8: JMP ($B971,X)    ; 7C 71 B9 @ file $00B96E
L_01B983_M8X8: LDA $09DA        ; AD DA 09 @ file $00B983
L_01B986_M8X8: CMP #$6E         ; C9 6E @ file $00B986
L_01B988_M8X8: BEQ $01B991      ; F0 07 @ file $00B988
L_01B98A_M8X8: LDA #$0A         ; A9 0A @ file $00B98A
L_01B98C_M8X8: STA $01          ; 85 01 @ file $00B98C
L_01B98E_M8X8: STZ $02          ; 64 02 @ file $00B98E
L_01B990_M8X8: RTL              ; 6B @ file $00B990
L_01B991_M8X8: LDA $09E7        ; AD E7 09 @ file $00B991
L_01B994_M8X8: BIT #$40         ; 89 40 @ file $00B994
L_01B996_M8X8: BEQ $01B9A4      ; F0 0C @ file $00B996
L_01B998_M8X8: INC $02          ; E6 02 @ file $00B998
L_01B99A_M8X8: INC $02          ; E6 02 @ file $00B99A
L_01B99C_M8X8: JSL $018C7C      ; 22 7C 8C 01 @ file $00B99C
L_01B9A0_M8X8: LDA #$01         ; A9 01 @ file $00B9A0
L_01B9A2_M8X8: STA $0E          ; 85 0E @ file $00B9A2
L_01B9A4_M8X8: RTL              ; 6B @ file $00B9A4
L_01B9A5_M8X8: JSL $02D7C2      ; 22 C2 D7 02 @ file $00B9A5
L_01B9A9_M8X8: LDA $0E          ; A5 0E @ file $00B9A9
L_01B9AB_M8X8: BEQ $01B9B9      ; F0 0C @ file $00B9AB
L_01B9AD_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00B9AD
L_01B9B1_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00B9B1
L_01B9B5_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00B9B5
L_01B9B9_M8X8: INC $02          ; E6 02 @ file $00B9B9
L_01B9BB_M8X8: INC $02          ; E6 02 @ file $00B9BB
L_01B9BD_M8X8: STZ $30          ; 64 30 @ file $00B9BD
L_01B9BF_M8X8: RTL              ; 6B @ file $00B9BF
L_01B9C0_M8X8: REP #$20         ; C2 20 @ file $00B9C0
L_01B9C2_M16X8: DEC $37          ; C6 37 @ file $00B9C2
L_01B9C4_M16X8: BNE $01B9D8      ; D0 12 @ file $00B9C4
L_01B9C6_M16X8: JSR $BA58        ; 20 58 BA @ file $00B9C6
L_01B9C9_M16X8: BCC $01B9CF      ; 90 04 @ file $00B9C9
L_01B9CB_M16X8: INC $37          ; E6 37 @ file $00B9CB
L_01B9CD_M16X8: BRA $01B9D8      ; 80 09 @ file $00B9CD
L_01B9CF_M16X8: SEP #$20         ; E2 20 @ file $00B9CF
L_01B9D1_M8X8: LDA #$08         ; A9 08 @ file $00B9D1
L_01B9D3_M8X8: TRB $1FFF        ; 1C FF 1F @ file $00B9D3
L_01B9D6_M8X8: BRA $01B98A      ; 80 B2 @ file $00B9D6
L_01B9D8_M16X8: SEP #$20         ; E2 20 @ file $00B9D8
L_01B9DA_M8X8: LDA #$01         ; A9 01 @ file $00B9DA
L_01B9DC_M8X8: STA $0002        ; 8D 02 00 @ file $00B9DC
L_01B9DF_M8X8: JSR $A5AB        ; 20 AB A5 @ file $00B9DF
L_01B9E2_M8X8: JSR $A5BE        ; 20 BE A5 @ file $00B9E2
L_01B9E5_M8X8: JSR $A628        ; 20 28 A6 @ file $00B9E5
L_01B9E8_M8X8: SEP #$20         ; E2 20 @ file $00B9E8
L_01B9EA_M8X8: LDA $39          ; A5 39 @ file $00B9EA
L_01B9EC_M8X8: INC A            ; 1A @ file $00B9EC
L_01B9ED_M8X8: STA $39          ; 85 39 @ file $00B9ED
L_01B9EF_M8X8: AND #$03         ; 29 03 @ file $00B9EF
L_01B9F1_M8X8: BNE $01BA55      ; D0 62 @ file $00B9F1
L_01B9F3_M8X8: JSL $02D859      ; 22 59 D8 02 @ file $00B9F3
L_01B9F7_M8X8: BNE $01BA55      ; D0 5C @ file $00B9F7
L_01B9F9_M8X8: LDA #$88         ; A9 88 @ file $00B9F9
L_01B9FB_M8X8: STA $0000,X      ; 9D 00 00 @ file $00B9FB
L_01B9FE_M8X8: LDA #$10         ; A9 10 @ file $00B9FE
L_01BA00_M8X8: STA $000A,X      ; 9D 0A 00 @ file $00BA00
L_01BA03_M8X8: LDA $11          ; A5 11 @ file $00BA03
L_01BA05_M8X8: STA $0011,X      ; 9D 11 00 @ file $00BA05
L_01BA08_M8X8: STZ $0018,X      ; 9E 18 00 @ file $00BA08
L_01BA0B_M8X8: PHX              ; DA @ file $00BA0B
L_01BA0C_M8X8: JSL $04BE35      ; 22 35 BE 04 @ file $00BA0C
L_01BA10_M8X8: PLX              ; FA @ file $00BA10
L_01BA11_M8X8: AND #$03         ; 29 03 @ file $00BA11
L_01BA13_M8X8: CLC              ; 18 @ file $00BA13
L_01BA14_M8X8: ADC #$03         ; 69 03 @ file $00BA14
L_01BA16_M8X8: STA $000B,X      ; 9D 0B 00 @ file $00BA16
L_01BA19_M8X8: LDA #$1C         ; A9 1C @ file $00BA19
L_01BA1B_M8X8: STA $0002,X      ; 9D 02 00 @ file $00BA1B
L_01BA1E_M8X8: REP #$20         ; C2 20 @ file $00BA1E
L_01BA20_M16X8: JSL $04BE35      ; 22 35 BE 04 @ file $00BA20
L_01BA24_M16X8: AND #$007F       ; 29 7F 00 @ file $00BA24
L_01BA27_M16X8: CLC              ; 18 @ file $00BA27
L_01BA28_M16X8: ADC $1E5D        ; 6D 5D 1E @ file $00BA28
L_01BA2B_M16X8: STA $0000        ; 8D 00 00 @ file $00BA2B
L_01BA2E_M16X8: LDA $39          ; A5 39 @ file $00BA2E
L_01BA30_M16X8: AND #$0004       ; 29 04 00 @ file $00BA30
L_01BA33_M16X8: BEQ $01BA38      ; F0 03 @ file $00BA33
L_01BA35_M16X8: LDA #$0080       ; A9 80 00 @ file $00BA35
L_01BA38_M16X8: CLC              ; 18 @ file $00BA38
L_01BA39_M16X8: ADC $0000        ; 6D 00 00 @ file $00BA39
L_01BA3C_M16X8: STA $0005,X      ; 9D 05 00 @ file $00BA3C
L_01BA3F_M16X8: LDA $1E60        ; AD 60 1E @ file $00BA3F
L_01BA42_M16X8: CLC              ; 18 @ file $00BA42
L_01BA43_M16X8: ADC #$00E0       ; 69 E0 00 @ file $00BA43
L_01BA46_M16X8: STA $0008,X      ; 9D 08 00 @ file $00BA46
L_01BA49_M16X8: STZ $001A,X      ; 9E 1A 00 @ file $00BA49
L_01BA4C_M16X8: LDA #$1000       ; A9 00 10 @ file $00BA4C
L_01BA4F_M16X8: STA $001C,X      ; 9D 1C 00 @ file $00BA4F
L_01BA52_M16X8: STZ $001E,X      ; 9E 1E 00 @ file $00BA52
L_01BA55_M16X8: SEP #$20         ; E2 20 @ file $00BA55
L_01BA55_M8X8: SEP #$20         ; E2 20 @ file $00BA55
L_01BA57_M8X8: RTL              ; 6B @ file $00BA57
L_01BABE_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00BABE
L_01BAC1_M8X8: DEC $0A55        ; CE 55 0A @ file $00BAC1
L_01BAC4_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00BAC4
L_02D636_M8X8: REP #$20         ; C2 20 @ file $015636
L_02D638_M16X8: SEC              ; 38 @ file $015638
L_02D639_M16X8: LDA $05          ; A5 05 @ file $015639
L_02D63B_M16X8: SBC $1E5D        ; ED 5D 1E @ file $01563B
L_02D63E_M16X8: CLC              ; 18 @ file $01563E
L_02D63F_M16X8: ADC #$0020       ; 69 20 00 @ file $01563F
L_02D642_M16X8: CMP #$0140       ; C9 40 01 @ file $015642
L_02D645_M16X8: BCS $02D656      ; B0 0F @ file $015645
L_02D647_M16X8: SEC              ; 38 @ file $015647
L_02D648_M16X8: LDA $08          ; A5 08 @ file $015648
L_02D64A_M16X8: SBC $1E60        ; ED 60 1E @ file $01564A
L_02D64D_M16X8: CLC              ; 18 @ file $01564D
L_02D64E_M16X8: ADC #$0020       ; 69 20 00 @ file $01564E
L_02D651_M16X8: CMP #$0120       ; C9 20 01 @ file $015651
L_02D654_M16X8: BCC $02D65B      ; 90 05 @ file $015654
L_02D656_M16X8: SEP #$20         ; E2 20 @ file $015656
L_02D658_M8X8: STZ $0E          ; 64 0E @ file $015658
L_02D65A_M8X8: RTL              ; 6B @ file $01565A
L_02D65B_M16X8: SEP #$20         ; E2 20 @ file $01565B
L_02D65D_M8X8: LDA #$81         ; A9 81 @ file $01565D
L_02D65F_M8X8: STA $0E          ; 85 0E @ file $01565F
L_02D661_M8X8: SEP #$30         ; E2 30 @ file $015661
L_02D663_M8X8: LDX $12          ; A6 12 @ file $015663
L_02D665_M8X8: BPL $02D669      ; 10 02 @ file $015665
L_02D667_M8X8: LDX #$0A         ; A2 0A @ file $015667
L_02D669_M8X8: JMP ($D66C,X)    ; 7C 6C D6 @ file $015669
L_02D933_M8X8: REP #$20         ; C2 20 @ file $015933
L_02D935_M16X8: STZ $00          ; 64 00 @ file $015935
L_02D937_M16X8: STZ $02          ; 64 02 @ file $015937
L_02D939_M16X8: STZ $0E          ; 64 0E @ file $015939
L_02D93B_M16X8: STZ $2C          ; 64 2C @ file $01593B
L_02D93D_M16X8: SEP #$20         ; E2 20 @ file $01593D
L_02D93F_M8X8: RTL              ; 6B @ file $01593F
