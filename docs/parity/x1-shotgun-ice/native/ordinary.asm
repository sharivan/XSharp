; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_8280B4_M8X8: REP #$20         ; C2 20 @ file $0100B4
L_8280B6_M16X8: SEC              ; 38 @ file $0100B6
L_8280B7_M16X8: LDA $05          ; A5 05 @ file $0100B7
L_8280B9_M16X8: SBC $1E4D        ; ED 4D 1E @ file $0100B9
L_8280BC_M16X8: CLC              ; 18 @ file $0100BC
L_8280BD_M16X8: ADC #$0020       ; 69 20 00 @ file $0100BD
L_8280C0_M16X8: CMP #$0140       ; C9 40 01 @ file $0100C0
L_8280C3_M16X8: BCS $8280D4      ; B0 0F @ file $0100C3
L_8280C5_M16X8: SEC              ; 38 @ file $0100C5
L_8280C6_M16X8: LDA $08          ; A5 08 @ file $0100C6
L_8280C8_M16X8: SBC $1E50        ; ED 50 1E @ file $0100C8
L_8280CB_M16X8: CLC              ; 18 @ file $0100CB
L_8280CC_M16X8: ADC #$0010       ; 69 10 00 @ file $0100CC
L_8280CF_M16X8: CMP #$0100       ; C9 00 01 @ file $0100CF
L_8280D2_M16X8: BCC $8280D9      ; 90 05 @ file $0100D2
L_8280D4_M16X8: SEP #$20         ; E2 20 @ file $0100D4
L_8280D6_M8X8: STZ $0E          ; 64 0E @ file $0100D6
L_8280D8_M8X8: RTL              ; 6B @ file $0100D8
L_8280D9_M16X8: SEP #$20         ; E2 20 @ file $0100D9
L_8280DB_M8X8: LDA #$81         ; A9 81 @ file $0100DB
L_8280DD_M8X8: STA $0E          ; 85 0E @ file $0100DD
L_8280DF_M8X8: SEP #$30         ; E2 30 @ file $0100DF
L_8280E1_M8X8: LDX $12          ; A6 12 @ file $0100E1
L_8280E3_M8X8: BPL $8280E7      ; 10 02 @ file $0100E3
L_8280E5_M8X8: LDX #$0A         ; A2 0A @ file $0100E5
L_8280E7_M8X8: JMP ($80EA,X)    ; 7C EA 80 @ file $0100E7
L_8283A3_M8X8: REP #$20         ; C2 20 @ file $0103A3
L_8283A5_M16X8: STZ $00          ; 64 00 @ file $0103A5
L_8283A7_M16X8: STZ $02          ; 64 02 @ file $0103A7
L_8283A9_M16X8: STZ $0E          ; 64 0E @ file $0103A9
L_8283AB_M16X8: STZ $2C          ; 64 2C @ file $0103AB
L_8283AD_M16X8: SEP #$20         ; E2 20 @ file $0103AD
L_8283AF_M8X8: RTL              ; 6B @ file $0103AF
L_839807_M8X8: LDX $01          ; A6 01 @ file $019807
L_839809_M8X8: JMP ($980C,X)    ; 7C 0C 98 @ file $019809
L_839816_M8X8: LDA #$02         ; A9 02 @ file $019816
L_839818_M8X8: STA $01          ; 85 01 @ file $019818
L_83981A_M8X8: LDA #$02         ; A9 02 @ file $01981A
L_83981C_M8X8: STA $18          ; 85 18 @ file $01981C
L_83981E_M8X8: LDX $1F7A        ; AE 7A 1F @ file $01981E
L_839821_M8X8: LDA $0BB9        ; AD B9 0B @ file $019821
L_839824_M8X8: AND #$70         ; 29 70 @ file $019824
L_839826_M8X8: ORA #$06         ; 09 06 @ file $019826
L_839828_M8X8: STA $11          ; 85 11 @ file $019828
L_83982A_M8X8: STZ $30          ; 64 30 @ file $01982A
L_83982C_M8X8: LDA #$FF         ; A9 FF @ file $01982C
L_83982E_M8X8: STA $10          ; 85 10 @ file $01982E
L_839830_M8X8: LDA #$44         ; A9 44 @ file $019830
L_839832_M8X8: STA $16          ; 85 16 @ file $019832
L_839834_M8X8: LDA #$01         ; A9 01 @ file $019834
L_839836_M8X8: STA $37          ; 85 37 @ file $019836
L_839838_M8X8: LDA $0B          ; A5 0B @ file $019838
L_83983A_M8X8: BNE $839890      ; D0 54 @ file $01983A
L_83983C_M8X8: LDX $3C          ; A6 3C @ file $01983C
L_83983E_M8X8: LDA $BE39,X      ; BD 39 BE @ file $01983E
L_839841_M8X8: STA $0000        ; 8D 00 00 @ file $019841
L_839844_M8X8: STZ $0001        ; 9C 01 00 @ file $019844
L_839847_M8X8: STZ $0003        ; 9C 03 00 @ file $019847
L_83984A_M8X8: LDA $BE3A,X      ; BD 3A BE @ file $01984A
L_83984D_M8X8: STA $0002        ; 8D 02 00 @ file $01984D
L_839850_M8X8: BPL $839855      ; 10 03 @ file $019850
L_839852_M8X8: DEC $0003        ; CE 03 00 @ file $019852
L_839855_M8X8: REP #$20         ; C2 20 @ file $019855
L_839857_M16X8: LDA $0000        ; AD 00 00 @ file $019857
L_83985A_M16X8: BIT $10          ; 24 10 @ file $01985A
L_83985C_M16X8: BVS $839862      ; 70 04 @ file $01985C
L_83985E_M16X8: EOR #$FFFF       ; 49 FF FF @ file $01985E
L_839861_M16X8: INC A            ; 1A @ file $019861
L_839862_M16X8: CLC              ; 18 @ file $019862
L_839863_M16X8: ADC $0BAD        ; 6D AD 0B @ file $019863
L_839866_M16X8: STA $05          ; 85 05 @ file $019866
L_839868_M16X8: LDA $0BB0        ; AD B0 0B @ file $019868
L_83986B_M16X8: CLC              ; 18 @ file $01986B
L_83986C_M16X8: ADC $0002        ; 6D 02 00 @ file $01986C
L_83986F_M16X8: STA $08          ; 85 08 @ file $01986F
L_839871_M16X8: LDA #$0800       ; A9 00 08 @ file $019871
L_839874_M16X8: BIT $10          ; 24 10 @ file $019874
L_839876_M16X8: BVS $83987B      ; 70 03 @ file $019876
L_839878_M16X8: LDA #$F800       ; A9 00 F8 @ file $019878
L_83987B_M16X8: STA $1A          ; 85 1A @ file $01987B
L_83987D_M16X8: STZ $1C          ; 64 1C @ file $01987D
L_83987F_M16X8: LDA #$BF6C       ; A9 6C BF @ file $01987F
L_839882_M16X8: STA $20          ; 85 20 @ file $019882
L_839884_M16X8: SEP #$20         ; E2 20 @ file $019884
L_839886_M8X8: LDA #$00         ; A9 00 @ file $019886
L_839888_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $019888
L_83988C_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01988C
L_839890_M8X8: SEP #$30         ; E2 30 @ file $019890
L_839892_M8X8: LDX $0B          ; A6 0B @ file $019892
L_839894_M8X8: ASL A            ; 0A @ file $019894
L_839895_M8X8: ASL A            ; 0A @ file $019895
L_839896_M8X8: TAX              ; AA @ file $019896
L_839897_M8X8: REP #$20         ; C2 20 @ file $019897
L_839899_M16X8: LDA $EE37,X      ; BD 37 EE @ file $019899
L_83989C_M16X8: ASL A            ; 0A @ file $01989C
L_83989D_M16X8: ASL A            ; 0A @ file $01989D
L_83989E_M16X8: STA $1A          ; 85 1A @ file $01989E
L_8398A0_M16X8: LDA $EE39,X      ; BD 39 EE @ file $0198A0
L_8398A3_M16X8: ASL A            ; 0A @ file $0198A3
L_8398A4_M16X8: ASL A            ; 0A @ file $0198A4
L_8398A5_M16X8: STA $1C          ; 85 1C @ file $0198A5
L_8398A7_M16X8: LDA #$BF76       ; A9 76 BF @ file $0198A7
L_8398AA_M16X8: STA $20          ; 85 20 @ file $0198AA
L_8398AC_M16X8: SEP #$20         ; E2 20 @ file $0198AC
L_8398AE_M8X8: LDA #$03         ; A9 03 @ file $0198AE
L_8398B0_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $0198B0
L_8398B4_M8X8: INC $02          ; E6 02 @ file $0198B4
L_8398B6_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $0198B6
L_8398BA_M8X8: LDA $02          ; A5 02 @ file $0198BA
L_8398BC_M8X8: BNE $8398D2      ; D0 14 @ file $0198BC
L_8398BE_M8X8: JSL $82823E      ; 22 3E 82 82 @ file $0198BE
L_8398C2_M8X8: JSR $98F7        ; 20 F7 98 @ file $0198C2
L_8398C5_M8X8: JSL $8491BE      ; 22 BE 91 84 @ file $0198C5
L_8398C9_M8X8: LDA $2B          ; A5 2B @ file $0198C9
L_8398CB_M8X8: BEQ $8398D6      ; F0 09 @ file $0198CB
L_8398CD_M8X8: JSR $9924        ; 20 24 99 @ file $0198CD
L_8398D0_M8X8: BRA $8398F0      ; 80 1E @ file $0198D0
L_8398D2_M8X8: JSL $82820A      ; 22 0A 82 82 @ file $0198D2
L_8398D6_M8X8: JSL $8280B4      ; 22 B4 80 82 @ file $0198D6
L_8398DA_M8X8: LDA $0E          ; A5 0E @ file $0198DA
L_8398DC_M8X8: BEQ $8398F0      ; F0 12 @ file $0198DC
L_8398DE_M8X8: RTL              ; 6B @ file $0198DE
L_8398DF_M8X8: JSL $84A51A      ; 22 1A A5 84 @ file $0198DF
L_8398E3_M8X8: LDA $0B          ; A5 0B @ file $0198E3
L_8398E5_M8X8: BNE $8398F0      ; D0 09 @ file $0198E5
L_8398E7_M8X8: JSR $9924        ; 20 24 99 @ file $0198E7
L_8398EA_M8X8: LDA #$78         ; A9 78 @ file $0198EA
L_8398EC_M8X8: JSL $8088A2      ; 22 A2 88 80 @ file $0198EC
L_8398F0_M8X8: DEC $0BDD        ; CE DD 0B @ file $0198F0
L_8398F3_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $0198F3
