; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01BE58_M8X8: LDX $01          ; A6 01 @ file $00BE58
L_01BE5A_M8X8: JMP ($BE5D,X)    ; 7C 5D BE @ file $00BE5A
L_01BE69_M8X8: LDA #$02         ; A9 02 @ file $00BE69
L_01BE6B_M8X8: STA $01          ; 85 01 @ file $00BE6B
L_01BE6D_M8X8: LDA #$FF         ; A9 FF @ file $00BE6D
L_01BE6F_M8X8: STA $10          ; 85 10 @ file $00BE6F
L_01BE71_M8X8: STA $27          ; 85 27 @ file $00BE71
L_01BE73_M8X8: STZ $18          ; 64 18 @ file $00BE73
L_01BE75_M8X8: STZ $12          ; 64 12 @ file $00BE75
L_01BE77_M8X8: STZ $30          ; 64 30 @ file $00BE77
L_01BE79_M8X8: STZ $38          ; 64 38 @ file $00BE79
L_01BE7B_M8X8: STZ $39          ; 64 39 @ file $00BE7B
L_01BE7D_M8X8: LDA #$13         ; A9 13 @ file $00BE7D
L_01BE7F_M8X8: STA $16          ; 85 16 @ file $00BE7F
L_01BE81_M8X8: STZ $3A          ; 64 3A @ file $00BE81
L_01BE83_M8X8: STZ $3B          ; 64 3B @ file $00BE83
L_01BE85_M8X8: STZ $37          ; 64 37 @ file $00BE85
L_01BE87_M8X8: JSR $BF62        ; 20 62 BF @ file $00BE87
L_01BE8A_M8X8: JSR $BFC4        ; 20 C4 BF @ file $00BE8A
L_01BE8D_M8X8: LDA $09E9        ; AD E9 09 @ file $00BE8D
L_01BE90_M8X8: AND #$70         ; 29 70 @ file $00BE90
L_01BE92_M8X8: ORA #$06         ; 09 06 @ file $00BE92
L_01BE94_M8X8: STA $11          ; 85 11 @ file $00BE94
L_01BE96_M8X8: INC $0A55        ; EE 55 0A @ file $00BE96
L_01BE99_M8X8: INC $1F35        ; EE 35 1F @ file $00BE99
L_01BE9C_M8X8: LDA #$44         ; A9 44 @ file $00BE9C
L_01BE9E_M8X8: JSL $01802B      ; 22 2B 80 01 @ file $00BE9E
L_01BEA2_M8X8: LDA #$EE         ; A9 EE @ file $00BEA2
L_01BEA4_M8X8: STA $20          ; 85 20 @ file $00BEA4
L_01BEA6_M8X8: LDA #$BA         ; A9 BA @ file $00BEA6
L_01BEA8_M8X8: STA $21          ; 85 21 @ file $00BEA8
L_01BEAA_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BEAA
L_01BEAE_M8X8: STZ $30          ; 64 30 @ file $00BEAE
L_01BEB0_M8X8: LDA #$02         ; A9 02 @ file $00BEB0
L_01BEB2_M8X8: STA $01          ; 85 01 @ file $00BEB2
L_01BEB4_M8X8: JSL $01AF4A      ; 22 4A AF 01 @ file $00BEB4
L_01BEB8_M8X8: BCS $01BEEE      ; B0 34 @ file $00BEB8
L_01BEBA_M8X8: INC $37          ; E6 37 @ file $00BEBA
L_01BEBC_M8X8: LDA $37          ; A5 37 @ file $00BEBC
L_01BEBE_M8X8: AND #$3F         ; 29 3F @ file $00BEBE
L_01BEC0_M8X8: BNE $01BEC8      ; D0 06 @ file $00BEC0
L_01BEC2_M8X8: LDA #$04         ; A9 04 @ file $00BEC2
L_01BEC4_M8X8: JSL $04A556      ; 22 56 A5 04 @ file $00BEC4
L_01BEC8_M8X8: REP #$20         ; C2 20 @ file $00BEC8
L_01BECA_M16X8: LDA $0A09        ; AD 09 0A @ file $00BECA
L_01BECD_M16X8: CMP #$CE45       ; C9 45 CE @ file $00BECD
L_01BED0_M16X8: SEP #$20         ; E2 20 @ file $00BED0
L_01BED2_M8X8: BNE $01BEEE      ; D0 1A @ file $00BED2
L_01BED4_M8X8: LDA $09EF        ; AD EF 09 @ file $00BED4
L_01BED7_M8X8: AND #$7F         ; 29 7F @ file $00BED7
L_01BED9_M8X8: CMP #$2D         ; C9 2D @ file $00BED9
L_01BEDB_M8X8: BEQ $01BEE1      ; F0 04 @ file $00BEDB
L_01BEDD_M8X8: CMP #$2E         ; C9 2E @ file $00BEDD
L_01BEDF_M8X8: BNE $01BEE9      ; D0 08 @ file $00BEDF
L_01BEE1_M8X8: SEC              ; 38 @ file $00BEE1
L_01BEE2_M8X8: SBC #$05         ; E9 05 @ file $00BEE2
L_01BEE4_M8X8: ORA #$80         ; 09 80 @ file $00BEE4
L_01BEE6_M8X8: STA $09EF        ; 8D EF 09 @ file $00BEE6
L_01BEE9_M8X8: JSR $BF62        ; 20 62 BF @ file $00BEE9
L_01BEEC_M8X8: BCC $01BEF3      ; 90 05 @ file $00BEEC
L_01BEEE_M8X8: LDA #$0A         ; A9 0A @ file $00BEEE
L_01BEF0_M8X8: STA $01          ; 85 01 @ file $00BEF0
L_01BEF2_M8X8: RTL              ; 6B @ file $00BEF2
L_01BEF3_M8X8: LDA #$10         ; A9 10 @ file $00BEF3
L_01BEF5_M8X8: STA $0A28        ; 8D 28 0A @ file $00BEF5
L_01BEF8_M8X8: JSR $BFC4        ; 20 C4 BF @ file $00BEF8
L_01BEFB_M8X8: JSR $C030        ; 20 30 C0 @ file $00BEFB
L_01BEFE_M8X8: SEP #$10         ; E2 10 @ file $00BEFE
L_01BF00_M8X8: LDA $37          ; A5 37 @ file $00BF00
L_01BF02_M8X8: AND #$01         ; 29 01 @ file $00BF02
L_01BF04_M8X8: BNE $01BF15      ; D0 0F @ file $00BF04
L_01BF06_M8X8: LDA $3A          ; A5 3A @ file $00BF06
L_01BF08_M8X8: INC $3A          ; E6 3A @ file $00BF08
L_01BF0A_M8X8: AND #$03         ; 29 03 @ file $00BF0A
L_01BF0C_M8X8: CLC              ; 18 @ file $00BF0C
L_01BF0D_M8X8: ADC #$29         ; 69 29 @ file $00BF0D
L_01BF0F_M8X8: ASL A            ; 0A @ file $00BF0F
L_01BF10_M8X8: TAY              ; A8 @ file $00BF10
L_01BF11_M8X8: JSL $00872F      ; 22 2F 87 00 @ file $00BF11
L_01BF15_M8X8: SEP #$20         ; E2 20 @ file $00BF15
L_01BF17_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BF17
L_01BF1B_M8X8: LDA $02          ; A5 02 @ file $00BF1B
L_01BF1D_M8X8: BNE $01BF3B      ; D0 1C @ file $00BF1D
L_01BF1F_M8X8: INC $02          ; E6 02 @ file $00BF1F
L_01BF21_M8X8: REP #$20         ; C2 20 @ file $00BF21
L_01BF23_M16X8: LDA #$0300       ; A9 00 03 @ file $00BF23
L_01BF26_M16X8: STA $1C          ; 85 1C @ file $00BF26
L_01BF28_M16X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00BF28
L_01BF2C_M16X8: STA $1A          ; 85 1A @ file $00BF2C
L_01BF2E_M16X8: LDA #$0040       ; A9 40 00 @ file $00BF2E
L_01BF31_M16X8: STA $1E          ; 85 1E @ file $00BF31
L_01BF33_M16X8: SEP #$20         ; E2 20 @ file $00BF33
L_01BF35_M8X8: LDA #$0E         ; A9 0E @ file $00BF35
L_01BF37_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00BF37
L_01BF3B_M8X8: LDA $0E          ; A5 0E @ file $00BF3B
L_01BF3D_M8X8: BNE $01BF46      ; D0 07 @ file $00BF3D
L_01BF3F_M8X8: LDA #$0A         ; A9 0A @ file $00BF3F
L_01BF41_M8X8: STA $01          ; 85 01 @ file $00BF41
L_01BF43_M8X8: STZ $02          ; 64 02 @ file $00BF43
L_01BF45_M8X8: RTL              ; 6B @ file $00BF45
L_01BF46_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00BF46
L_01BF4A_M8X8: JSL $02D6F8      ; 22 F8 D6 02 @ file $00BF4A
L_01BF4E_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BF4E
L_01BF52_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00BF52
L_01BF55_M8X8: DEC $0A55        ; CE 55 0A @ file $00BF55
L_01BF58_M8X8: DEC $0A9C        ; CE 9C 0A @ file $00BF58
L_01BF5B_M8X8: DEC $1F35        ; CE 35 1F @ file $00BF5B
L_01BF5E_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00BF5E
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
