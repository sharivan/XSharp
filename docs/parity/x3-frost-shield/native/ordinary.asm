; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01A672_M8X8: LDX $01          ; A6 01 @ file $00A672
L_01A674_M8X8: JMP ($A677,X)    ; 7C 77 A6 @ file $00A674
L_01A683_M8X8: LDA #$02         ; A9 02 @ file $00A683
L_01A685_M8X8: STA $01          ; 85 01 @ file $00A685
L_01A687_M8X8: LDA #$FF         ; A9 FF @ file $00A687
L_01A689_M8X8: STA $10          ; 85 10 @ file $00A689
L_01A68B_M8X8: STZ $18          ; 64 18 @ file $00A68B
L_01A68D_M8X8: LDA #$04         ; A9 04 @ file $00A68D
L_01A68F_M8X8: STA $30          ; 85 30 @ file $00A68F
L_01A691_M8X8: STZ $12          ; 64 12 @ file $00A691
L_01A693_M8X8: LDA #$FF         ; A9 FF @ file $00A693
L_01A695_M8X8: STA $38          ; 85 38 @ file $00A695
L_01A697_M8X8: LDA $09E9        ; AD E9 09 @ file $00A697
L_01A69A_M8X8: AND #$70         ; 29 70 @ file $00A69A
L_01A69C_M8X8: ORA #$06         ; 09 06 @ file $00A69C
L_01A69E_M8X8: STA $11          ; 85 11 @ file $00A69E
L_01A6A0_M8X8: JSL $018B99      ; 22 99 8B 01 @ file $00A6A0
L_01A6A4_M8X8: LDA #$F0         ; A9 F0 @ file $00A6A4
L_01A6A6_M8X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00A6A6
L_01A6AA_M8X8: STA $1F          ; 85 1F @ file $00A6AA
L_01A6AC_M8X8: STZ $39          ; 64 39 @ file $00A6AC
L_01A6AE_M8X8: STZ $3B          ; 64 3B @ file $00A6AE
L_01A6B0_M8X8: STZ $29          ; 64 29 @ file $00A6B0
L_01A6B2_M8X8: STZ $2A          ; 64 2A @ file $00A6B2
L_01A6B4_M8X8: STZ $1E          ; 64 1E @ file $00A6B4
L_01A6B6_M8X8: JSL $04BE4F      ; 22 4F BE 04 @ file $00A6B6
L_01A6BA_M8X8: CMP #$0D         ; C9 0D @ file $00A6BA
L_01A6BC_M8X8: BEQ $01A6C2      ; F0 04 @ file $00A6BC
L_01A6BE_M8X8: CMP #$0E         ; C9 0E @ file $00A6BE
L_01A6C0_M8X8: BNE $01A6C6      ; D0 04 @ file $00A6C0
L_01A6C2_M8X8: LDA #$01         ; A9 01 @ file $00A6C2
L_01A6C4_M8X8: STA $39          ; 85 39 @ file $00A6C4
L_01A6C6_M8X8: REP #$20         ; C2 20 @ file $00A6C6
L_01A6C8_M16X8: LDA #$FFF0       ; A9 F0 FF @ file $00A6C8
L_01A6CB_M16X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00A6CB
L_01A6CF_M16X8: STA $1A          ; 85 1A @ file $00A6CF
L_01A6D1_M16X8: STZ $1C          ; 64 1C @ file $00A6D1
L_01A6D3_M16X8: LDA #$B9EA       ; A9 EA B9 @ file $00A6D3
L_01A6D6_M16X8: STA $20          ; 85 20 @ file $00A6D6
L_01A6D8_M16X8: LDA #$E485       ; A9 85 E4 @ file $00A6D8
L_01A6DB_M16X8: STA $31          ; 85 31 @ file $00A6DB
L_01A6DD_M16X8: SEP #$20         ; E2 20 @ file $00A6DD
L_01A6DF_M8X8: LDA #$10         ; A9 10 @ file $00A6DF
L_01A6E1_M8X8: STA $16          ; 85 16 @ file $00A6E1
L_01A6E3_M8X8: LDA $39          ; A5 39 @ file $00A6E3
L_01A6E5_M8X8: ASL A            ; 0A @ file $00A6E5
L_01A6E6_M8X8: CLC              ; 18 @ file $00A6E6
L_01A6E7_M8X8: ADC #$00         ; 69 00 @ file $00A6E7
L_01A6E9_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00A6E9
L_01A6ED_M8X8: LDA $1F64        ; AD 64 1F @ file $00A6ED
L_01A6F0_M8X8: BNE $01A6FF      ; D0 0D @ file $00A6F0
L_01A6F2_M8X8: INC $1F64        ; EE 64 1F @ file $00A6F2
L_01A6F5_M8X8: LDA #$01         ; A9 01 @ file $00A6F5
L_01A6F7_M8X8: STA $38          ; 85 38 @ file $00A6F7
L_01A6F9_M8X8: LDY #$66         ; A0 66 @ file $00A6F9
L_01A6FB_M8X8: JSL $00872F      ; 22 2F 87 00 @ file $00A6FB
L_01A6FF_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A6FF
L_01A702_M8X8: LDA $38          ; A5 38 @ file $00A702
L_01A704_M8X8: BMI $01A715      ; 30 0F @ file $00A704
L_01A706_M8X8: ASL A            ; 0A @ file $00A706
L_01A707_M8X8: CLC              ; 18 @ file $00A707
L_01A708_M8X8: ADC #$62         ; 69 62 @ file $00A708
L_01A70A_M8X8: TAY              ; A8 @ file $00A70A
L_01A70B_M8X8: JSL $00872F      ; 22 2F 87 00 @ file $00A70B
L_01A70F_M8X8: DEC $38          ; C6 38 @ file $00A70F
L_01A711_M8X8: BPL $01A715      ; 10 02 @ file $00A711
L_01A713_M8X8: STZ $30          ; 64 30 @ file $00A713
L_01A715_M8X8: LDA $30          ; A5 30 @ file $00A715
L_01A717_M8X8: BEQ $01A71B      ; F0 02 @ file $00A717
L_01A719_M8X8: DEC $30          ; C6 30 @ file $00A719
L_01A71B_M8X8: LDX $02          ; A6 02 @ file $00A71B
L_01A71D_M8X8: JMP ($A720,X)    ; 7C 20 A7 @ file $00A71D
L_01A72E_M8X8: JSL $04BE4F      ; 22 4F BE 04 @ file $00A72E
L_01A732_M8X8: CMP #$33         ; C9 33 @ file $00A732
L_01A734_M8X8: BCS $01A790      ; B0 5A @ file $00A734
L_01A736_M8X8: JSL $02D7F3      ; 22 F3 D7 02 @ file $00A736
L_01A73A_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A73A
L_01A73E_M8X8: LDA $2B          ; A5 2B @ file $00A73E
L_01A740_M8X8: BIT #$03         ; 89 03 @ file $00A740
L_01A742_M8X8: BNE $01A790      ; D0 4C @ file $00A742
L_01A744_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00A744
L_01A748_M8X8: JSR $A9DE        ; 20 DE A9 @ file $00A748
L_01A74B_M8X8: LDA $0F          ; A5 0F @ file $00A74B
L_01A74D_M8X8: BMI $01A752      ; 30 03 @ file $00A74D
L_01A74F_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A74F
L_01A752_M8X8: INC $02          ; E6 02 @ file $00A752
L_01A754_M8X8: INC $02          ; E6 02 @ file $00A754
L_01A756_M8X8: STZ $3A          ; 64 3A @ file $00A756
L_01A758_M8X8: LDX $39          ; A6 39 @ file $00A758
L_01A75A_M8X8: LDA $06BA1C,X    ; BF 1C BA 06 @ file $00A75A
L_01A75E_M8X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00A75E
L_01A762_M8X8: STA $1F          ; 85 1F @ file $00A762
L_01A764_M8X8: LDA $06BA24,X    ; BF 24 BA 06 @ file $00A764
L_01A768_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00A768
L_01A76C_M8X8: REP #$30         ; C2 30 @ file $00A76C
L_01A76E_M16X16: LDA $39          ; A5 39 @ file $00A76E
L_01A770_M16X16: AND #$00FF       ; 29 FF 00 @ file $00A770
L_01A773_M16X16: ASL A            ; 0A @ file $00A773
L_01A774_M16X16: STA $3E          ; 85 3E @ file $00A774
L_01A776_M16X16: TAX              ; AA @ file $00A776
L_01A777_M16X16: LDA $06BA26,X    ; BF 26 BA 06 @ file $00A777
L_01A77B_M16X16: JSL $018CA4      ; 22 A4 8C 01 @ file $00A77B
L_01A77F_M16X16: STA $3C          ; 85 3C @ file $00A77F
L_01A781_M16X16: LDA $3E          ; A5 3E @ file $00A781
L_01A783_M16X16: ASL A            ; 0A @ file $00A783
L_01A784_M16X16: ASL A            ; 0A @ file $00A784
L_01A785_M16X16: CLC              ; 18 @ file $00A785
L_01A786_M16X16: ADC $3E          ; 65 3E @ file $00A786
L_01A788_M16X16: ADC #$B9F4       ; 69 F4 B9 @ file $00A788
L_01A78B_M16X16: STA $20          ; 85 20 @ file $00A78B
L_01A78D_M16X16: JMP $A9CB        ; 4C CB A9 @ file $00A78D
L_01A790_M8X8: LDA #$0C         ; A9 0C @ file $00A790
L_01A792_M8X8: STA $02          ; 85 02 @ file $00A792
L_01A794_M8X8: LDA #$78         ; A9 78 @ file $00A794
L_01A796_M8X8: STA $3A          ; 85 3A @ file $00A796
L_01A798_M8X8: LDA $39          ; A5 39 @ file $00A798
L_01A79A_M8X8: CLC              ; 18 @ file $00A79A
L_01A79B_M8X8: ADC #$12         ; 69 12 @ file $00A79B
L_01A79D_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00A79D
L_01A7A1_M8X8: REP #$20         ; C2 20 @ file $00A7A1
L_01A7A3_M16X8: LDA #$FE00       ; A9 00 FE @ file $00A7A3
L_01A7A6_M16X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00A7A6
L_01A7AA_M16X8: STA $1A          ; 85 1A @ file $00A7AA
L_01A7AC_M16X8: STZ $1C          ; 64 1C @ file $00A7AC
L_01A7AE_M16X8: JMP $A9CB        ; 4C CB A9 @ file $00A7AE
L_01A7B1_M8X8: LDA $39          ; A5 39 @ file $00A7B1
L_01A7B3_M8X8: BEQ $01A7BF      ; F0 0A @ file $00A7B3
L_01A7B5_M8X8: LDA $09CC        ; AD CC 09 @ file $00A7B5
L_01A7B8_M8X8: AND #$07         ; 29 07 @ file $00A7B8
L_01A7BA_M8X8: BNE $01A7BF      ; D0 03 @ file $00A7BA
L_01A7BC_M8X8: JSR $A962        ; 20 62 A9 @ file $00A7BC
L_01A7BF_M8X8: INC $3A          ; E6 3A @ file $00A7BF
L_01A7C1_M8X8: LDA $3A          ; A5 3A @ file $00A7C1
L_01A7C3_M8X8: CMP #$08         ; C9 08 @ file $00A7C3
L_01A7C5_M8X8: BNE $01A7D4      ; D0 0D @ file $00A7C5
L_01A7C7_M8X8: STZ $3A          ; 64 3A @ file $00A7C7
L_01A7C9_M8X8: LDA $0A0F        ; AD 0F 0A @ file $00A7C9
L_01A7CC_M8X8: BIT #$08         ; 89 08 @ file $00A7CC
L_01A7CE_M8X8: BNE $01A7D8      ; D0 08 @ file $00A7CE
L_01A7D0_M8X8: AND #$04         ; 29 04 @ file $00A7D0
L_01A7D2_M8X8: BNE $01A7DC      ; D0 08 @ file $00A7D2
L_01A7D4_M8X8: STZ $1D          ; 64 1D @ file $00A7D4
L_01A7D6_M8X8: BRA $01A7DE      ; 80 06 @ file $00A7D6
L_01A7D8_M8X8: INC $1D          ; E6 1D @ file $00A7D8
L_01A7DA_M8X8: BRA $01A7DE      ; 80 02 @ file $00A7DA
L_01A7DC_M8X8: DEC $1D          ; C6 1D @ file $00A7DC
L_01A7DE_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00A7DE
L_01A7E2_M8X8: JSL $02D7C2      ; 22 C2 D7 02 @ file $00A7E2
L_01A7E6_M8X8: REP #$20         ; C2 20 @ file $00A7E6
L_01A7E8_M16X8: LDA $11          ; A5 11 @ file $00A7E8
L_01A7EA_M16X8: BIT #$0040       ; 89 40 00 @ file $00A7EA
L_01A7ED_M16X8: BNE $01A7F7      ; D0 08 @ file $00A7ED
L_01A7EF_M16X8: LDA $3C          ; A5 3C @ file $00A7EF
L_01A7F1_M16X8: CMP $1A          ; C5 1A @ file $00A7F1
L_01A7F3_M16X8: BPL $01A7FD      ; 10 08 @ file $00A7F3
L_01A7F5_M16X8: BRA $01A7FF      ; 80 08 @ file $00A7F5
L_01A7F7_M16X8: LDA $3C          ; A5 3C @ file $00A7F7
L_01A7F9_M16X8: CMP $1A          ; C5 1A @ file $00A7F9
L_01A7FB_M16X8: BPL $01A7FF      ; 10 02 @ file $00A7FB
L_01A7FD_M16X8: STA $1A          ; 85 1A @ file $00A7FD
L_01A7FF_M16X8: SEP #$20         ; E2 20 @ file $00A7FF
L_01A801_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A801
L_01A805_M8X8: LDA $2B          ; A5 2B @ file $00A805
L_01A807_M8X8: BIT #$03         ; 89 03 @ file $00A807
L_01A809_M8X8: BNE $01A812      ; D0 07 @ file $00A809
L_01A80B_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A80B
L_01A80E_M8X8: LDA #$08         ; A9 08 @ file $00A80E
L_01A810_M8X8: STA $30          ; 85 30 @ file $00A810
L_01A812_M8X8: SEP #$20         ; E2 20 @ file $00A812
L_01A814_M8X8: STZ $1F          ; 64 1F @ file $00A814
L_01A816_M8X8: LDX $39          ; A6 39 @ file $00A816
L_01A818_M8X8: LDA $06BA1E,X    ; BF 1E BA 06 @ file $00A818
L_01A81C_M8X8: STA $1E          ; 85 1E @ file $00A81C
L_01A81E_M8X8: LDA $3B          ; A5 3B @ file $00A81E
L_01A820_M8X8: BNE $01A871      ; D0 4F @ file $00A820
L_01A822_M8X8: JSR $A93A        ; 20 3A A9 @ file $00A822
L_01A825_M8X8: LDA #$02         ; A9 02 @ file $00A825
L_01A827_M8X8: STA $3B          ; 85 3B @ file $00A827
L_01A829_M8X8: LDA #$02         ; A9 02 @ file $00A829
L_01A82B_M8X8: STA $01          ; 85 01 @ file $00A82B
L_01A82D_M8X8: LDA #$04         ; A9 04 @ file $00A82D
L_01A82F_M8X8: STA $02          ; 85 02 @ file $00A82F
L_01A831_M8X8: LDA #$05         ; A9 05 @ file $00A831
L_01A833_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00A833
L_01A837_M8X8: REP #$30         ; C2 30 @ file $00A837
L_01A839_M16X16: LDA $1A          ; A5 1A @ file $00A839
L_01A83B_M16X16: EOR #$FFFF       ; 49 FF FF @ file $00A83B
L_01A83E_M16X16: INC A            ; 1A @ file $00A83E
L_01A83F_M16X16: STA $1A          ; 85 1A @ file $00A83F
L_01A841_M16X16: AND #$C000       ; 29 00 C0 @ file $00A841
L_01A844_M16X16: STA $3E          ; 85 3E @ file $00A844
L_01A846_M16X16: LDA $1A          ; A5 1A @ file $00A846
L_01A848_M16X16: LSR A            ; 4A @ file $00A848
L_01A849_M16X16: LSR A            ; 4A @ file $00A849
L_01A84A_M16X16: ORA $3E          ; 05 3E @ file $00A84A
L_01A84C_M16X16: STA $1A          ; 85 1A @ file $00A84C
L_01A84E_M16X16: LDA $39          ; A5 39 @ file $00A84E
L_01A850_M16X16: AND #$00FF       ; 29 FF 00 @ file $00A850
L_01A853_M16X16: ASL A            ; 0A @ file $00A853
L_01A854_M16X16: TAX              ; AA @ file $00A854
L_01A855_M16X16: LDA $06BA20,X    ; BF 20 BA 06 @ file $00A855
L_01A859_M16X16: STA $1C          ; 85 1C @ file $00A859
L_01A85B_M16X16: LDA $06BA2A,X    ; BF 2A BA 06 @ file $00A85B
L_01A85F_M16X16: STA $3C          ; 85 3C @ file $00A85F
L_01A861_M16X16: LDA #$B9EA       ; A9 EA B9 @ file $00A861
L_01A864_M16X16: STA $20          ; 85 20 @ file $00A864
L_01A866_M16X16: JMP $A9CB        ; 4C CB A9 @ file $00A866
L_01A869_M8X8: JSL $04D757      ; 22 57 D7 04 @ file $00A869
L_01A86D_M8X8: LDA #$08         ; A9 08 @ file $00A86D
L_01A86F_M8X8: STA $30          ; 85 30 @ file $00A86F
L_01A871_M8X8: SEP #$20         ; E2 20 @ file $00A871
L_01A873_M8X8: LDA #$0A         ; A9 0A @ file $00A873
L_01A875_M8X8: STA $01          ; 85 01 @ file $00A875
L_01A877_M8X8: RTL              ; 6B @ file $00A877
L_01A878_M8X8: JSL $02D6F8      ; 22 F8 D6 02 @ file $00A878
L_01A87C_M8X8: REP #$20         ; C2 20 @ file $00A87C
L_01A87E_M16X8: LDA $3C          ; A5 3C @ file $00A87E
L_01A880_M16X8: CMP $1C          ; C5 1C @ file $00A880
L_01A882_M16X8: BMI $01A886      ; 30 02 @ file $00A882
L_01A884_M16X8: STA $1C          ; 85 1C @ file $00A884
L_01A886_M16X8: SEP #$20         ; E2 20 @ file $00A886
L_01A888_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A888
L_01A88C_M8X8: LDA $2B          ; A5 2B @ file $00A88C
L_01A88E_M8X8: BIT #$04         ; 89 04 @ file $00A88E
L_01A890_M8X8: BEQ $01A896      ; F0 04 @ file $00A890
L_01A892_M8X8: INC $02          ; E6 02 @ file $00A892
L_01A894_M8X8: INC $02          ; E6 02 @ file $00A894
L_01A896_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A896
L_01A899_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A899
L_01A89D_M8X8: LDA $2B          ; A5 2B @ file $00A89D
L_01A89F_M8X8: BIT #$04         ; 89 04 @ file $00A89F
L_01A8A1_M8X8: BEQ $01A90D      ; F0 6A @ file $00A8A1
L_01A8A3_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00A8A3
L_01A8A7_M8X8: JSR $A9DE        ; 20 DE A9 @ file $00A8A7
L_01A8AA_M8X8: LDA $0F          ; A5 0F @ file $00A8AA
L_01A8AC_M8X8: BPL $01A8BE      ; 10 10 @ file $00A8AC
L_01A8AE_M8X8: INC $02          ; E6 02 @ file $00A8AE
L_01A8B0_M8X8: INC $02          ; E6 02 @ file $00A8B0
L_01A8B2_M8X8: LDA $39          ; A5 39 @ file $00A8B2
L_01A8B4_M8X8: ASL A            ; 0A @ file $00A8B4
L_01A8B5_M8X8: STA $3E          ; 85 3E @ file $00A8B5
L_01A8B7_M8X8: CLC              ; 18 @ file $00A8B7
L_01A8B8_M8X8: ADC #$06         ; 69 06 @ file $00A8B8
L_01A8BA_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00A8BA
L_01A8BE_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A8BE
L_01A8C1_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A8C1
L_01A8C5_M8X8: LDA $2B          ; A5 2B @ file $00A8C5
L_01A8C7_M8X8: BIT #$04         ; 89 04 @ file $00A8C7
L_01A8C9_M8X8: BEQ $01A90D      ; F0 42 @ file $00A8C9
L_01A8CB_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00A8CB
L_01A8CF_M8X8: JSR $A9DE        ; 20 DE A9 @ file $00A8CF
L_01A8D2_M8X8: LDA $0F          ; A5 0F @ file $00A8D2
L_01A8D4_M8X8: BMI $01A8D9      ; 30 03 @ file $00A8D4
L_01A8D6_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A8D6
L_01A8D9_M8X8: INC $02          ; E6 02 @ file $00A8D9
L_01A8DB_M8X8: INC $02          ; E6 02 @ file $00A8DB
L_01A8DD_M8X8: LDA #$F0         ; A9 F0 @ file $00A8DD
L_01A8DF_M8X8: STA $3A          ; 85 3A @ file $00A8DF
L_01A8E1_M8X8: REP #$20         ; C2 20 @ file $00A8E1
L_01A8E3_M16X8: LDA $39          ; A5 39 @ file $00A8E3
L_01A8E5_M16X8: AND #$000F       ; 29 0F 00 @ file $00A8E5
L_01A8E8_M16X8: ASL A            ; 0A @ file $00A8E8
L_01A8E9_M16X8: STA $0002        ; 8D 02 00 @ file $00A8E9
L_01A8EC_M16X8: ASL A            ; 0A @ file $00A8EC
L_01A8ED_M16X8: ASL A            ; 0A @ file $00A8ED
L_01A8EE_M16X8: CLC              ; 18 @ file $00A8EE
L_01A8EF_M16X8: ADC $0002        ; 6D 02 00 @ file $00A8EF
L_01A8F2_M16X8: ADC #$BA08       ; 69 08 BA @ file $00A8F2
L_01A8F5_M16X8: STA $20          ; 85 20 @ file $00A8F5
L_01A8F7_M16X8: JMP $A9CB        ; 4C CB A9 @ file $00A8F7
L_01A8FA_M8X8: LDA $3A          ; A5 3A @ file $00A8FA
L_01A8FC_M8X8: BEQ $01A90D      ; F0 0F @ file $00A8FC
L_01A8FE_M8X8: DEC $3A          ; C6 3A @ file $00A8FE
L_01A900_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00A900
L_01A904_M8X8: LDA $2B          ; A5 2B @ file $00A904
L_01A906_M8X8: BIT #$04         ; 89 04 @ file $00A906
L_01A908_M8X8: BEQ $01A90D      ; F0 03 @ file $00A908
L_01A90A_M8X8: JMP $A9CB        ; 4C CB A9 @ file $00A90A
L_01A90D_M8X8: LDA #$0A         ; A9 0A @ file $00A90D
L_01A90F_M8X8: STA $01          ; 85 01 @ file $00A90F
L_01A911_M8X8: JSR $A93A        ; 20 3A A9 @ file $00A911
L_01A914_M8X8: RTL              ; 6B @ file $00A914
L_01A915_M8X8: DEC $3A          ; C6 3A @ file $00A915
L_01A917_M8X8: BNE $01A91E      ; D0 05 @ file $00A917
L_01A919_M8X8: LDA #$0A         ; A9 0A @ file $00A919
L_01A91B_M8X8: STA $01          ; 85 01 @ file $00A91B
L_01A91D_M8X8: RTL              ; 6B @ file $00A91D
L_01A91E_M8X8: REP #$20         ; C2 20 @ file $00A91E
L_01A920_M16X8: LDA $1A          ; A5 1A @ file $00A920
L_01A922_M16X8: EOR #$FFFF       ; 49 FF FF @ file $00A922
L_01A925_M16X8: INC A            ; 1A @ file $00A925
L_01A926_M16X8: STA $1A          ; 85 1A @ file $00A926
L_01A928_M16X8: JSL $02D7F3      ; 22 F3 D7 02 @ file $00A928
L_01A92C_M16X8: JSL $04B94A      ; 22 4A B9 04 @ file $00A92C
L_01A930_M16X8: JMP $A9CB        ; 4C CB A9 @ file $00A930
L_01A933_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00A933
L_01A936_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00A936
L_01A9CB_M16X16: SEP #$30         ; E2 30 @ file $00A9CB
L_01A9CB_M16X8: SEP #$30         ; E2 30 @ file $00A9CB
L_01A9CB_M8X8: SEP #$30         ; E2 30 @ file $00A9CB
L_01A9CD_M8X8: JSL $02D636      ; 22 36 D6 02 @ file $00A9CD
L_01A9D1_M8X8: LDA $0E          ; A5 0E @ file $00A9D1
L_01A9D3_M8X8: BNE $01A9D9      ; D0 04 @ file $00A9D3
L_01A9D5_M8X8: LDA #$0A         ; A9 0A @ file $00A9D5
L_01A9D7_M8X8: STA $01          ; 85 01 @ file $00A9D7
L_01A9D9_M8X8: LDA $0F          ; A5 0F @ file $00A9D9
L_01A9DB_M8X8: STA $37          ; 85 37 @ file $00A9DB
L_01A9DD_M8X8: RTL              ; 6B @ file $00A9DD
L_02D933_M8X8: REP #$20         ; C2 20 @ file $015933
L_02D935_M16X8: STZ $00          ; 64 00 @ file $015935
L_02D937_M16X8: STZ $02          ; 64 02 @ file $015937
L_02D939_M16X8: STZ $0E          ; 64 0E @ file $015939
L_02D93B_M16X8: STZ $2C          ; 64 2C @ file $01593B
L_02D93D_M16X8: SEP #$20         ; E2 20 @ file $01593D
L_02D93F_M8X8: RTL              ; 6B @ file $01593F
