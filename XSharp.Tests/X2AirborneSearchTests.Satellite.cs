using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // X2 USA $01:C2A5. Independent controls from native_x2_neons_impact.py.
    // The weapon sweep has completed. Neither satellite is being submitted.
    private static X2ArmFlightActor Satellite(bool first, int x, int y) =>
        new((ushort)(first ? 0x1118 : 0x1158), (byte)(first ? 2 : 1), 0x10D8,
            x << 8, y << 8, (short)(first ? 256 : 2048), (short)(first ? 2560 : 256),
            0, 0, 0, 0x66, 502, false);

    [Theory]
    [InlineData(942, 814, 1, 13278, true)]
    [InlineData(942, 814, 9, 13278, true)]
    [InlineData(942, 814, 10, 13294, true)]
    [InlineData(943, 814, 1, 13278, true)]
    [InlineData(944, 814, 1, 7710, false)]
    [InlineData(942, 837, 1, 13810, true)]
    [InlineData(942, 838, 1, 8506, false)]
    public void HiddenSatelliteStillTestsTheSupportAfterSway(int x, int y, byte hp, int expected, bool lethal)
    {
        var support = new X2ContactBox(929, 848, 0, -34, 6, 15, false);
        X2ArmFlightActor[] shots = [Satellite(true, 925, 784), Satellite(false, x, y)];
        Assert.Equal(expected, support.WeaponScan(true, shots, out bool depleted, hp));
        Assert.Equal(lethal, depleted);
    }

    [Fact]
    public void SupportChecksTheReceiverAndWeaponMaskIndependentlyOfSatelliteSubmission()
    {
        var support = new X2ContactBox(929, 848, 0, -34, 6, 15, false);
        var first = Satellite(true, 925, 784);
        var second = Satellite(false, 942, 814);

        Assert.Equal(356, support.WeaponScan(false, [first, second], out bool hit, 1));
        Assert.False(hit);
        Assert.Equal(5346, support.WeaponScan(true, [first, second with { InhibitContact = true }], out hit, 1));
        Assert.False(hit);
        Assert.Equal(10172, support.WeaponScan(true, [first with { Released = true }, second], out hit, 1));
        Assert.True(hit);
        Assert.Equal(13278, support.WeaponScan(true, [first with { Submitted = true }, second with { Submitted = true }], out hit, 1));
        Assert.True(hit);
        Assert.Equal(9420, support.WeaponScan(true, [Satellite(true, 925, 814), second], out hit, 1));
        Assert.True(hit);
    }

    private static X2ReploidWork CheckSatelliteImpact(HangedReploidMotion body, X2AirborneBusterTask task,
        X2ArmFlightWork flight, X2NormalGameplayClock game, ReadOnlySpan<byte> bank, X2ReploidWork previous,
        ref X2ReploidSupport support, ref bool alerted)
    {
        ushort priorX = (ushort)body.Origin.X.Floor();
        Assert.True(previous.Sprite.HasValue);
        Assert.Equal(2, flight.Weapons.Length);
        Assert.False(flight.Weapons[0].Submitted);
        Assert.False(flight.Weapons[1].Submitted);
        Assert.Equal(0, body.Advance(flight.Player.Motion.XRaw >> 8, Approach.Material, checkHangingShots: position =>
        {
            Assert.Equal((929, 217216), (position.X.Floor(), position.Y.RawValue >> 8));
            Assert.True(task.ConfirmSatelliteDepletion(position + HangedReploid.SupportBox, out var address, out var impact));
            Assert.Equal(0x1158, address);
            Assert.Equal(new Vector(934, 814), impact);
            body.QueueHit(HangedReploidHitZone.Support);
        }));
        // Use the immutable flight record as it entered the receiver. The
        // notification changed the next weapon visit only.
        var cost = X2ReploidWork.Hanging((ushort)body.Origin.X.Floor(), (ushort)body.Origin.Y.Floor(),
            game.CameraX, game.CameraY, previous.Sprite.HasValue, previous.Animation, bank, flight.Player,
            ref support, ref alerted, flight.Weapons, beforeSway: priorX);
        Assert.Equal(18278, cost.HandlerMasterCycles);
        var pose = body.Animation;
        Assert.Equal(new X2PlayerAnimationState(pose.Remaining, pose.Flags, (byte)(pose.Frame | 128),
            (ushort)pose.ScriptAddress), cost.Animation);
        return cost;
    }

    private static X2ReploidWork CheckSupportRelease(X2AirborneBusterTask task, X2ArmFlightWork flight,
        X2NormalGameplayClock game, HangedReploidMotion body, X2ReploidWork previous,
        X2ReploidSupport support, ref ulong occupied, ReadOnlySpan<byte> bank)
    {
        Assert.Equal(0, body.Health);
        Assert.Equal(0, body.Step);
        CheckWeaponScan(531, task, flight);
        var origin = body.Origin;
        var released = X2ReploidWork.Unlink((ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
            game.CameraX, game.CameraY, previous.Sprite.HasValue, previous.Animation, bank,
            flight.Player, support, ref occupied, flight.Weapons);
        Assert.Equal(14890, released.HandlerMasterCycles);
        Assert.Equal(0UL, occupied);
        Assert.Equal(0, body.Advance(flight.Player.Motion.XRaw >> 8, Approach.Material));
        Assert.Equal(origin, body.Origin);
        Assert.Equal(8, body.Health);
        Assert.Equal(2, body.Step);
        return released;
    }

    private static void CheckWeaponScan(int t, X2AirborneBusterTask task, X2ArmFlightWork visit)
    {
        int empty = X2MainActorWorkPlanner.BetweenPlayerCalls();
        // The idle nine-slot sweep takes 2,462 master clocks.
        int elapsed = 2462 + X2MainActorWorkPlanner.BetweenPlayerCalls(visit.WeaponHandlers) - empty;
        int expected = t switch
        {
            531 => 4256,
            532 => 4448,
            < 549 => 4266,
            549 => 4580,
            < 562 => 3364,
            _ => 3678
        };
        Assert.Equal(expected, elapsed);
        int count = t < 549 ? 2 : t < 562 ? 1 : 0;
        Assert.Equal(count, visit.Player.Shot.Active35);
        Assert.Equal(count, visit.Player.Arm.Charged7D);
        Assert.Equal(t < 549 ? 6 : t < 562 ? 4 : 0, task.WeaponMask);
    }

    [CartridgeFact]
    public void JumpCommandUsesTheCurrentPlayerDistanceAndDelaysMovement()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        foreach (var (px, clocks) in new[] { (390, 3932), (391, 3914), (644, 3914), (645, 3932), (898, 3932), (899, 3972) })
        {
            var player = initial with { Motion = initial.Motion with { XRaw = px << 8, YRaw = 788 << 8 } };
            var cue = X2ReploidWork.PrepareHop(8, 644, 927, true, false, 686, 682, new(6, 128, 0x85, 0xADD1),
                bank, player, [], out byte step, out bool right);
            Assert.Equal(clocks, cue.HandlerMasterCycles);
            Assert.Equal(10, step);
            Assert.True(right);
            Assert.Null(cue.Sprite);
            Assert.Equal(new X2PlayerAnimationState(5, 128, 0x85, 0xADD1), cue.Animation);
        }
    }

    // Cumulative stamps and state from the paired BSNES studies and the
    // independent CPU prefixes checked in test_x2_neons_hop.py.
    private static void CheckNeonsPrefix(int display, BinaryWriter clocks, BinaryWriter state)
    {
        (string dispatch, string selected) = display switch
        {
            529 => ("193CE263A13C1BF9E3628F9AF5CC89479C614FFECEC81B6E4E92A7371BC3E2EB",
                    "585C5887262B89FF787A6507D44AC938AD304A6299356F38C5E7C15725C206BA"),
            530 => ("22BCBB207093D249B5B36A81756C4B005715B4B6E0299542C4A29D39DEAC05EF",
                    "50BA29DD55AD87447ACA61ED771471E21762FC640217D117796EFC4E8E23B73B"),
            531 => ("ED0A616A3E0B4BBB22FA1A0D8684DAFF7DE0B6A6C200521E1B27C70ADEAB10BC",
                    "926F79D21532B5858E7C30400F09B475C2D862A02B15FA2BF4644D6BDD998672"),
            535 => ("2B3AC1AEBA4608EE22D0DE9EC62C6B6E2002E50552AC7B74EB96800852782C7D",
                    "B89EACD229F2729C1AAD22F010F3BF4D40398A0C3A5976A53CAF7543769D4571"),
            544 => ("A31A61E5F236B166A22C5DF1643EB256A1AFCBEB3410A70089CEB07732C26F1F",
                    "403DEEE82EC412BA2F8E44441D3789158BDD59349A49B1697AA7E9EC32BA3AA3"),
            549 => ("0293E7F24D4757D152FF14487F17B3C7727BA0AECDEE37026BC8AE52FCA4BE3E",
                    "626D607232CC1A571AE223554C686F8DA35D4C28922A16ACB292410680379DCF"),
            554 => ("559BAA8F96ABBB319320B9E9A80021E7E8769B6987E7872FBD06606E64619B9F",
                    "C02B3D3E22AC279D3D9F3CA530CEB48A97D3076C6CB10DADDA18522242D4A675"),
            555 => ("DDFC4002514957434EA59060BDC0CC445A0D39BC77F48B57D95D170495A41936",
                    "BF195F50F4F0A1180592C6A5BD7D6BF229707E0C32B2FD109DDA17A94809A3E8"),
            556 => ("0C06DF0A68762E7283093600CB1E0CB7602D61450F3A747444AF1BB559BE3D85",
                    "AC602C0B8AC7F5DDF6C31167717963335E608ABE8729BFF295BC65B27FE58ED5"),
            557 => ("3AB5624E9401DB1F136B52B7DFA61E5DD10D714F442B6027CA0B1FCFE1B9CBC3",
                    "CDB0355CF7E66CE1530C9ECF8522A61A64D8D08C1146037F513D838C5B2B5E14"),
            562 => ("357917BC3B39EAB270C746A6B7B895B88A358C8452AFBB8CD45B12577632FC68",
                    "777E222819A78E352A128B5E0AFF172390F2014D71C2C1772ECFEFE8CD3F8F75"),
            573 => ("1C4FED644EF2647491940BA7AB019F0807E7F1E0A13F672D7E3B22BEF55CEEC9",
                    "9B745B4F1FF9C759E7F1850230107CB2D66A68A2A0AB5E8C19B5DB6BF9F18DE1"),
            574 => ("13091AE9F58B27C891C81DCC12447ADA2BBF9153BC5B107649180FB9639856BC",
                    "DDEF3C686A883B36F9378930563AD36C584AA4F8456327B9F88F9B63A6CA48B7"),
            575 => ("AF50A98350A387093F25BE818C3254E25FE66A47FEAA041F810AF15E7F8BACF4",
                    "6A37EB0F75500CF151F05367AF0C607894CA38E36DF9F00BA181317B08D249C5"),
            584 => ("2ACC32A44BA1C5FE4A10FCE0C6C32C66E2B6F2AB4793E9B359B6D347A45EE722",
                    "A8CCE44886242AFF9F41DDAAD66B03D260962673599091BCF59EA04D3346DBB3"),
            593 => ("32488AF4D33B2AE0FC557DD785DD17CF690375F95122155884C3A4ACC4F126BC",
                    "891CC3FF60987904FEC6857F4B0371FCCF8ADDF260A56D94093697A81AF12D52"),
            594 => ("A098398702AC0D7EA9EDCEF953A63F6A31D53934EA16CBE6C203DEA5D4132307",
                    "78FD2705BF051F5FEDB7E313F63EEFF5FE53C80670EF298AB9D5D035DCEF366C"),
            597 => ("B6DD4A55673C669C31107EE112BE8F640AC91F3513A5040155F499F15073BF60",
                    "AAE979E7CB0389C922ECDCB49E882ABD709DE629CBE29CDEB46E6088A12E692D"),
            605 => ("F8C9EE5ACD5322D1BBD2333AA0CBABF1FC7F540DD68E936371E10391A3E72634",
                    "4EA07BD695D354C6B5AF67ED414F1AF07340491A0C241040C31074BBD0759C77"),
            606 => ("BA9E4A4A9B53296DC80A56D82510279E2B23EC753CE640D15BBD882BD5701FF3",
                    "4B43341CB935A3B324862CAF15247EA7EBA5434ACDCFD2842E02064FCE16A362"),
            607 => ("B32B7B481513EF87F918A24A36322AEA6B153A4AAEF48851F66E0018FA626E8D",
                    "F304CD2626F482DFFDAC7E62063A8315067A3771A2D7151F06B3B89CCD0ECB80"),
            608 => ("81C63FABF3E5CE328851C98C2108A199AA17B0316EA35C9CA3B80230E34FBA75",
                    "FCB08A93E23BFDFF4F36D5ED5D127AFF96552FB3F2876A017E52F71057A76307"),
            612 => ("2F51991CDDB9BCCD521B433779C5DAB58860E8F8EC1C349FECCADFE4F2F8EF62",
                    "7DAAB6D7B9A07750928136B860C32B4B710255BBB3E8ABA33A93D1DDE5CAE2BC"),
            613 => ("F5219E5F4A1D0A5A2CE5E31AD5641F8273C8BF51C508C559EAE632F2B8DA3F77",
                    "1C07DB423A66E623ECCABEF455809A62E2E388C08FDCB1BD2F3F75F95F848AF0"),
            614 => ("C0A1548B0C3832DDA43D6D868A62704F442088A2C3E6C1480D5F202955855A82",
                    "1E0D2C6299D55330C9565E9C6D43A9333EF1905EECBE741ADFD0704D6C1AD10D"),
            623 => ("F0F43B741DF057D622BE49A52848E6EBD2BA3CDE5F8CC68BF4F1EC3FD0797F64",
                    "EE029A4006CD897BFFB3CBFC29653F1E0A2CC911FB6B1633444C18A4287B43F3"),
            624 => ("269D2185FBBC7755DCCC80073D3BEE69CE0137D471C62D97216590CB947778B6",
                    "480F906AE593EC0849BA05C735D64BB460477177A56680588AB3ED45A6259D35"),
            625 => ("6BE28257D6FF6904437A5C2D3AF0862FC3E1EB17648169000FD4E3F9F02FA39B",
                    "AD6AE24942B6458884CC4C1811F170DFDFEA2CCF80D5350F120AC330C549E795"),
            626 => ("6960F69279EB755251371065D9E8DE82A14DBBAEA6DD291623333379788E1650",
                    "1E87439A6F485B273B9715A0C78BCF78F3B646F1EB5E50496057D72687657FD7"),
            627 => ("F600E2EEC9ABF0657C964D3EDD23206544431AE45391F895C998436FB8AA40D2",
                    "79D8E90ADC4E1A9C6BDC26AB41BAC7D797034601C23D66059D447CBB67EDF4B7"),
            685 => ("841B424E6AED0B4A21E6F2BF1F9F1442A5D75A64B9BE0453E6EFBADCD7F57935",
                    "5C3CA957E1316B2E9675322203E670743D8BA34994DC7C75A12EF1AFB39A47D5"),
            686 => ("2820010D60A9DEE2EEAB361B088833672FF06CB9154535DF00955FBC7E01973B",
                    "A57500B19C3B364207008457CAD637D2E7DC289B30E66501FF7612B22A570961"),
            687 => ("63A39CE3EE3DB01458D9544119734C4E48DD81FFB0025BFE9058AC319D7B7986",
                    "EC2C746C1B6AC8A60927BB57AE1426973A846490DB6DFEB968F1B8F2C2586A30"),
            766 => ("262C98FC4316E8B7C04B30C2BC085777ECBDA9A380A1D57450CAF9CC261E82B6",
                    "6463AAC49827CFCA7576CC1945A233391DEF04AF18C5B237361D126E92F56385"),
            770 => ("D7C74FBA3F9CF6E96B129D1A9BD8FE23348E966A68BB499EEFC61F7F370E2077",
                    "F143D400955A7F6C7767552E1F0E13A1CA65571C85242D873C6FF26AD66EDA56"),
            774 => ("1190F2556F4C71AAE441569A7A5C4A3C28A2C6506DFD1C9CB1C7EF21A0F2E3A7",
                    "3C5A9DDA5321CD3BFCDF98C3422F26705DAF563B248D7E203F8961E05A082A38"),
            775 => ("E2205F8604D8949BB615F435DB192479CE5BFBAD1C6B4A706B92FB34B57C8701",
                    "7EB7CDDE51CF4652EA4A3A31DCAEAAA7B05275D401DA88419FA6FA47601FC9B0"),
            776 => ("20A23EBE99799CCF3DC89901D07D99D5253730B16C99C121E7CFAD9D44E69CA4",
                    "642F5A6732A97D18A8F48E46EEC079A123C5A93473325BA7D8AE3E2CC005C934"),
            777 => ("C48D5767F217F887F90A7BE69F7967B45460B63B06FE5AFBDAEEB9E044811CCE",
                    "5DB7B0B3BCF2318B4FC49451E59779C98817DC4A789B3048CAD91199BF10BF1A"),
            780 => ("57722A68EC0D015C5F8D06EF510CF10F68CFC9DDEDA319BD35A84C9367E8567F",
                    "47A81DA0B7A77AD03458DA7A906C5C8BB2076241EB4E2782C017AF304D244551"),
            782 => ("4496DBBA5B29BE596AC4CFF0DFCC8F7E5653EDEAD4D19F5A70E3CA274D4C3D63",
                    "4488789F1384C642E2C0A5A4171727BB106204A88463BD04AF774FBFE513041C"),
            810 => ("4517C5E16589FA25ADF2E269A383B793F9932FF3C076E38CA079CA4AD124BC06",
                    "FCA337B644BA5C9EAF1E6A420C47C0AB5981583AE1E181CD8D37A0FA00753677"),
            811 => ("354DDDE2C5063BE9BD33EE2071923559D67CC1F608DE8D4E83724F6F6CB31117",
                    "D0A1AC700CDD26473CF7138B1291FD92C027FA71FB6BA471DB633B41442C84A8"),
            813 => ("80F0E846E882566753AF76505E0D9DC293AB2424AC4CA37033952FDF177348FD",
                    "0170086AA380CE29569105665AAD0ED197B197AE70B4539E7AF91AC5889C3624"),
            819 => ("2506CBC7EA04C038B0744352BD48B48E80E40C065E7A61032216E7A367F2FA3C",
                    "2050153F884F2E00DA0CFE1FF1761D17C868D72180BBF584DEB7574FBA629344"),
            820 => ("2C258197728516C566A2CF421ADC607026D2050F973C00499E16783CDA52EC98",
                    "6CDF39B8F6D47BF6AD8FB1DC093DEA506D390B917C49B58FBC28552637D5C9A3"),
            840 => ("6EF4DE12DE7153672BC74FB17FED1F4B24B215CB8B546CAD155EEA042A8A52A6",
                    "7704AB1427C89DB8334FA6337CFCC87B1FD9EDC540D9FF2EFA1EE85AFEC14357"),
            842 => ("4D87F745AF6284DACE4116CDAAB9C1B3DB0CB8CCC5135C11072BBCFD420B51BD",
                    "74A8B69647C346F593B83F39BBD62A12F52BDF0C067649041A405AC01C71C538"),
            844 => ("09F63A8FA8C58CC30F7B3150B0703B2718292D10FB601A26E28A60BECC524162",
                    "FFBCB511741CFE6D22FF7712FF260C907554CAC4170A3018EB71EAF1F0149B39"),
            873 => ("ACA91D58CC65990261041826E6C259C85F8D7CA6F7692C8930DFCF324D23A081",
                    "FE38CAFD92008B80BDE3DBBD9D5D14F8FA5ED16F5F5634905C24BE5DAAEF1C50"),
            917 => ("998046EDF129A7CA8A4C484C084263A4CC98B57DD122DC0AB3D454398E52EC5C",
                    "3CCDB77B9B681861F720A1CC51C600A1377D584E69AADD9B385885BBE001DCDF"),
            _ => throw new ArgumentOutOfRangeException(nameof(display))
        };
        Assert.Equal(dispatch, Convert.ToHexString(SHA256.HashData(((MemoryStream)clocks.BaseStream).ToArray())));
        Assert.Equal(selected, Convert.ToHexString(SHA256.HashData(((MemoryStream)state.BaseStream).ToArray())));
    }
}
