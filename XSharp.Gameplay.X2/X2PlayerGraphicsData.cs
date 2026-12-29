// Generated metadata only from X2 USA; no tiles or complete ROM bank are embedded.
// Player frame-transfer table $05:9609 and the airborne arm lists at $05:9C58 / $05:9CC1.
namespace XSharp.Gameplay.X2;

internal static class X2PlayerGraphicsData
{
    private static readonly byte[] Metadata = CreateMetadata();
    internal static ReadOnlySpan<byte> Bank05 => Metadata;
    private static byte[] CreateMetadata()
    {
        var bank = new byte[0x8000];
        Convert.FromHexString("E100E100E000ED00F900050111011D012901350141014D015F016B01770183018F019B01A701B301BF01D101E301EF01FB0107021902250237024902AF02BB02EF01FB01070219022502370249025B026D027F028B029D025B026D027F028B029D02C702D302DF02F10203030F030F0321030F030F033303450345035103E000E000E000510363036F03810381036F038D039903A503B103E000B103BD03C903D503E703F303FF0311041D042904350441044D045904650471047D0489049504A104AD04B904C504D104DD04E904F50401050D051905250531056F032502FF03").CopyTo(bank, 0x1609);
        Convert.FromHexString("00").CopyTo(bank, 0x16E9);
        Convert.FromHexString("2000802D00602000822D00E1").CopyTo(bank, 0x16EA);
        Convert.FromHexString("1A00842D006016A0852D00E1").CopyTo(bank, 0x16F6);
        Convert.FromHexString("1E00872D00601AE0882D00E1").CopyTo(bank, 0x1702);
        Convert.FromHexString("20808A2D00601E808C2D00E1").CopyTo(bank, 0x170E);
        Convert.FromHexString("20608E2D00601E60902D00E1").CopyTo(bank, 0x171A);
        Convert.FromHexString("2040922D00601C20942D00E1").CopyTo(bank, 0x1726);
        Convert.FromHexString("1EE0952D006014C0972D00E1").CopyTo(bank, 0x1732);
        Convert.FromHexString("1E00992D006018E09A2D00E1").CopyTo(bank, 0x173E);
        Convert.FromHexString("20609C2D006020609E2D00E1").CopyTo(bank, 0x174A);
        Convert.FromHexString("2060A02D00602060A22D00610260A42D00E2").CopyTo(bank, 0x1756);
        Convert.FromHexString("2080A42D00601E80A62D00E1").CopyTo(bank, 0x1768);
        Convert.FromHexString("1C60A82D00601820AA2D00E1").CopyTo(bank, 0x1774);
        Convert.FromHexString("20A0AB2D00601CA0AD2D00E1").CopyTo(bank, 0x1780);
        Convert.FromHexString("2060AF2D00602060B12D00E1").CopyTo(bank, 0x178C);
        Convert.FromHexString("2060B32D00601E60B52D00E1").CopyTo(bank, 0x1798);
        Convert.FromHexString("2040B72D00601E40B92D00E1").CopyTo(bank, 0x17A4);
        Convert.FromHexString("2020BB2D00601A20BD2D00E1").CopyTo(bank, 0x17B0);
        Convert.FromHexString("1EC0BE2D00601CA0C02D00E1").CopyTo(bank, 0x17BC);
        Convert.FromHexString("2060C22D00602060C42D00610260C62D00E2").CopyTo(bank, 0x17C8);
        Convert.FromHexString("2080C62D00602080C82D00610280CA2D00E2").CopyTo(bank, 0x17DA);
        Convert.FromHexString("20A0CA2D00601EA0CC2D00E1").CopyTo(bank, 0x17EC);
        Convert.FromHexString("2080CE2D00602080D02D00E1").CopyTo(bank, 0x17F8);
        Convert.FromHexString("2080D22D00602080D42D00E1").CopyTo(bank, 0x1804);
        Convert.FromHexString("2080D62D00602080D82D00610280DA2D00E2").CopyTo(bank, 0x1810);
        Convert.FromHexString("20A0DA2D006020A0DC2D00E1").CopyTo(bank, 0x1822);
        Convert.FromHexString("20A0DE2D006020A0E02D006110A0E22D00E2").CopyTo(bank, 0x182E);
        Convert.FromHexString("20A0E32D006020A0E52D006102A0E72D00E2").CopyTo(bank, 0x1840);
        Convert.FromHexString("20C0E72D006020C0E92D006104C0EB2D00E2").CopyTo(bank, 0x1852);
        Convert.FromHexString("2000EC2D00602000EE2D00610400F02D00E2").CopyTo(bank, 0x1864);
        Convert.FromHexString("2040F02D00602040F22D00610440F42D00E2").CopyTo(bank, 0x1876);
        Convert.FromHexString("2080F42D00602080F62D00E1").CopyTo(bank, 0x1888);
        Convert.FromHexString("2080F82D00602080FA2D00610A80FC2D00E2").CopyTo(bank, 0x1894);
        Convert.FromHexString("2000802E00602000822E00610400842E00E2").CopyTo(bank, 0x18A6);
        Convert.FromHexString("2040842E00601E40862E00E1").CopyTo(bank, 0x18B8);
        Convert.FromHexString("2020882E00601C208A2E00E1").CopyTo(bank, 0x18C4);
        Convert.FromHexString("20E08B2E00601EE08D2E00E1").CopyTo(bank, 0x18D0);
        Convert.FromHexString("20C08F2E00601EC0912E00E1").CopyTo(bank, 0x18DC);
        Convert.FromHexString("20A0932E006020A0952E006108A0972E00E2").CopyTo(bank, 0x18E8);
        Convert.FromHexString("2020982E006020209A2E006104209C2E00E2").CopyTo(bank, 0x18FA);
        Convert.FromHexString("20609C2E006014609E2E00E1").CopyTo(bank, 0x190C);
        Convert.FromHexString("20A09F2E006020A0A12E00610AA0A32E00E2").CopyTo(bank, 0x1918);
        Convert.FromHexString("2040A42E00602040A62E00610E40A82E00E2").CopyTo(bank, 0x192A);
        Convert.FromHexString("2020A92E00602020AB2E00611020AD2E00E2").CopyTo(bank, 0x193C);
        Convert.FromHexString("0E20AE2E00600400AF2E00E1").CopyTo(bank, 0x194E);
        Convert.FromHexString("2040AF2E00602040B12E00610440B32E00E2").CopyTo(bank, 0x195A);
        Convert.FromHexString("1C80B32E00601840B52E00E1").CopyTo(bank, 0x196C);
        Convert.FromHexString("20C0B62E006020C0B82E00610AC0BA2E00E2").CopyTo(bank, 0x1978);
        Convert.FromHexString("1C60BB2E00601820BD2E00E1").CopyTo(bank, 0x198A);
        Convert.FromHexString("1AA0BE2E00601240C02E00E1").CopyTo(bank, 0x1996);
        Convert.FromHexString("1860C12E006014E0C22E00E1").CopyTo(bank, 0x19A2);
        Convert.FromHexString("2020C42E00601820C62E00E1").CopyTo(bank, 0x19AE);
        Convert.FromHexString("1EA0C72E00601880C92E00E1").CopyTo(bank, 0x19BA);
        Convert.FromHexString("2000CB2E00601800CD2E00E1").CopyTo(bank, 0x19C6);
        Convert.FromHexString("1E80CE2E00601260D02E00E1").CopyTo(bank, 0x19D2);
        Convert.FromHexString("2080D12E00602080D32E00610280D52E00E2").CopyTo(bank, 0x19DE);
        Convert.FromHexString("20A0D52E00601EA0D72E00E1").CopyTo(bank, 0x19F0);
        Convert.FromHexString("2080D92E00601E80DB2E00E1").CopyTo(bank, 0x19FC);
        Convert.FromHexString("2060DD2E00602060DF2E00610260E12E00E2").CopyTo(bank, 0x1A08);
        Convert.FromHexString("2080E12E00601680E32E00E1").CopyTo(bank, 0x1A1A);
        Convert.FromHexString("20E0E42E006018E0E62E00E1").CopyTo(bank, 0x1A26);
        Convert.FromHexString("2060E82E00601660EA2E00E1").CopyTo(bank, 0x1A32);
        Convert.FromHexString("20C0EB2E00601AC0ED2E00E1").CopyTo(bank, 0x1A3E);
        Convert.FromHexString("2060EF2E00601A60F12E00E1").CopyTo(bank, 0x1A4A);
        Convert.FromHexString("2000F32E00601C00F52E00E1").CopyTo(bank, 0x1A56);
        Convert.FromHexString("20C0F62E006020C0F82E00E1").CopyTo(bank, 0x1A62);
        Convert.FromHexString("1AC0FA2E00601860FC2E00E1").CopyTo(bank, 0x1A6E);
        Convert.FromHexString("2000802C00601200822C00E1").CopyTo(bank, 0x1A7A);
        Convert.FromHexString("1E20832C00601800852C00E1").CopyTo(bank, 0x1A86);
        Convert.FromHexString("1C80862C00601A40882C00E1").CopyTo(bank, 0x1A92);
        Convert.FromHexString("1AE0892C00601A808B2C00E1").CopyTo(bank, 0x1A9E);
        Convert.FromHexString("1C208D2C00601AE08E2C00E1").CopyTo(bank, 0x1AAA);
        Convert.FromHexString("2080902C00601880922C00E1").CopyTo(bank, 0x1AB6);
        Convert.FromHexString("1C00942C00601AC0952C00E1").CopyTo(bank, 0x1AC2);
        Convert.FromHexString("1E60972C00601C40992C00E1").CopyTo(bank, 0x1ACE);
        Convert.FromHexString("1E009B2C006012E09C2C00E1").CopyTo(bank, 0x1ADA);
        Convert.FromHexString("1820FD2D006016A0FE2D00E1").CopyTo(bank, 0x1AE6);
        Convert.FromHexString("20009E2C00602000A02C00E1").CopyTo(bank, 0x1AF2);
        Convert.FromHexString("2000A22C00602000A42C00E1").CopyTo(bank, 0x1AFE);
        Convert.FromHexString("1800A62C00601480A72C00E1").CopyTo(bank, 0x1B0A);
        Convert.FromHexString("1CC0A82C00601080AA2C00E1").CopyTo(bank, 0x1B16);
        Convert.FromHexString("1E80AB2C00601060AD2C00E1").CopyTo(bank, 0x1B22);
        Convert.FromHexString("1460AE2C006010A0AF2C00E1").CopyTo(bank, 0x1B2E);
        Convert.FromHexString("10E0FD2E006010E0FE2E00E1").CopyTo(bank, 0x1B3A);
        // $2A:C218 and $2A:C381 use images 1..4 in flight. Images 0
        // and 1 share a list. Each list uploads two rows to separate pages.
        Convert.FromHexString("1A001A00260032003E00").CopyTo(bank, 0x1C58);
        Convert.FromHexString("08C08A2F806208408B2F80E3").CopyTo(bank, 0x1C72);
        Convert.FromHexString("08C08B2F806208408C2F80E3").CopyTo(bank, 0x1C7E);
        Convert.FromHexString("08C08C2F806208408D2F80E3").CopyTo(bank, 0x1C8A);
        Convert.FromHexString("08C08D2F806208408E2F80E3").CopyTo(bank, 0x1C96);
        // $01:8AF3, first stored shot. Only the five frame pointers
        // and transfer descriptors for preparation and flight are used.
        Convert.FromHexString("18002400360042002A00").CopyTo(bank, 0x1CC1);
        Convert.FromHexString("0A80912F80620820922F80E3").CopyTo(bank, 0x1CD9);
        Convert.FromHexString("0620912F80E2").CopyTo(bank, 0x1CE5);
        Convert.FromHexString("0CA0922F80620C40932F80E3").CopyTo(bank, 0x1CEB);
        Convert.FromHexString("0AE0932F80620C80942F80E3").CopyTo(bank, 0x1CF7);
        Convert.FromHexString("0C40952F80620C00962F80E3").CopyTo(bank, 0x1D03);
        return bank;
    }
}
