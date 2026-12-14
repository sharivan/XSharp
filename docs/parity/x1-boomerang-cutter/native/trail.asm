; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_8280B4_M16X16: REP #$20         ; C2 20 @ file $0100B4
L_8280B6_M16X16: SEC              ; 38 @ file $0100B6
L_8280B7_M16X16: LDA $05          ; A5 05 @ file $0100B7
L_8280B9_M16X16: SBC $1E4D        ; ED 4D 1E @ file $0100B9
L_8280BC_M16X16: CLC              ; 18 @ file $0100BC
L_8280BD_M16X16: ADC #$0020       ; 69 20 00 @ file $0100BD
L_8280C0_M16X16: CMP #$0140       ; C9 40 01 @ file $0100C0
L_8280C3_M16X16: BCS $8280D4      ; B0 0F @ file $0100C3
L_8280C5_M16X16: SEC              ; 38 @ file $0100C5
L_8280C6_M16X16: LDA $08          ; A5 08 @ file $0100C6
L_8280C8_M16X16: SBC $1E50        ; ED 50 1E @ file $0100C8
L_8280CB_M16X16: CLC              ; 18 @ file $0100CB
L_8280CC_M16X16: ADC #$0010       ; 69 10 00 @ file $0100CC
L_8280CF_M16X16: CMP #$0100       ; C9 00 01 @ file $0100CF
L_8280D2_M16X16: BCC $8280D9      ; 90 05 @ file $0100D2
L_8280D4_M16X16: SEP #$20         ; E2 20 @ file $0100D4
L_8280D6_M8X16: STZ $0E          ; 64 0E @ file $0100D6
L_8280D8_M8X16: RTL              ; 6B @ file $0100D8
L_8280D9_M16X16: SEP #$20         ; E2 20 @ file $0100D9
L_8280DB_M8X16: LDA #$81         ; A9 81 @ file $0100DB
L_8280DD_M8X16: STA $0E          ; 85 0E @ file $0100DD
L_8280DF_M8X16: SEP #$30         ; E2 30 @ file $0100DF
L_8280E1_M8X8: LDX $12          ; A6 12 @ file $0100E1
L_8280E3_M8X8: BPL $8280E7      ; 10 02 @ file $0100E3
L_8280E5_M8X8: LDX #$0A         ; A2 0A @ file $0100E5
L_8280E7_M8X8: JMP ($80EA,X)    ; 7C EA 80 @ file $0100E7
L_828398_M8X16: REP #$20         ; C2 20 @ file $010398
L_82839A_M16X16: STZ $00          ; 64 00 @ file $01039A
L_82839C_M16X16: STZ $02          ; 64 02 @ file $01039C
L_82839E_M16X16: STZ $0E          ; 64 0E @ file $01039E
L_8283A0_M16X16: SEP #$20         ; E2 20 @ file $0103A0
L_8283A2_M8X16: RTL              ; 6B @ file $0103A2
L_8782CC_M8X8: LDY #$0B         ; A0 0B @ file $0382CC
L_8782CE_M8X8: LDA ($0C),Y      ; B1 0C @ file $0382CE
L_8782D0_M8X8: STA $0B          ; 85 0B @ file $0382D0
L_8782D2_M8X8: LDX $01          ; A6 01 @ file $0382D2
L_8782D4_M8X8: JMP ($82D7,X)    ; 7C D7 82 @ file $0382D4
L_8782DB_M8X8: LDA #$02         ; A9 02 @ file $0382DB
L_8782DD_M8X8: STA $01          ; 85 01 @ file $0382DD
L_8782DF_M8X8: INC $1F31        ; EE 31 1F @ file $0382DF
L_8782E2_M8X8: LDA #$0C         ; A9 0C @ file $0382E2
L_8782E4_M8X8: STA $18          ; 85 18 @ file $0382E4
L_8782E6_M8X8: STZ $12          ; 64 12 @ file $0382E6
L_8782E8_M8X8: LDA #$97         ; A9 97 @ file $0382E8
L_8782EA_M8X8: STA $16          ; 85 16 @ file $0382EA
L_8782EC_M8X8: LDA #$01         ; A9 01 @ file $0382EC
L_8782EE_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $0382EE
L_8782F2_M8X8: RTL              ; 6B @ file $0382F2
L_8782F3_M8X8: REP #$10         ; C2 10 @ file $0382F3
L_8782F5_M8X16: LDX $0C          ; A6 0C @ file $0382F5
L_8782F7_M8X16: LDA $0000,X      ; BD 00 00 @ file $0382F7
L_8782FA_M8X16: BEQ $878321      ; F0 25 @ file $0382FA
L_8782FC_M8X16: LDA $17          ; A5 17 @ file $0382FC
L_8782FE_M8X16: LSR A            ; 4A @ file $0382FE
L_8782FF_M8X16: REP #$20         ; C2 20 @ file $0382FF
L_878301_M16X16: BCC $87830F      ; 90 0C @ file $038301
L_878303_M16X16: LDA $0028,X      ; BD 28 00 @ file $038303
L_878306_M16X16: STA $05          ; 85 05 @ file $038306
L_878308_M16X16: LDA $003A,X      ; BD 3A 00 @ file $038308
L_87830B_M16X16: STA $08          ; 85 08 @ file $03830B
L_87830D_M16X16: BRA $878319      ; 80 0A @ file $03830D
L_87830F_M16X16: LDA $002D,X      ; BD 2D 00 @ file $03830F
L_878312_M16X16: STA $05          ; 85 05 @ file $038312
L_878314_M16X16: LDA $003E,X      ; BD 3E 00 @ file $038314
L_878317_M16X16: STA $08          ; 85 08 @ file $038317
L_878319_M16X16: JSL $848EEA      ; 22 EA 8E 84 @ file $038319
L_87831D_M16X16: JML $8280B4      ; 5C B4 80 82 @ file $03831D
L_878321_M8X16: DEC $1F31        ; CE 31 1F @ file $038321
L_878324_M8X16: JML $828398      ; 5C 98 83 82 @ file $038324
