"""Only reviewed gameplay ranges from XSharp.Tests, with digests read from the tests."""

import re

# Each entry names a test method and the exact LoROM slices reviewed in it.
# A+B denotes a hexadecimal start plus a decimal byte count. A-B uses a
# hexadecimal exclusive end when the test's local hash helper takes an end.
# @ offsets are measured from the first ROM byte, after any copier header.
# Assets, image sequences and command selectors are outside this supplement.
REVIEWED = {
    "ElectricDischarge": ("X1", "MandrillEmitterMotionContactAndAnimationMatchTheReviewedRevision",
        "87FCE7-87FD4F 87BBBE-87BC8B 87FDC7-87FED5 87F5FF-87F796"),
    "Godkarmachine": ("X3", "DispatchAndReceiverMatchTheSuppliedGame",
        "078AA3+816 058E14+1418 32F2E9+1101 089A28+704"),
    "NativeLevelAnimation": ("X2", "GatorTimerAndPaletteDirectoryMatchTheReviewedX2Source",
        "@25DB0+116 @371A0+24"),
    "PressDisposer": ("X3", "EventAndProjectileDispatchReachTheReviewedControllers",
        "13C5FD+3247 08CEFD+1444 05B159+129 32F73A+165 06CE57+106"),
    "ThunderSlimer": ("X1", "SourceMatchesTheReviewedRoomProjectilesAndResistanceRows",
        "84AE3D-84B8A2 81B49C-81B50C 83A8BD-83AB56 82F942-82F9DA 84C169-84C1B0"),
    "VileMkII": ("X3", "DispatchAndReceiverMatchTheSuppliedGame",
        "079474+812 05AB30+1577 05A2D2+2142 05B523+586 39AE36+1310"),
    "VoltKurageil": ("X3", "DispatchAndReceiverMatchTheSuppliedGame",
        "3CB5FD+2258 08CC01+766 06C92C+104 06D417+82"),
    "X1FlameMammothControl": ("X1", "DispatchControlAndMarkerReceiptsMatchThePinnedRevision",
        "8791A7+1517 878637+638"),
    "X1FlamePillarReview": ("X1", "ReturnIntegratorAndWholePixelResetMatchReviewedSource",
        "82825D+32 87BECE+37"),
    "X1KuwangerChildren": ("X1", "SourceCoversPoolSelectionTrailAlternationLaunchCatchAndPriorEndCue",
        "87F3C0+106 83AB58+274 878D79+24 878E15+39 878C23+22"),
    "X1MoleBorerReview": ("X1", "BodyTerrainResistanceAndBurstsUseTheReviewedX1Revision",
        "83BF44+403 86CE79+10 86F06D+30 84A4C6+83 83C0D7+688 86CE83+120 86EFB9+30"),
    "X1Rangda": ("X1", "RoomPartsAttacksAndMapCommandsMatchX1Usa",
        "88A985+1158 88AE0B+1035 88B216+572 88B452+567 888000+60"),
    "X1StormEagleControl": ("X1", "X1StormEagleRoomDispatchDecisionWeightsAndMarkersMatchTheSuppliedRevision",
        "87FD4F+120 87D85C+1591"),
    "X2BarrierAttackerReview": ("X2", "BarrierAttackerReviewedSourceMatchesTheLocalRevision",
        "03A859+564 06D29B+101 06F40A+38 06F5D1+38"),
    "X2BubbleCrabProjectile": ("X2", "DispatchAndAllThreeDestinationSlotsMatchSource",
        "07E5F0-07E837 04A9DA-04AB66"),
    "X2BubbleCrabWater": ("X2", "MovementProgramTablesAndBodyDescriptorsMatchTheUsaRevision",
        "089445+87 08C029+40 08C0B2+45 08C12D+68 01EBBE+55 04D971-04DA33 06EA09+80"),
    "X2CrystalSnailProjectile": ("X2", "SourceDispatchAndAllFourVectorPairsMatch",
        "02D9AD-02DC2D 01CEAE-01D070 07BEC7-07BF19"),
    "X2CrystalSnailShell": ("X2", "SuppliedUsaProgramAndBothContactDescriptorsArePinned",
        "02DC2D-02DD9F"),
    "X2MagnaCentipedeTail": ("X2", "UsaSourceCoversAllocationDispatchAndOffsets",
        "04B452-04B47E 04D018-04D592 06E082-06E0B8"),
    "X2MorphMothProjectile": ("X2", "ProjectileCodeAndReceiverThreeMatchTheSuppliedRevision",
        "29C7BA-29C95B 03AF39-03AFE7 03B227-03B298 03B2D1-03B309"),
    "X2MorphMothThread": ("X2", "SourceConfirmsProjectionCallsThreadDispatchAndLinkDescriptors",
        "03B309+91 03B3FF+173 03E768+464 06E6C4+42 03AE1C+225 03B0DF+118"),
    "X2OverdriveBladeControl": ("X2", "BothEmissionsReachTheReviewedProjectileAndAnimationPrograms",
        "08F55A+137 08FB06+582 06E0B8+20"),
    "X2OverdriveOstrichControl": ("X2", "BodyDispatchAndActionTablesMatchTheSupportedRevision",
        "08E6F9+644 08E97D+2005 08F152+1404 06CF06+90"),
    "X2OverdriveRocketControl": ("X2", "EventDispatchMovementAndPlayerCommandsMatchTheReviewedRevision",
        "29F083+7 00FC0A+2 00FD90+5 01CA9A+683 06D4F1+8 00D919+202 08CC7F+203 00D228+40 00E26D+30 08DFA9+34 00DDE0+29 00E135+49 08E10B+91 08B3B6+132 08A73E+98"),
    "X2OverdriveRunnerControl": ("X2", "RunnerLogicAnimationWindowAndRocketTransitionMatchTheSupportedSource",
        "08F152+665 08F538+34 08F625+31 00D859+44 00D98D+86 01CC95+92"),
    "X2WheelGatorProjectile": ("X2", "UsaSourceCoversAllRolesAndSwallowedColumns",
        "03E2C2+1190 06E131+52 03C043+96 01F068+208"),
    "X2WireSpongeControl": ("X2", "BodyAndDecisionTablesMatchTheSuppliedRevision",
        "049A29+4005 06C989+93"),
    "X2GreenhousePlatform": ("X2", "X2GreenhousePlatformUsesTheReviewedProgramAndPhysicalDescriptor",
        "02B816-02B945 00D228-00D250 00E26D-00E28B 08CC7F-08CD4D 08D651-08D685 0898EE-08990A"),
    "X2WireSpongeHook": ("X2", "SourcePinsSlotHandlersAndCollisionGeometry",
        "03D5C9-03DA27 03ECBE-03EFFC 06DF2E-06DF4C"),
    "X2WireSpongeProjectile": ("X2", "SuppliedRevisionMatchesProjectilesGrowthAimingAndDamage",
        "03DA27+801 03EFFC+496 0481C1+369 06B332+260 06DF3D+187 06EA59+128"),
    "X3BlizzardBeamControl": ("X3", "LocalRevisionMatchesTheBeamAndItsLinkedEffects",
        "089D47+53 089E73+612 06EE73+22 01D025+312"),
    "X3BlizzardFragmentControl": ("X3", "FragmentTablesDispatchAndMovementMatchTheReviewedRevision",
        "089E3C+55 02D9C0+91 00F57D+2 00F67C+5 02FD2B+200 06DAE6+32 02D58A+33 02D636+37 02D6F8+33 02D78E+52"),
    "X3BlizzardIceControl": ("X3", "AllocationMotionRetirementAndCollisionMatchTheSupportedRevision",
        "03CE2F+115 089CE6+97 089D7C+247 089F4E+29 06EE55+44"),
    "X3BlizzardMovementControl": ("X3", "MovementEffectFactoriesClocksAndAnchorsMatchTheLocalSource",
        "03CDB1+87 01CFC2+99 02DF8A+108 02F35B+20 06D9FA+6"),
    "X3GravityBeetleFieldControl": ("X3", "FieldDispatchMotionEffectHitboxesAndPullMatchTheSupportedRevision",
        "13F920+89 08A5BE+73 08A64A+32 08A70B+87 08A7A1+41 04DBC6+122 06EF27+41"),
    "X3HornetVolleyControl": ("X3", "DispatchMarkersReceiverAndAllReachableLaunchVectorsMatchTheSuppliedSource",
        "39A003+32 39A1DA+54 08A1A4+327 08A4F1+54 06EE89+20"),
    "X3SnowRiderReview": ("X3", "SnowRiderIceUsesSeparateStartupButSharesTheBeamEscapeWindow",
        "07DE93+54 07E10A+94 02D8DE+31 08BC6B+17 08BCFD+34 02D933+13 02D7F3+30 04CB31+57 04CD6A+210 08BC7C+107 08BDDF+20 04C0F7+37 04C126+184 04C1E5+92 04C4F7+92 08BD1F+47 06D0FF+10 08BD45+48 08BD75+71 07DFD4+111 07E168+42 02DF8A+112 02F35B+34 07DF91+67 07E0B6+38 08BDBC+35 08BE04+15 02FD2B+200 06DAE6+32 08BE57+31 02D636+41"),
    "X3ToxicSeahorsePalette": ("X3", "BothRoomsBindTheTwoRowsAndUseTheSameConvergenceHelper", "02E016+164"),
    "X3ToxicSeahorseProjectileControl": ("X3", "SlotsScriptsDescriptorsAndProjectileReceiverMatchTheReference",
        "39A559+1323 06EF50+36 06E18E+128 13E9DC+139"),
    "X3WindTurbineReview": ("X3", "X3WindTurbineSourcePinsHousingReceiverAndBuffaloForegroundRuns",
        "07E1BB+126 07E243+59 07E2B4+32"),
}


def reviewed_ranges(source, method, spec, origin):
    """Read the reviewed assertion forms only. No hashes outside this test can supply a match."""
    start = re.search(r"\bpublic\s+(?:static\s+)?void\s+" + re.escape(method) + r"\s*\(\s*\)\s*{", source)
    if not start:
        raise ValueError(f"{origin}: missing reviewed method {method}")
    # The reviewed methods use a four-space closing brace. A single line is
    # also accepted. Limit the search even if a later test uses the same data.
    tail = source[start.end():]
    body = re.split(r"(?m)^    }|^    (?:public|private|internal) ", tail, maxsplit=1)[0]
    if "\n" not in body.strip():
        body = body.split("}", 1)[0]
    body = re.sub(r"\s+", "", re.sub(r"//[^\n]*|/\*.*?\*/", "", body, flags=re.S))
    digest = r'"([0-9a-fA-F]{64})"'
    for pair in spec.split():
        left, right = re.split(r"[+-]", pair)
        address = int(left.removeprefix("@"), 16)
        length = int(right, 16) - address if "-" in pair else int(right)
        number = int(right, 16) if "-" in pair else length
        a = f"0x0*{address:X}"
        b = f"(?:0x0*{number:X}|{number})"
        patterns = [rf'(?:Check|Verify|Match)?\({a},{b},{digest}\)',
                    rf'Assert\.Equal\({digest},(?:Hash|Digest)\({a},{b}\)\)',
                    rf'Assert\.Equal\({digest},Convert\.ToHexString\(SHA256\.HashData\(\w+\.Read\({a},{b}\)\)\)\)']
        if "-" in pair:
            patterns.append(rf'Assert\.Equal\({digest},Convert\.ToHexString\(SHA256\.HashData\(\w+\.Read\({a},{b}-{a}\)\)\)\)')
        matches = [m.group(1).lower() for pattern in patterns for m in re.finditer(pattern, body, re.I)]
        if len(matches) != 1:
            raise ValueError(f"{origin}: expected a single reviewed assertion for {method} {pair}")
        if left.startswith("@"):
            if address < 0 or address + length > 0x400000:
                raise ValueError(f"{origin}: out-of-range LoROM offset {pair}")
            address = (address // 0x8000) << 16 | 0x8000 | address % 0x8000
        yield address, length, matches[0]


def managed_ranges(root):
    for name, (game, method, spans) in REVIEWED.items():
        path = f"XSharp.Tests/{name}Tests.cs"
        source = (root / path).read_text(encoding="utf-8-sig")
        for address, length, digest in reviewed_ranges(source, method, spans, path):
            yield game, address, length, digest, path
