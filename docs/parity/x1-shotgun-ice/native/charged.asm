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
L_83A391_M8X8: LDA $1F49        ; AD 49 1F @ file $01A391
L_83A394_M8X8: BEQ $83A39A      ; F0 04 @ file $01A394
L_83A396_M8X8: LDA #$04         ; A9 04 @ file $01A396
L_83A398_M8X8: STA $01          ; 85 01 @ file $01A398
L_83A39A_M8X8: LDX $01          ; A6 01 @ file $01A39A
L_83A39C_M8X8: JMP ($A39F,X)    ; 7C 9F A3 @ file $01A39C
L_83A3A9_M8X8: LDA #$02         ; A9 02 @ file $01A3A9
L_83A3AB_M8X8: STA $01          ; 85 01 @ file $01A3AB
L_83A3AD_M8X8: LDA #$08         ; A9 08 @ file $01A3AD
L_83A3AF_M8X8: STA $18          ; 85 18 @ file $01A3AF
L_83A3B1_M8X8: LDA $0BB9        ; AD B9 0B @ file $01A3B1
L_83A3B4_M8X8: AND #$70         ; 29 70 @ file $01A3B4
L_83A3B6_M8X8: ORA #$06         ; 09 06 @ file $01A3B6
L_83A3B8_M8X8: STA $11          ; 85 11 @ file $01A3B8
L_83A3BA_M8X8: STZ $30          ; 64 30 @ file $01A3BA
L_83A3BC_M8X8: LDA #$FF         ; A9 FF @ file $01A3BC
L_83A3BE_M8X8: STA $10          ; 85 10 @ file $01A3BE
L_83A3C0_M8X8: LDA #$95         ; A9 95 @ file $01A3C0
L_83A3C2_M8X8: STA $16          ; 85 16 @ file $01A3C2
L_83A3C4_M8X8: LDA #$01         ; A9 01 @ file $01A3C4
L_83A3C6_M8X8: STA $37          ; 85 37 @ file $01A3C6
L_83A3C8_M8X8: LDX $3C          ; A6 3C @ file $01A3C8
L_83A3CA_M8X8: LDA $BE39,X      ; BD 39 BE @ file $01A3CA
L_83A3CD_M8X8: STA $0000        ; 8D 00 00 @ file $01A3CD
L_83A3D0_M8X8: STZ $0001        ; 9C 01 00 @ file $01A3D0
L_83A3D3_M8X8: STZ $0003        ; 9C 03 00 @ file $01A3D3
L_83A3D6_M8X8: LDA $BE3A,X      ; BD 3A BE @ file $01A3D6
L_83A3D9_M8X8: STA $0002        ; 8D 02 00 @ file $01A3D9
L_83A3DC_M8X8: BPL $83A3E1      ; 10 03 @ file $01A3DC
L_83A3DE_M8X8: DEC $0003        ; CE 03 00 @ file $01A3DE
L_83A3E1_M8X8: REP #$20         ; C2 20 @ file $01A3E1
L_83A3E3_M16X8: LDA $0000        ; AD 00 00 @ file $01A3E3
L_83A3E6_M16X8: BIT $10          ; 24 10 @ file $01A3E6
L_83A3E8_M16X8: BVS $83A3EE      ; 70 04 @ file $01A3E8
L_83A3EA_M16X8: EOR #$FFFF       ; 49 FF FF @ file $01A3EA
L_83A3ED_M16X8: INC A            ; 1A @ file $01A3ED
L_83A3EE_M16X8: CLC              ; 18 @ file $01A3EE
L_83A3EF_M16X8: ADC $0BAD        ; 6D AD 0B @ file $01A3EF
L_83A3F2_M16X8: STA $05          ; 85 05 @ file $01A3F2
L_83A3F4_M16X8: LDA $0BB0        ; AD B0 0B @ file $01A3F4
L_83A3F7_M16X8: CLC              ; 18 @ file $01A3F7
L_83A3F8_M16X8: ADC $0002        ; 6D 02 00 @ file $01A3F8
L_83A3FB_M16X8: STA $08          ; 85 08 @ file $01A3FB
L_83A3FD_M16X8: STZ $1A          ; 64 1A @ file $01A3FD
L_83A3FF_M16X8: STZ $1C          ; 64 1C @ file $01A3FF
L_83A401_M16X8: LDA #$C020       ; A9 20 C0 @ file $01A401
L_83A404_M16X8: STA $20          ; 85 20 @ file $01A404
L_83A406_M16X8: LDA #$B049       ; A9 49 B0 @ file $01A406
L_83A409_M16X8: STA $31          ; 85 31 @ file $01A409
L_83A40B_M16X8: SEP #$20         ; E2 20 @ file $01A40B
L_83A40D_M8X8: LDA #$40         ; A9 40 @ file $01A40D
L_83A40F_M8X8: STA $1E          ; 85 1E @ file $01A40F
L_83A411_M8X8: LDA #$FF         ; A9 FF @ file $01A411
L_83A413_M8X8: STA $2F          ; 85 2F @ file $01A413
L_83A415_M8X8: LDA #$00         ; A9 00 @ file $01A415
L_83A417_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A417
L_83A41B_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A41B
L_83A41F_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01A41F
L_83A423_M8X8: LDA #$02         ; A9 02 @ file $01A423
L_83A425_M8X8: STA $01          ; 85 01 @ file $01A425
L_83A427_M8X8: STZ $30          ; 64 30 @ file $01A427
L_83A429_M8X8: LDX $02          ; A6 02 @ file $01A429
L_83A42B_M8X8: JSR ($A446,X)    ; FC 46 A4 @ file $01A42B
L_83A42E_M8X8: JSL $848FCA      ; 22 CA 8F 84 @ file $01A42E
L_83A432_M8X8: JSL $82806E      ; 22 6E 80 82 @ file $01A432
L_83A436_M8X8: BCS $83A43C      ; B0 04 @ file $01A436
L_83A438_M8X8: JML $8280B4      ; 5C B4 80 82 @ file $01A438
L_83A43C_M8X8: STZ $0C25        ; 9C 25 0C @ file $01A43C
L_83A43F_M8X8: DEC $0BDD        ; CE DD 0B @ file $01A43F
L_83A442_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $01A442
L_83A450_M8X8: JSL $848EEA      ; 22 EA 8E 84 @ file $01A450
L_83A454_M8X8: LDA $0F          ; A5 0F @ file $01A454
L_83A456_M8X8: BPL $83A462      ; 10 0A @ file $01A456
L_83A458_M8X8: LDA #$02         ; A9 02 @ file $01A458
L_83A45A_M8X8: STA $02          ; 85 02 @ file $01A45A
L_83A45C_M8X8: LDA #$02         ; A9 02 @ file $01A45C
L_83A45E_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A45E
L_83A462_M8X8: RTS              ; 60 @ file $01A462
L_83A463_M8X8: JSL $8281E8      ; 22 E8 81 82 @ file $01A463
L_83A467_M8X8: REP #$20         ; C2 20 @ file $01A467
L_83A469_M16X8: LDA $1C          ; A5 1C @ file $01A469
L_83A46B_M16X8: CMP #$FA00       ; C9 00 FA @ file $01A46B
L_83A46E_M16X8: BPL $83A475      ; 10 05 @ file $01A46E
L_83A470_M16X8: LDA #$FA00       ; A9 00 FA @ file $01A470
L_83A473_M16X8: STA $1C          ; 85 1C @ file $01A473
L_83A475_M16X8: SEP #$20         ; E2 20 @ file $01A475
L_83A477_M8X8: JSL $8491BE      ; 22 BE 91 84 @ file $01A477
L_83A47B_M8X8: LDA $2B          ; A5 2B @ file $01A47B
L_83A47D_M8X8: AND #$04         ; 29 04 @ file $01A47D
L_83A47F_M8X8: BEQ $83A48F      ; F0 0E @ file $01A47F
L_83A481_M8X8: LDA #$04         ; A9 04 @ file $01A481
L_83A483_M8X8: STA $02          ; 85 02 @ file $01A483
L_83A485_M8X8: LDA #$1E         ; A9 1E @ file $01A485
L_83A487_M8X8: STA $37          ; 85 37 @ file $01A487
L_83A489_M8X8: STZ $1E          ; 64 1E @ file $01A489
L_83A48B_M8X8: STZ $1C          ; 64 1C @ file $01A48B
L_83A48D_M8X8: STZ $1D          ; 64 1D @ file $01A48D
L_83A48F_M8X8: RTS              ; 60 @ file $01A48F
L_83A490_M8X8: DEC $37          ; C6 37 @ file $01A490
L_83A492_M8X8: BNE $83A4A2      ; D0 0E @ file $01A492
L_83A494_M8X8: LDA #$01         ; A9 01 @ file $01A494
L_83A496_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A496
L_83A49A_M8X8: LDA #$10         ; A9 10 @ file $01A49A
L_83A49C_M8X8: STA $1F          ; 85 1F @ file $01A49C
L_83A49E_M8X8: LDA #$06         ; A9 06 @ file $01A49E
L_83A4A0_M8X8: STA $02          ; 85 02 @ file $01A4A0
L_83A4A2_M8X8: JSL $84AB77      ; 22 77 AB 84 @ file $01A4A2
L_83A4A6_M8X8: RTS              ; 60 @ file $01A4A6
L_83A4A7_M8X8: JSR $A508        ; 20 08 A5 @ file $01A4A7
L_83A4AA_M8X8: JSL $848EEA      ; 22 EA 8E 84 @ file $01A4AA
L_83A4AE_M8X8: LDA $2B          ; A5 2B @ file $01A4AE
L_83A4B0_M8X8: AND #$04         ; 29 04 @ file $01A4B0
L_83A4B2_M8X8: BNE $83A4C8      ; D0 14 @ file $01A4B2
L_83A4B4_M8X8: LDA #$08         ; A9 08 @ file $01A4B4
L_83A4B6_M8X8: STA $02          ; 85 02 @ file $01A4B6
L_83A4B8_M8X8: LDA #$02         ; A9 02 @ file $01A4B8
L_83A4BA_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A4BA
L_83A4BE_M8X8: LDA #$FF         ; A9 FF @ file $01A4BE
L_83A4C0_M8X8: STA $2F          ; 85 2F @ file $01A4C0
L_83A4C2_M8X8: STZ $1F          ; 64 1F @ file $01A4C2
L_83A4C4_M8X8: LDA #$40         ; A9 40 @ file $01A4C4
L_83A4C6_M8X8: STA $1E          ; 85 1E @ file $01A4C6
L_83A4C8_M8X8: JSL $84AB77      ; 22 77 AB 84 @ file $01A4C8
L_83A4CC_M8X8: RTS              ; 60 @ file $01A4CC
L_83A4CD_M8X8: JSR $A508        ; 20 08 A5 @ file $01A4CD
L_83A4D0_M8X8: LDA $2B          ; A5 2B @ file $01A4D0
L_83A4D2_M8X8: AND #$04         ; 29 04 @ file $01A4D2
L_83A4D4_M8X8: BEQ $83A4EC      ; F0 16 @ file $01A4D4
L_83A4D6_M8X8: LDA #$06         ; A9 06 @ file $01A4D6
L_83A4D8_M8X8: STA $02          ; 85 02 @ file $01A4D8
L_83A4DA_M8X8: LDA #$01         ; A9 01 @ file $01A4DA
L_83A4DC_M8X8: JSL $848F07      ; 22 07 8F 84 @ file $01A4DC
L_83A4E0_M8X8: STZ $2F          ; 64 2F @ file $01A4E0
L_83A4E2_M8X8: STZ $1E          ; 64 1E @ file $01A4E2
L_83A4E4_M8X8: LDA #$10         ; A9 10 @ file $01A4E4
L_83A4E6_M8X8: STA $1F          ; 85 1F @ file $01A4E6
L_83A4E8_M8X8: STZ $1C          ; 64 1C @ file $01A4E8
L_83A4EA_M8X8: STZ $1D          ; 64 1D @ file $01A4EA
L_83A4EC_M8X8: JSL $84AB77      ; 22 77 AB 84 @ file $01A4EC
L_83A4F0_M8X8: RTS              ; 60 @ file $01A4F0
L_83A4F1_M8X8: JSL $84A51A      ; 22 1A A5 84 @ file $01A4F1
L_83A4F5_M8X8: LDA #$4C         ; A9 4C @ file $01A4F5
L_83A4F7_M8X8: JSL $8088A2      ; 22 A2 88 80 @ file $01A4F7
L_83A4FB_M8X8: JSR $A55B        ; 20 5B A5 @ file $01A4FB
L_83A4FE_M8X8: STZ $0C25        ; 9C 25 0C @ file $01A4FE
L_83A501_M8X8: DEC $0BDD        ; CE DD 0B @ file $01A501
L_83A504_M8X8: JML $8283A3      ; 5C A3 83 82 @ file $01A504
