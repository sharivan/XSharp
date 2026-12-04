; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_00D859_M8X8: REP #$20         ; C2 20 @ file $005859
L_00D85B_M16X8: SEC              ; 38 @ file $00585B
L_00D85C_M16X8: LDA $05          ; A5 05 @ file $00585C
L_00D85E_M16X8: SBC $1E5D        ; ED 5D 1E @ file $00585E
L_00D861_M16X8: CLC              ; 18 @ file $005861
L_00D862_M16X8: ADC #$0020       ; 69 20 00 @ file $005862
L_00D865_M16X8: CMP #$0140       ; C9 40 01 @ file $005865
L_00D868_M16X8: BCS $00D879      ; B0 0F @ file $005868
L_00D86A_M16X8: SEC              ; 38 @ file $00586A
L_00D86B_M16X8: LDA $08          ; A5 08 @ file $00586B
L_00D86D_M16X8: SBC $1E60        ; ED 60 1E @ file $00586D
L_00D870_M16X8: CLC              ; 18 @ file $005870
L_00D871_M16X8: ADC #$0010       ; 69 10 00 @ file $005871
L_00D874_M16X8: CMP #$0100       ; C9 00 01 @ file $005874
L_00D877_M16X8: BCC $00D87E      ; 90 05 @ file $005877
L_00D879_M16X8: SEP #$20         ; E2 20 @ file $005879
L_00D87B_M8X8: STZ $0E          ; 64 0E @ file $00587B
L_00D87D_M8X8: RTL              ; 6B @ file $00587D
L_00D87E_M16X8: SEP #$20         ; E2 20 @ file $00587E
L_00D880_M8X8: LDA #$81         ; A9 81 @ file $005880
L_00D882_M8X8: STA $0E          ; 85 0E @ file $005882
L_00D884_M8X8: SEP #$30         ; E2 30 @ file $005884
L_00D886_M8X8: LDX $12          ; A6 12 @ file $005886
L_00D888_M8X8: BPL $00D88C      ; 10 02 @ file $005888
L_00D88A_M8X8: LDX #$0A         ; A2 0A @ file $00588A
L_00D88C_M8X8: JMP ($D88F,X)    ; 7C 8F D8 @ file $00588C
L_00DB67_M8X16: REP #$20         ; C2 20 @ file $005B67
L_00DB67_M8X8: REP #$20         ; C2 20 @ file $005B67
L_00DB69_M16X16: STZ $00          ; 64 00 @ file $005B69
L_00DB69_M16X8: STZ $00          ; 64 00 @ file $005B69
L_00DB6B_M16X16: STZ $02          ; 64 02 @ file $005B6B
L_00DB6B_M16X8: STZ $02          ; 64 02 @ file $005B6B
L_00DB6D_M16X16: STZ $0E          ; 64 0E @ file $005B6D
L_00DB6D_M16X8: STZ $0E          ; 64 0E @ file $005B6D
L_00DB6F_M16X16: STZ $2C          ; 64 2C @ file $005B6F
L_00DB6F_M16X8: STZ $2C          ; 64 2C @ file $005B6F
L_00DB71_M16X16: SEP #$20         ; E2 20 @ file $005B71
L_00DB71_M16X8: SEP #$20         ; E2 20 @ file $005B71
L_00DB73_M8X16: RTL              ; 6B @ file $005B73
L_00DB73_M8X8: RTL              ; 6B @ file $005B73
L_018D1C_M8X8: LDX $01          ; A6 01 @ file $008D1C
L_018D1E_M8X8: JMP ($8D21,X)    ; 7C 21 8D @ file $008D1E
L_018D2D_M8X8: LDA #$02         ; A9 02 @ file $008D2D
L_018D2F_M8X8: STA $01          ; 85 01 @ file $008D2F
L_018D31_M8X8: LDA #$FF         ; A9 FF @ file $008D31
L_018D33_M8X8: STA $10          ; 85 10 @ file $008D33
L_018D35_M8X8: STZ $18          ; 64 18 @ file $008D35
L_018D37_M8X8: STZ $30          ; 64 30 @ file $008D37
L_018D39_M8X8: STZ $12          ; 64 12 @ file $008D39
L_018D3B_M8X8: INC $0A82        ; EE 82 0A @ file $008D3B
L_018D3E_M8X8: LDA $09E9        ; AD E9 09 @ file $008D3E
L_018D41_M8X8: AND #$70         ; 29 70 @ file $008D41
L_018D43_M8X8: ORA #$06         ; 09 06 @ file $008D43
L_018D45_M8X8: STA $11          ; 85 11 @ file $008D45
L_018D47_M8X8: JSL $01892B      ; 22 2B 89 01 @ file $008D47
L_018D4B_M8X8: REP #$20         ; C2 20 @ file $008D4B
L_018D4D_M16X8: LDX #$00         ; A2 00 @ file $008D4D
L_018D4F_M16X8: LDA $0A0F        ; AD 0F 0A @ file $008D4F
L_018D52_M16X8: BIT #$0008       ; 89 08 00 @ file $008D52
L_018D55_M16X8: BEQ $018D59      ; F0 02 @ file $008D55
L_018D57_M16X8: LDX #$04         ; A2 04 @ file $008D57
L_018D59_M16X8: LDA $B6A6,X      ; BD A6 B6 @ file $008D59
L_018D5C_M16X8: BIT $10          ; 24 10 @ file $008D5C
L_018D5E_M16X8: BVS $018D64      ; 70 04 @ file $008D5E
L_018D60_M16X8: EOR #$FFFF       ; 49 FF FF @ file $008D60
L_018D63_M16X8: INC A            ; 1A @ file $008D63
L_018D64_M16X8: STA $1A          ; 85 1A @ file $008D64
L_018D66_M16X8: LDA $B6A8,X      ; BD A8 B6 @ file $008D66
L_018D69_M16X8: STA $1C          ; 85 1C @ file $008D69
L_018D6B_M16X8: LDA #$0010       ; A9 10 00 @ file $008D6B
L_018D6E_M16X8: STA $1E          ; 85 1E @ file $008D6E
L_018D70_M16X8: LDA #$B694       ; A9 94 B6 @ file $008D70
L_018D73_M16X8: STA $20          ; 85 20 @ file $008D73
L_018D75_M16X8: LDA #$9D28       ; A9 28 9D @ file $008D75
L_018D78_M16X8: STA $31          ; 85 31 @ file $008D78
L_018D7A_M16X8: SEP #$20         ; E2 20 @ file $008D7A
L_018D7C_M8X8: LDA #$10         ; A9 10 @ file $008D7C
L_018D7E_M8X8: STA $16          ; 85 16 @ file $008D7E
L_018D80_M8X8: LDA #$01         ; A9 01 @ file $008D80
L_018D82_M8X8: JSL $08C690      ; 22 90 C6 08 @ file $008D82
L_018D86_M8X8: JSL $08C9B8      ; 22 B8 C9 08 @ file $008D86
L_018D8A_M8X8: JML $00D859      ; 5C 59 D8 00 @ file $008D8A
L_018D8E_M8X8: REP #$20         ; C2 20 @ file $008D8E
L_018D90_M16X8: LDA $1A          ; A5 1A @ file $008D90
L_018D92_M16X8: EOR #$FFFF       ; 49 FF FF @ file $008D92
L_018D95_M16X8: INC A            ; 1A @ file $008D95
L_018D96_M16X8: STA $1A          ; 85 1A @ file $008D96
L_018D98_M16X8: SEP #$20         ; E2 20 @ file $008D98
L_018D9A_M8X8: LDA #$02         ; A9 02 @ file $008D9A
L_018D9C_M8X8: STA $01          ; 85 01 @ file $008D9C
L_018D9E_M8X8: LDA #$1E         ; A9 1E @ file $008D9E
L_018DA0_M8X8: STA $30          ; 85 30 @ file $008DA0
L_018DA2_M8X8: LDA $30          ; A5 30 @ file $008DA2
L_018DA4_M8X8: BEQ $018DA8      ; F0 02 @ file $008DA4
L_018DA6_M8X8: DEC $30          ; C6 30 @ file $008DA6
L_018DA8_M8X8: LDA $0E          ; A5 0E @ file $008DA8
L_018DAA_M8X8: BEQ $018DB2      ; F0 06 @ file $008DAA
L_018DAC_M8X8: BRA $018DBC      ; 80 0E @ file $008DAC
L_018DAE_M8X8: JSL $08E167      ; 22 67 E1 08 @ file $008DAE
L_018DB2_M8X8: DEC $0A0D        ; CE 0D 0A @ file $008DB2
L_018DB5_M8X8: DEC $0A82        ; CE 82 0A @ file $008DB5
L_018DB8_M8X8: JML $00DB67      ; 5C 67 DB 00 @ file $008DB8
L_018DBC_M8X8: JSL $00D919      ; 22 19 D9 00 @ file $008DBC
L_018DC0_M8X8: LDA #$FB         ; A9 FB @ file $008DC0
L_018DC2_M8X8: CMP $1D          ; C5 1D @ file $008DC2
L_018DC4_M8X8: BMI $018DC8      ; 30 02 @ file $008DC4
L_018DC6_M8X8: STA $1D          ; 85 1D @ file $008DC6
L_018DC8_M8X8: JSL $08C673      ; 22 73 C6 08 @ file $008DC8
L_018DCC_M8X8: JSL $08C9B8      ; 22 B8 C9 08 @ file $008DCC
L_018DD0_M8X8: JML $00D859      ; 5C 59 D8 00 @ file $008DD0
L_018DD4_M8X8: LDX $02          ; A6 02 @ file $008DD4
L_018DD6_M8X8: JSR ($8E12,X)    ; FC 12 8E @ file $008DD6
L_018DD9_M8X8: LDA $02          ; A5 02 @ file $008DD9
L_018DDB_M8X8: CMP #$04         ; C9 04 @ file $008DDB
L_018DDD_M8X8: BCC $018E0A      ; 90 2B @ file $008DDD
L_018DDF_M8X8: LDA $0E          ; A5 0E @ file $008DDF
L_018DE1_M8X8: BNE $018E0A      ; D0 27 @ file $008DE1
L_018DE3_M8X8: REP #$30         ; C2 30 @ file $008DE3
L_018DE5_M16X16: LDX $38          ; A6 38 @ file $008DE5
L_018DE7_M16X16: STZ $0000,X      ; 9E 00 00 @ file $008DE7
L_018DEA_M16X16: STZ $0002,X      ; 9E 02 00 @ file $008DEA
L_018DED_M16X16: STZ $000E,X      ; 9E 0E 00 @ file $008DED
L_018DF0_M16X16: LDA $000C,X      ; BD 0C 00 @ file $008DF0
L_018DF3_M16X16: TAX              ; AA @ file $008DF3
L_018DF4_M16X16: SEP #$20         ; E2 20 @ file $008DF4
L_018DF6_M8X16: BEQ $018E00      ; F0 08 @ file $008DF6
L_018DF8_M8X16: PEA $067E        ; F4 7E 06 @ file $008DF8
L_018DFB_M8X16: PLB              ; AB @ file $008DFB
L_018DFC_M8X16: STZ $0000,X      ; 9E 00 00 @ file $008DFC
L_018DFF_M8X16: PLB              ; AB @ file $008DFF
L_018E00_M8X16: DEC $1F45        ; CE 45 1F @ file $008E00
L_018E03_M8X16: DEC $0A82        ; CE 82 0A @ file $008E03
L_018E06_M8X16: JML $00DB67      ; 5C 67 DB 00 @ file $008E06
L_018E0A_M8X8: JSL $08C9B8      ; 22 B8 C9 08 @ file $008E0A
L_018E0E_M8X8: JML $00D859      ; 5C 59 D8 00 @ file $008E0E
L_018E1E_M8X8: LDA #$02         ; A9 02 @ file $008E1E
L_018E20_M8X8: STA $02          ; 85 02 @ file $008E20
L_018E22_M8X8: REP #$10         ; C2 10 @ file $008E22
L_018E24_M8X16: LDX $38          ; A6 38 @ file $008E24
L_018E26_M8X16: LDA $000A,X      ; BD 0A 00 @ file $008E26
L_018E29_M8X16: CMP #$35         ; C9 35 @ file $008E29
L_018E2B_M8X16: SEP #$10         ; E2 10 @ file $008E2B
L_018E2D_M8X8: BNE $018E38      ; D0 09 @ file $008E2D
L_018E2F_M8X8: LDA #$0A         ; A9 0A @ file $008E2F
L_018E31_M8X8: STA $01          ; 85 01 @ file $008E31
L_018E33_M8X8: JSL $08E167      ; 22 67 E1 08 @ file $008E33
L_018E37_M8X8: RTS              ; 60 @ file $008E37
L_018E38_M8X8: INC $1F45        ; EE 45 1F @ file $008E38
L_018E3B_M8X8: REP #$30         ; C2 30 @ file $008E3B
L_018E3D_M16X16: LDX $38          ; A6 38 @ file $008E3D
L_018E3F_M16X16: LDA $0005,X      ; BD 05 00 @ file $008E3F
L_018E42_M16X16: STA $05          ; 85 05 @ file $008E42
L_018E44_M16X16: LDA $0008,X      ; BD 08 00 @ file $008E44
L_018E47_M16X16: STA $08          ; 85 08 @ file $008E47
L_018E49_M16X16: LDA #$0006       ; A9 06 00 @ file $008E49
L_018E4C_M16X16: STA $0001,X      ; 9D 01 00 @ file $008E4C
L_018E4F_M16X16: LDA #$B69C       ; A9 9C B6 @ file $008E4F
L_018E52_M16X16: STA $20          ; 85 20 @ file $008E52
L_018E54_M16X16: STZ $1C          ; 64 1C @ file $008E54
L_018E56_M16X16: SEP #$30         ; E2 30 @ file $008E56
L_018E58_M8X8: STZ $3A          ; 64 3A @ file $008E58
L_018E5A_M8X8: LDA $1F72        ; AD 72 1F @ file $008E5A
L_018E5D_M8X8: BEQ $018E63      ; F0 04 @ file $008E5D
L_018E5F_M8X8: LDA #$F0         ; A9 F0 @ file $008E5F
L_018E61_M8X8: STA $3A          ; 85 3A @ file $008E61
L_018E63_M8X8: LDA #$02         ; A9 02 @ file $008E63
L_018E65_M8X8: JSL $08C690      ; 22 90 C6 08 @ file $008E65
L_018E69_M8X8: RTS              ; 60 @ file $008E69
L_018E6A_M8X8: LDA $0F          ; A5 0F @ file $008E6A
L_018E6C_M8X8: BPL $018E98      ; 10 2A @ file $008E6C
L_018E6E_M8X8: LDA #$08         ; A9 08 @ file $008E6E
L_018E70_M8X8: STA $02          ; 85 02 @ file $008E70
L_018E72_M8X8: DEC $0A0D        ; CE 0D 0A @ file $008E72
L_018E75_M8X8: LDA #$43         ; A9 43 @ file $008E75
L_018E77_M8X8: JSL $00851E      ; 22 1E 85 00 @ file $008E77
L_018E7B_M8X8: LDA #$03         ; A9 03 @ file $008E7B
L_018E7D_M8X8: JSL $08C690      ; 22 90 C6 08 @ file $008E7D
L_018E81_M8X8: REP #$20         ; C2 20 @ file $008E81
L_018E83_M16X8: STZ $1A          ; 64 1A @ file $008E83
L_018E85_M16X8: STZ $1C          ; 64 1C @ file $008E85
L_018E87_M16X8: LDA #$0040       ; A9 40 00 @ file $008E87
L_018E8A_M16X8: STA $1E          ; 85 1E @ file $008E8A
L_018E8C_M16X8: SEP #$20         ; E2 20 @ file $008E8C
L_018E8E_M8X8: LDA $2B          ; A5 2B @ file $008E8E
L_018E90_M8X8: BIT #$04         ; 89 04 @ file $008E90
L_018E92_M8X8: BNE $018E98      ; D0 04 @ file $008E92
L_018E94_M8X8: LDA #$04         ; A9 04 @ file $008E94
L_018E96_M8X8: STA $02          ; 85 02 @ file $008E96
L_018E98_M8X8: JSL $08CD5E      ; 22 5E CD 08 @ file $008E98
L_018E9C_M8X8: JSL $08C673      ; 22 73 C6 08 @ file $008E9C
L_018EA0_M8X8: RTS              ; 60 @ file $008EA0
L_018EA1_M8X8: JSL $08CD5E      ; 22 5E CD 08 @ file $008EA1
L_018EA5_M8X8: LDA $2B          ; A5 2B @ file $008EA5
L_018EA7_M8X8: BIT #$04         ; 89 04 @ file $008EA7
L_018EA9_M8X8: BEQ $018EC3      ; F0 18 @ file $008EA9
L_018EAB_M8X8: LDA #$06         ; A9 06 @ file $008EAB
L_018EAD_M8X8: STA $02          ; 85 02 @ file $008EAD
L_018EAF_M8X8: LDA #$1E         ; A9 1E @ file $008EAF
L_018EB1_M8X8: JSL $08DFA9      ; 22 A9 DF 08 @ file $008EB1
L_018EB5_M8X8: REP #$20         ; C2 20 @ file $008EB5
L_018EB7_M16X8: LDA $1C          ; A5 1C @ file $008EB7
L_018EB9_M16X8: EOR #$FFFF       ; 49 FF FF @ file $008EB9
L_018EBC_M16X8: INC A            ; 1A @ file $008EBC
L_018EBD_M16X8: LSR A            ; 4A @ file $008EBD
L_018EBE_M16X8: STA $1C          ; 85 1C @ file $008EBE
L_018EC0_M16X8: SEP #$20         ; E2 20 @ file $008EC0
L_018EC2_M8X8: RTS              ; 60 @ file $008EC2
L_018EC3_M8X8: JSL $00D919      ; 22 19 D9 00 @ file $008EC3
L_018EC7_M8X8: LDA #$FB         ; A9 FB @ file $008EC7
L_018EC9_M8X8: CMP $1D          ; C5 1D @ file $008EC9
L_018ECB_M8X8: BMI $018ECF      ; 30 02 @ file $008ECB
L_018ECD_M8X8: STA $1D          ; 85 1D @ file $008ECD
L_018ECF_M8X8: JSR $8FA0        ; 20 A0 8F @ file $008ECF
L_018ED2_M8X8: JSR $8FB1        ; 20 B1 8F @ file $008ED2
L_018ED5_M8X8: JMP $8F77        ; 4C 77 8F @ file $008ED5
L_018ED8_M8X8: JSL $08CD5E      ; 22 5E CD 08 @ file $008ED8
L_018EDC_M8X8: LDA $2B          ; A5 2B @ file $008EDC
L_018EDE_M8X8: BIT #$04         ; 89 04 @ file $008EDE
L_018EE0_M8X8: BEQ $018EE7      ; F0 05 @ file $008EE0
L_018EE2_M8X8: LDA #$08         ; A9 08 @ file $008EE2
L_018EE4_M8X8: STA $02          ; 85 02 @ file $008EE4
L_018EE6_M8X8: RTS              ; 60 @ file $008EE6
L_018EE7_M8X8: JSL $00D919      ; 22 19 D9 00 @ file $008EE7
L_018EEB_M8X8: LDA #$FB         ; A9 FB @ file $008EEB
L_018EED_M8X8: CMP $1D          ; C5 1D @ file $008EED
L_018EEF_M8X8: BMI $018EF3      ; 30 02 @ file $008EEF
L_018EF1_M8X8: STA $1D          ; 85 1D @ file $008EF1
L_018EF3_M8X8: JSR $8FA0        ; 20 A0 8F @ file $008EF3
L_018EF6_M8X8: JSR $8FB1        ; 20 B1 8F @ file $008EF6
L_018EF9_M8X8: JMP $8F77        ; 4C 77 8F @ file $008EF9
L_018EFC_M8X8: LDA $3A          ; A5 3A @ file $008EFC
L_018EFE_M8X8: BEQ $018F0A      ; F0 0A @ file $008EFE
L_018F00_M8X8: DEC $3A          ; C6 3A @ file $008F00
L_018F02_M8X8: BNE $018F0A      ; D0 06 @ file $008F02
L_018F04_M8X8: LDA #$0A         ; A9 0A @ file $008F04
L_018F06_M8X8: STA $02          ; 85 02 @ file $008F06
L_018F08_M8X8: STZ $03          ; 64 03 @ file $008F08
L_018F0A_M8X8: JSL $08C673      ; 22 73 C6 08 @ file $008F0A
L_018F0E_M8X8: JSR $8FB1        ; 20 B1 8F @ file $008F0E
L_018F11_M8X8: JMP $8F77        ; 4C 77 8F @ file $008F11
L_018F14_M8X8: LDA #$02         ; A9 02 @ file $008F14
L_018F16_M8X8: STA $03          ; 85 03 @ file $008F16
L_018F18_M8X8: JSL $08E0F0      ; 22 F0 E0 08 @ file $008F18
L_018F1C_M8X8: REP #$10         ; C2 10 @ file $008F1C
L_018F1E_M8X16: LDY #$0007       ; A0 07 00 @ file $008F1E
L_018F21_M8X16: JSL $00DAB1      ; 22 B1 DA 00 @ file $008F21
L_018F25_M8X16: BNE $018F5C      ; D0 35 @ file $008F25
L_018F27_M8X16: INC $0000,X      ; FE 00 00 @ file $008F27
L_018F2A_M8X16: INC $0A0D        ; EE 0D 0A @ file $008F2A
L_018F2D_M8X16: LDA #$08         ; A9 08 @ file $008F2D
L_018F2F_M8X16: STA $000A,X      ; 9D 0A 00 @ file $008F2F
L_018F32_M8X16: JSL $08CB42      ; 22 42 CB 08 @ file $008F32
L_018F36_M8X16: AND #$01         ; 29 01 @ file $008F36
L_018F38_M8X16: CLC              ; 18 @ file $008F38
L_018F39_M8X16: ADC #$25         ; 69 25 @ file $008F39
L_018F3B_M8X16: ORA #$80         ; 09 80 @ file $008F3B
L_018F3D_M8X16: STA $000B,X      ; 9D 0B 00 @ file $008F3D
L_018F40_M8X16: JSL $08CB42      ; 22 42 CB 08 @ file $008F40
L_018F44_M8X16: AND #$40         ; 29 40 @ file $008F44
L_018F46_M8X16: ORA $11          ; 05 11 @ file $008F46
L_018F48_M8X16: STA $0011,X      ; 9D 11 00 @ file $008F48
L_018F4B_M8X16: REP #$20         ; C2 20 @ file $008F4B
L_018F4D_M16X16: LDA $05          ; A5 05 @ file $008F4D
L_018F4F_M16X16: STA $0005,X      ; 9D 05 00 @ file $008F4F
L_018F52_M16X16: LDA $08          ; A5 08 @ file $008F52
L_018F54_M16X16: STA $0008,X      ; 9D 08 00 @ file $008F54
L_018F57_M16X16: SEP #$20         ; E2 20 @ file $008F57
L_018F59_M8X16: DEY              ; 88 @ file $008F59
L_018F5A_M8X16: BPL $018F21      ; 10 C5 @ file $008F5A
L_018F5C_M8X16: SEP #$10         ; E2 10 @ file $008F5C
L_018F5E_M8X8: LDA #$2C         ; A9 2C @ file $008F5E
L_018F60_M8X8: JSL $00851E      ; 22 1E 85 00 @ file $008F60
L_018F64_M8X8: LDA #$08         ; A9 08 @ file $008F64
L_018F66_M8X8: JSL $08DFF5      ; 22 F5 DF 08 @ file $008F66
L_018F6A_M8X8: STZ $0E          ; 64 0E @ file $008F6A
L_018F6C_M8X8: RTS              ; 60 @ file $008F6C
L_018F6D_M8X8: DEC $0A0D        ; CE 0D 0A @ file $008F6D
L_018F70_M8X8: DEC $0A82        ; CE 82 0A @ file $008F70
L_018F73_M8X8: JML $00DB67      ; 5C 67 DB 00 @ file $008F73
L_018F77_M8X8: LDA #$80         ; A9 80 @ file $008F77
L_018F79_M8X8: STA $2C          ; 85 2C @ file $008F79
L_018F7B_M8X8: LDA $09DA        ; AD DA 09 @ file $008F7B
L_018F7E_M8X8: CMP #$24         ; C9 24 @ file $008F7E
L_018F80_M8X8: BEQ $018F9F      ; F0 1D @ file $008F80
L_018F82_M8X8: CMP #$26         ; C9 26 @ file $008F82
L_018F84_M8X8: BEQ $018F9F      ; F0 19 @ file $008F84
L_018F86_M8X8: CMP #$28         ; C9 28 @ file $008F86
L_018F88_M8X8: BEQ $018F9F      ; F0 15 @ file $008F88
L_018F8A_M8X8: CMP #$2A         ; C9 2A @ file $008F8A
L_018F8C_M8X8: BEQ $018F9F      ; F0 11 @ file $008F8C
L_018F8E_M8X8: JSL $08CC7F      ; 22 7F CC 08 @ file $008F8E
L_018F92_M8X8: JSL $08D651      ; 22 51 D6 08 @ file $008F92
L_018F96_M8X8: LDA $2C          ; A5 2C @ file $008F96
L_018F98_M8X8: LSR A            ; 4A @ file $008F98
L_018F99_M8X8: BCC $018F9F      ; 90 04 @ file $008F99
L_018F9B_M8X8: JSL $08CD2E      ; 22 2E CD 08 @ file $008F9B
L_018F9F_M8X8: RTS              ; 60 @ file $008F9F
