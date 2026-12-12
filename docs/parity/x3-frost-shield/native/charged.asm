; Recovered 65C816 code. Review M/X assumptions and indirect tables in logic.json.
; Raw bytes and exact ROM file offsets are retained for every decoded variant.
L_01BAC8_M8X8: LDX $01          ; A6 01 @ file $00BAC8
L_01BACA_M8X8: JMP ($BACD,X)    ; 7C CD BA @ file $00BACA
L_01BAD9_M8X8: LDA #$02         ; A9 02 @ file $00BAD9
L_01BADB_M8X8: STA $01          ; 85 01 @ file $00BADB
L_01BADD_M8X8: LDA #$FF         ; A9 FF @ file $00BADD
L_01BADF_M8X8: STA $10          ; 85 10 @ file $00BADF
L_01BAE1_M8X8: STZ $18          ; 64 18 @ file $00BAE1
L_01BAE3_M8X8: INC $30          ; E6 30 @ file $00BAE3
L_01BAE5_M8X8: STZ $12          ; 64 12 @ file $00BAE5
L_01BAE7_M8X8: INC $0A55        ; EE 55 0A @ file $00BAE7
L_01BAEA_M8X8: INC $1F35        ; EE 35 1F @ file $00BAEA
L_01BAED_M8X8: LDA $09E9        ; AD E9 09 @ file $00BAED
L_01BAF0_M8X8: AND #$70         ; 29 70 @ file $00BAF0
L_01BAF2_M8X8: ORA #$06         ; 09 06 @ file $00BAF2
L_01BAF4_M8X8: STA $11          ; 85 11 @ file $00BAF4
L_01BAF6_M8X8: JSL $018B99      ; 22 99 8B 01 @ file $00BAF6
L_01BAFA_M8X8: STZ $39          ; 64 39 @ file $00BAFA
L_01BAFC_M8X8: LDA #$10         ; A9 10 @ file $00BAFC
L_01BAFE_M8X8: STA $16          ; 85 16 @ file $00BAFE
L_01BB00_M8X8: LDA #$85         ; A9 85 @ file $00BB00
L_01BB02_M8X8: STA $31          ; 85 31 @ file $00BB02
L_01BB04_M8X8: LDA #$E4         ; A9 E4 @ file $00BB04
L_01BB06_M8X8: STA $32          ; 85 32 @ file $00BB06
L_01BB08_M8X8: LDA $0B          ; A5 0B @ file $00BB08
L_01BB0A_M8X8: BMI $01BB25      ; 30 19 @ file $00BB0A
L_01BB0C_M8X8: STZ $1F64        ; 9C 64 1F @ file $00BB0C
L_01BB0F_M8X8: LDA #$68         ; A9 68 @ file $00BB0F
L_01BB11_M8X8: STA $3A          ; 85 3A @ file $00BB11
L_01BB13_M8X8: LDA #$01         ; A9 01 @ file $00BB13
L_01BB15_M8X8: STA $3B          ; 85 3B @ file $00BB15
L_01BB17_M8X8: LDA #$0A         ; A9 0A @ file $00BB17
L_01BB19_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00BB19
L_01BB1D_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00BB1D
L_01BB21_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BB21
L_01BB25_M8X8: REP #$20         ; C2 20 @ file $00BB25
L_01BB27_M16X8: LDA #$FF00       ; A9 00 FF @ file $00BB27
L_01BB2A_M16X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00BB2A
L_01BB2E_M16X8: STA $1A          ; 85 1A @ file $00BB2E
L_01BB30_M16X8: LDA #$0300       ; A9 00 03 @ file $00BB30
L_01BB33_M16X8: STA $1C          ; 85 1C @ file $00BB33
L_01BB35_M16X8: LDA #$0020       ; A9 20 00 @ file $00BB35
L_01BB38_M16X8: STA $1E          ; 85 1E @ file $00BB38
L_01BB3A_M16X8: SEP #$20         ; E2 20 @ file $00BB3A
L_01BB3C_M8X8: LDA #$B4         ; A9 B4 @ file $00BB3C
L_01BB3E_M8X8: STA $3A          ; 85 3A @ file $00BB3E
L_01BB40_M8X8: INC $0A0D        ; EE 0D 0A @ file $00BB40
L_01BB43_M8X8: STZ $30          ; 64 30 @ file $00BB43
L_01BB45_M8X8: LDA #$0C         ; A9 0C @ file $00BB45
L_01BB47_M8X8: STA $02          ; 85 02 @ file $00BB47
L_01BB49_M8X8: LDA #$D8         ; A9 D8 @ file $00BB49
L_01BB4B_M8X8: STA $20          ; 85 20 @ file $00BB4B
L_01BB4D_M8X8: LDA #$BA         ; A9 BA @ file $00BB4D
L_01BB4F_M8X8: STA $21          ; 85 21 @ file $00BB4F
L_01BB51_M8X8: LDA #$0F         ; A9 0F @ file $00BB51
L_01BB53_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00BB53
L_01BB57_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BB57
L_01BB5B_M8X8: LDX $02          ; A6 02 @ file $00BB5B
L_01BB5D_M8X8: JMP ($BB60,X)    ; 7C 60 BB @ file $00BB5D
L_01BB6E_M8X8: JSR $8C24        ; 20 24 8C @ file $00BB6E
L_01BB71_M8X8: BCC $01BB7A      ; 90 07 @ file $00BB71
L_01BB73_M8X8: LDA #$0A         ; A9 0A @ file $00BB73
L_01BB75_M8X8: STA $01          ; 85 01 @ file $00BB75
L_01BB77_M8X8: STZ $02          ; 64 02 @ file $00BB77
L_01BB79_M8X8: RTL              ; 6B @ file $00BB79
L_01BB7A_M8X8: INC $0A28        ; EE 28 0A @ file $00BB7A
L_01BB7D_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00BB7D
L_01BB81_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00BB81
L_01BB85_M8X8: LDA $0F          ; A5 0F @ file $00BB85
L_01BB87_M8X8: BPL $01BBDB      ; 10 52 @ file $00BB87
L_01BB89_M8X8: LDA $13          ; A5 13 @ file $00BB89
L_01BB8B_M8X8: CMP #$01         ; C9 01 @ file $00BB8B
L_01BB8D_M8X8: BNE $01BBDB      ; D0 4C @ file $00BB8D
L_01BB8F_M8X8: REP #$20         ; C2 20 @ file $00BB8F
L_01BB91_M16X8: LDA $08          ; A5 08 @ file $00BB91
L_01BB93_M16X8: JSL $02DF16      ; 22 16 DF 02 @ file $00BB93
L_01BB97_M16X8: SEP #$20         ; E2 20 @ file $00BB97
L_01BB99_M8X8: BCS $01BBB5      ; B0 1A @ file $00BB99
L_01BB9B_M8X8: LDA #$02         ; A9 02 @ file $00BB9B
L_01BB9D_M8X8: STA $02          ; 85 02 @ file $00BB9D
L_01BB9F_M8X8: LDA #$CA         ; A9 CA @ file $00BB9F
L_01BBA1_M8X8: STA $20          ; 85 20 @ file $00BBA1
L_01BBA3_M8X8: LDA #$BA         ; A9 BA @ file $00BBA3
L_01BBA5_M8X8: STA $21          ; 85 21 @ file $00BBA5
L_01BBA7_M8X8: LDA #$0C         ; A9 0C @ file $00BBA7
L_01BBA9_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00BBA9
L_01BBAD_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00BBAD
L_01BBB1_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BBB1
L_01BBB5_M8X8: STZ $1A          ; 64 1A @ file $00BBB5
L_01BBB7_M8X8: STZ $1B          ; 64 1B @ file $00BBB7
L_01BBB9_M8X8: STZ $1C          ; 64 1C @ file $00BBB9
L_01BBBB_M8X8: STZ $1D          ; 64 1D @ file $00BBBB
L_01BBBD_M8X8: LDA #$F0         ; A9 F0 @ file $00BBBD
L_01BBBF_M8X8: STA $1E          ; 85 1E @ file $00BBBF
L_01BBC1_M8X8: STZ $1F          ; 64 1F @ file $00BBC1
L_01BBC3_M8X8: INC $39          ; E6 39 @ file $00BBC3
L_01BBC5_M8X8: LDA #$06         ; A9 06 @ file $00BBC5
L_01BBC7_M8X8: STA $02          ; 85 02 @ file $00BBC7
L_01BBC9_M8X8: LDA #$CE         ; A9 CE @ file $00BBC9
L_01BBCB_M8X8: STA $20          ; 85 20 @ file $00BBCB
L_01BBCD_M8X8: LDA #$BA         ; A9 BA @ file $00BBCD
L_01BBCF_M8X8: STA $21          ; 85 21 @ file $00BBCF
L_01BBD1_M8X8: LDA #$0D         ; A9 0D @ file $00BBD1
L_01BBD3_M8X8: JSL $04B967      ; 22 67 B9 04 @ file $00BBD3
L_01BBD7_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00BBD7
L_01BBDB_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BBDB
L_01BBDF_M8X8: LDA $0F          ; A5 0F @ file $00BBDF
L_01BBE1_M8X8: BMI $01BBED      ; 30 0A @ file $00BBE1
L_01BBE3_M8X8: JSL $04B94A      ; 22 4A B9 04 @ file $00BBE3
L_01BBE7_M8X8: JSL $04BCA2      ; 22 A2 BC 04 @ file $00BBE7
L_01BBEB_M8X8: BRA $01BBF1      ; 80 04 @ file $00BBEB
L_01BBED_M8X8: INC $02          ; E6 02 @ file $00BBED
L_01BBEF_M8X8: INC $02          ; E6 02 @ file $00BBEF
L_01BBF1_M8X8: INC $0A28        ; EE 28 0A @ file $00BBF1
L_01BBF4_M8X8: JSR $8C24        ; 20 24 8C @ file $00BBF4
L_01BBF7_M8X8: BCS $01BBFD      ; B0 04 @ file $00BBF7
L_01BBF9_M8X8: JML $02D636      ; 5C 36 D6 02 @ file $00BBF9
L_01BBFD_M8X8: JSR $BD9E        ; 20 9E BD @ file $00BBFD
L_01BC00_M8X8: LDA #$0A         ; A9 0A @ file $00BC00
L_01BC02_M8X8: STA $01          ; 85 01 @ file $00BC02
L_01BC04_M8X8: STZ $02          ; 64 02 @ file $00BC04
L_01BC06_M8X8: RTL              ; 6B @ file $00BC06
L_01BC07_M8X8: REP #$20         ; C2 20 @ file $00BC07
L_01BC09_M16X8: DEC $3A          ; C6 3A @ file $00BC09
L_01BC0B_M16X8: BNE $01BC25      ; D0 18 @ file $00BC0B
L_01BC0D_M16X8: SEP #$20         ; E2 20 @ file $00BC0D
L_01BC0F_M8X8: LDA #$B4         ; A9 B4 @ file $00BC0F
L_01BC11_M8X8: STA $3A          ; 85 3A @ file $00BC11
L_01BC13_M8X8: STA $30          ; 85 30 @ file $00BC13
L_01BC15_M8X8: LDA #$0A         ; A9 0A @ file $00BC15
L_01BC17_M8X8: STA $01          ; 85 01 @ file $00BC17
L_01BC19_M8X8: STZ $02          ; 64 02 @ file $00BC19
L_01BC1B_M8X8: STZ $0A28        ; 9C 28 0A @ file $00BC1B
L_01BC1E_M8X8: JSR $BD9E        ; 20 9E BD @ file $00BC1E
L_01BC21_M8X8: JSR $BD43        ; 20 43 BD @ file $00BC21
L_01BC24_M8X8: RTL              ; 6B @ file $00BC24
L_01BC25_M16X8: SEP #$20         ; E2 20 @ file $00BC25
L_01BC27_M8X8: STZ $30          ; 64 30 @ file $00BC27
L_01BC29_M8X8: JSL $04CC0E      ; 22 0E CC 04 @ file $00BC29
L_01BC2D_M8X8: BRA $01BBF1      ; 80 C2 @ file $00BC2D
L_01BC2F_M8X8: LDA #$80         ; A9 80 @ file $00BC2F
L_01BC31_M8X8: STA $2C          ; 85 2C @ file $00BC31
L_01BC33_M8X8: JSR $BE34        ; 20 34 BE @ file $00BC33
L_01BC36_M8X8: BNE $01BC63      ; D0 2B @ file $00BC36
L_01BC38_M8X8: BCS $01BC45      ; B0 0B @ file $00BC38
L_01BC3A_M8X8: INC $02          ; E6 02 @ file $00BC3A
L_01BC3C_M8X8: INC $02          ; E6 02 @ file $00BC3C
L_01BC3E_M8X8: LDA #$F0         ; A9 F0 @ file $00BC3E
L_01BC40_M8X8: STA $3A          ; 85 3A @ file $00BC40
L_01BC42_M8X8: JMP $BCE9        ; 4C E9 BC @ file $00BC42
L_01BC45_M8X8: REP #$20         ; C2 20 @ file $00BC45
L_01BC47_M16X8: LDA #$0100       ; A9 00 01 @ file $00BC47
L_01BC4A_M16X8: CMP $1C          ; C5 1C @ file $00BC4A
L_01BC4C_M16X8: BPL $01BC50      ; 10 02 @ file $00BC4C
L_01BC4E_M16X8: STA $1C          ; 85 1C @ file $00BC4E
L_01BC50_M16X8: JSL $02D7C2      ; 22 C2 D7 02 @ file $00BC50
L_01BC54_M16X8: JSL $04BFAE      ; 22 AE BF 04 @ file $00BC54
L_01BC58_M16X8: JSL $04CA30      ; 22 30 CA 04 @ file $00BC58
L_01BC5C_M16X8: JMP $BCE9        ; 4C E9 BC @ file $00BC5C
L_01BC5F_M8X8: DEC $3A          ; C6 3A @ file $00BC5F
L_01BC61_M8X8: BNE $01BC6D      ; D0 0A @ file $00BC61
L_01BC63_M8X8: JSR $BD9E        ; 20 9E BD @ file $00BC63
L_01BC66_M8X8: LDA #$0A         ; A9 0A @ file $00BC66
L_01BC68_M8X8: STA $01          ; 85 01 @ file $00BC68
L_01BC6A_M8X8: STZ $02          ; 64 02 @ file $00BC6A
L_01BC6C_M8X8: RTL              ; 6B @ file $00BC6C
L_01BC6D_M8X8: LDA #$80         ; A9 80 @ file $00BC6D
L_01BC6F_M8X8: STA $2C          ; 85 2C @ file $00BC6F
L_01BC71_M8X8: REP #$30         ; C2 30 @ file $00BC71
L_01BC73_M16X16: LDA $09CC        ; AD CC 09 @ file $00BC73
L_01BC76_M16X16: LSR A            ; 4A @ file $00BC76
L_01BC77_M16X16: LSR A            ; 4A @ file $00BC77
L_01BC78_M16X16: LSR A            ; 4A @ file $00BC78
L_01BC79_M16X16: LSR A            ; 4A @ file $00BC79
L_01BC7A_M16X16: LSR A            ; 4A @ file $00BC7A
L_01BC7B_M16X16: AND #$0003       ; 29 03 00 @ file $00BC7B
L_01BC7E_M16X16: ASL A            ; 0A @ file $00BC7E
L_01BC7F_M16X16: TAX              ; AA @ file $00BC7F
L_01BC80_M16X16: LDA $BAE6,X      ; BD E6 BA @ file $00BC80
L_01BC83_M16X16: STA $1C          ; 85 1C @ file $00BC83
L_01BC85_M16X16: JSL $02D812      ; 22 12 D8 02 @ file $00BC85
L_01BC89_M16X16: LDA $1C          ; A5 1C @ file $00BC89
L_01BC8B_M16X16: BPL $01BC91      ; 10 04 @ file $00BC8B
L_01BC8D_M16X16: JSL $04C07F      ; 22 7F C0 04 @ file $00BC8D
L_01BC91_M16X16: JSL $04BFAE      ; 22 AE BF 04 @ file $00BC91
L_01BC95_M16X16: JSL $04CA30      ; 22 30 CA 04 @ file $00BC95
L_01BC99_M16X16: BRA $01BCE9      ; 80 4E @ file $00BC99
L_01BC9B_M8X8: REP #$20         ; C2 20 @ file $00BC9B
L_01BC9D_M16X8: LDA #$F800       ; A9 00 F8 @ file $00BC9D
L_01BCA0_M16X8: CMP $1C          ; C5 1C @ file $00BCA0
L_01BCA2_M16X8: BMI $01BCA6      ; 30 02 @ file $00BCA2
L_01BCA4_M16X8: STA $1C          ; 85 1C @ file $00BCA4
L_01BCA6_M16X8: SEP #$20         ; E2 20 @ file $00BCA6
L_01BCA8_M8X8: DEC $3A          ; C6 3A @ file $00BCA8
L_01BCAA_M8X8: BEQ $01BCDD      ; F0 31 @ file $00BCAA
L_01BCAC_M8X8: JSL $02D6F8      ; 22 F8 D6 02 @ file $00BCAC
L_01BCB0_M8X8: JSL $04C0F7      ; 22 F7 C0 04 @ file $00BCB0
L_01BCB4_M8X8: LDA $2B          ; A5 2B @ file $00BCB4
L_01BCB6_M8X8: BIT #$03         ; 89 03 @ file $00BCB6
L_01BCB8_M8X8: BNE $01BCDD      ; D0 23 @ file $00BCB8
L_01BCBA_M8X8: BIT #$04         ; 89 04 @ file $00BCBA
L_01BCBC_M8X8: BEQ $01BCDB      ; F0 1D @ file $00BCBC
L_01BCBE_M8X8: STZ $1C          ; 64 1C @ file $00BCBE
L_01BCC0_M8X8: STZ $1D          ; 64 1D @ file $00BCC0
L_01BCC2_M8X8: LDA $09CC        ; AD CC 09 @ file $00BCC2
L_01BCC5_M8X8: AND #$07         ; 29 07 @ file $00BCC5
L_01BCC7_M8X8: BNE $01BCDB      ; D0 12 @ file $00BCC7
L_01BCC9_M8X8: LDA #$00         ; A9 00 @ file $00BCC9
L_01BCCB_M8X8: JSR $BD65        ; 20 65 BD @ file $00BCCB
L_01BCCE_M8X8: REP #$20         ; C2 20 @ file $00BCCE
L_01BCD0_M16X8: LDA #$FD00       ; A9 00 FD @ file $00BCD0
L_01BCD3_M16X8: JSL $018CA4      ; 22 A4 8C 01 @ file $00BCD3
L_01BCD7_M16X8: STA $1A          ; 85 1A @ file $00BCD7
L_01BCD9_M16X8: SEP #$20         ; E2 20 @ file $00BCD9
L_01BCDB_M8X8: BRA $01BCE9      ; 80 0C @ file $00BCDB
L_01BCDD_M8X8: LDA #$0A         ; A9 0A @ file $00BCDD
L_01BCDF_M8X8: STA $01          ; 85 01 @ file $00BCDF
L_01BCE1_M8X8: STZ $02          ; 64 02 @ file $00BCE1
L_01BCE3_M8X8: STA $30          ; 85 30 @ file $00BCE3
L_01BCE5_M8X8: JSR $BD9E        ; 20 9E BD @ file $00BCE5
L_01BCE8_M8X8: RTL              ; 6B @ file $00BCE8
L_01BCE9_M16X16: SEP #$30         ; E2 30 @ file $00BCE9
L_01BCE9_M16X8: SEP #$30         ; E2 30 @ file $00BCE9
L_01BCE9_M8X8: SEP #$30         ; E2 30 @ file $00BCE9
L_01BCEB_M8X8: JSL $02D636      ; 22 36 D6 02 @ file $00BCEB
L_01BCEF_M8X8: LDA $0E          ; A5 0E @ file $00BCEF
L_01BCF1_M8X8: BNE $01BCF9      ; D0 06 @ file $00BCF1
L_01BCF3_M8X8: LDA #$0A         ; A9 0A @ file $00BCF3
L_01BCF5_M8X8: STA $01          ; 85 01 @ file $00BCF5
L_01BCF7_M8X8: STZ $02          ; 64 02 @ file $00BCF7
L_01BCF9_M8X8: LDA $0F          ; A5 0F @ file $00BCF9
L_01BCFB_M8X8: STA $37          ; 85 37 @ file $00BCFB
L_01BCFD_M8X8: RTL              ; 6B @ file $00BCFD
L_01BCFE_M8X8: LDA #$01         ; A9 01 @ file $00BCFE
L_01BD00_M8X8: STA $30          ; 85 30 @ file $00BD00
L_01BD02_M8X8: LDA $0A          ; A5 0A @ file $00BD02
L_01BD04_M8X8: CMP #$21         ; C9 21 @ file $00BD04
L_01BD06_M8X8: BEQ $01BD14      ; F0 0C @ file $00BD06
L_01BD08_M8X8: LDY $39          ; A4 39 @ file $00BD08
L_01BD0A_M8X8: LDA $BAE4,Y      ; B9 E4 BA @ file $00BD0A
L_01BD0D_M8X8: STA $02          ; 85 02 @ file $00BD0D
L_01BD0F_M8X8: STZ $30          ; 64 30 @ file $00BD0F
L_01BD11_M8X8: JMP $BB5B        ; 4C 5B BB @ file $00BD11
L_01BD14_M8X8: JSR $BD9E        ; 20 9E BD @ file $00BD14
L_01BD17_M8X8: BRA $01BD21      ; 80 08 @ file $00BD17
L_01BD19_M8X8: JSL $04D757      ; 22 57 D7 04 @ file $00BD19
L_01BD1D_M8X8: LDA #$08         ; A9 08 @ file $00BD1D
L_01BD1F_M8X8: STA $30          ; 85 30 @ file $00BD1F
L_01BD21_M8X8: SEP #$20         ; E2 20 @ file $00BD21
L_01BD23_M8X8: LDA #$0A         ; A9 0A @ file $00BD23
L_01BD25_M8X8: STA $01          ; 85 01 @ file $00BD25
L_01BD27_M8X8: STZ $02          ; 64 02 @ file $00BD27
L_01BD29_M8X8: RTL              ; 6B @ file $00BD29
L_01BD2A_M8X8: LDA $02          ; A5 02 @ file $00BD2A
L_01BD2C_M8X8: BNE $01BD36      ; D0 08 @ file $00BD2C
L_01BD2E_M8X8: LDA $0A82        ; AD 82 0A @ file $00BD2E
L_01BD31_M8X8: BNE $01BD35      ; D0 02 @ file $00BD31
L_01BD33_M8X8: INC $02          ; E6 02 @ file $00BD33
L_01BD35_M8X8: RTL              ; 6B @ file $00BD35
L_01BD36_M8X8: DEC $0A0D        ; CE 0D 0A @ file $00BD36
L_01BD39_M8X8: DEC $0A55        ; CE 55 0A @ file $00BD39
L_01BD3C_M8X8: DEC $1F35        ; CE 35 1F @ file $00BD3C
L_01BD3F_M8X8: JML $02D933      ; 5C 33 D9 02 @ file $00BD3F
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
