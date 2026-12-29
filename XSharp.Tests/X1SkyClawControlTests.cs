using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SkyClawControlTests
{
    private sealed class Host : IX1SkyClawServices
    {
        public Vector PlayerOrigin { get; set; }=(200,100);
        public Box PlayerHitbox=>PlayerOrigin+new Box(-6,-15,12,30);
        public bool CanCapturePlayer { get; set; }
        public bool OwnsPlayer { get; set; }
        public bool PlayerAlive=>true;
        public bool PlayerFacesRight { get; set; }=true;
        public bool NewPlayerInput { get; set; }
        public bool PlayerSideBlocked { get; set; }
        public int Captures,Releases,Blasts,Deaths;
        public bool Ordinary;
        public bool CapturePlayer(){Captures++;return OwnsPlayer=true;}
        public void PlaceCapturedPlayer(Vector origin,int frame){PlayerOrigin=origin;Assert.InRange(frame,0,1);}
        public void ReleasePlayer(){Releases++;OwnsPlayer=false;}
        public void SpawnBlast()=>Blasts++;
        public void Destroy(bool ordinaryExplosion){Deaths++;Ordinary=ordinaryExplosion;}
    }
    [Theory]
    [InlineData(200,103)] [InlineData(0,97)]
    public void InitialPatrolChoosesThePlayerSideAndStoresNativeOneAndHalfPixelSpeed(int playerX,int expectedX)
    {
        var c=New();var h=new Host{PlayerOrigin=(playerX,0)};
        c.Advance(h);Assert.Equal(new Vector(100,100),c.Origin);
        c.Advance(h);c.Advance(h);Assert.Equal(new Vector(expectedX,100),c.Origin);
        Assert.Equal(expectedX>100?384:-384,c.Horizontal);
    }
    [Theory]
    [InlineData(-5,false)] [InlineData(-4,true)] [InlineData(3,true)] [InlineData(4,false)]
    public void DiveGateUsesTheNativeAsymmetricFourPixelWindow(int dx,bool dives)
    {
        var c=New();var h=new Host{PlayerOrigin=(100+dx,500)};c.Advance(h);c.Advance(h);
        Assert.Equal(dives?2:0,c.Phase);
    }
    [Fact]
    public void PatrolUndoesTheOvershootingStepAtItsNativeAnchorBoundary()
    {
        var c=New();var h=new Host{PlayerOrigin=(500,0)};c.Advance(h);
        for(int i=0;i<43;i++)c.Advance(h);
        Assert.Equal(new Vector(163,100),c.Origin);Assert.Equal(-384,c.Horizontal);
        c.Advance(h);Assert.Equal(FixedSingle.FromSubpixels(161*256+128),c.Origin.X);
    }
    [Fact]
    public void EmergenceMovesOnItsFirstUpdateAndRisesFortyEightPixelsInThirtyTwoUpdates()
    {
        var c=New(true);var h=new Host();
        for(int i=0;i<32;i++)c.Advance(h);
        Assert.Equal(new Vector(100,52),c.Origin);Assert.Equal(0,c.Phase);Assert.Equal(0,c.Subphase);
    }
    [Fact]
    public void DiveAndRetreatRetainTheirDistinctInitializationAndLastMovementUpdates()
    {
        var c=New();SetPhase(c,2);var h=new Host();
        c.Advance(h);Assert.Equal(100,c.Origin.Y.Floor());
        for(int i=0;i<20;i++)c.Advance(h);
        Assert.Equal(140,c.Origin.Y.Floor());
        c.Advance(h);Assert.Equal(4,c.Subphase);
        for(int i=0;i<30;i++)c.Advance(h);
        Assert.Equal(6,c.Subphase);Assert.Equal(140,c.Origin.Y.Floor());
        for(int i=0;i<21;i++)c.Advance(h);
        Assert.Equal(98,c.Origin.Y.Floor());Assert.Equal(0,c.Phase);
    }
    [Theory]
    [InlineData(true,384)] [InlineData(false,-384)]
    public void CapturedCarryUsesTheNamedDirectionAndFifteenNewPressesAllowEscape(bool right,int vx)
    {
        var (c,h)=Captured(right);c.Advance(h);c.Advance(h);
        Assert.Equal(vx,c.Horizontal);Assert.Equal(60,c.Wait);
        for(int i=0;i<8;i++)c.Advance(h);
        Assert.Equal(15,c.StruggleRemaining);
        h.NewPlayerInput=true;
        for(int i=0;i<14;i++)c.Advance(h);
        Assert.Equal(1,c.StruggleRemaining);Assert.Equal(4,c.Subphase);
        c.Advance(h);Assert.Equal(8,c.Subphase);Assert.Equal(30,c.Wait);
        h.NewPlayerInput=false;
        for(int i=0;i<30;i++)c.Advance(h);
        Assert.False(c.Capturing);Assert.Equal(1,h.Releases);Assert.Equal(0,h.Blasts);Assert.Equal(0,h.Deaths);
        Assert.Equal(0,c.Phase);
    }
    [Fact]
    public void TimeoutSpawnsOneDeferredBlastThenReleasesAfterFourUpdatesAndDestroysWithoutAnotherExplosion()
    {
        var(c,h)=Captured();c.Advance(h);c.Advance(h);
        for(int i=0;i<60;i++)c.Advance(h);
        Assert.Equal(1,h.Blasts);Assert.Equal(6,c.Subphase);Assert.True(c.Capturing);
        for(int i=0;i<4;i++)c.Advance(h);
        Assert.True(c.DeathPending);Assert.False(c.Capturing);Assert.Equal(1,h.Releases);
        c.Advance(h);Assert.False(c.Alive);Assert.Equal(1,h.Deaths);Assert.False(h.Ordinary);Assert.Equal(1,h.Blasts);
    }
    [Fact]
    public void CapturedSideCollisionTriggersTheSameBlastPathAndOwnerLossCannotKeepCaptureAlive()
    {
        var(c,h)=Captured();c.Advance(h);c.Advance(h);h.PlayerSideBlocked=true;c.Advance(h);
        Assert.Equal(1,h.Blasts);Assert.Equal(6,c.Subphase);
        h.OwnsPlayer=false;c.Advance(h);Assert.False(c.Capturing);Assert.Equal(0,c.Phase);
    }
    [Fact]
    public void WeaponDeathReleasesItsPlayerAndRequestsTheOrdinaryExplosionOnlyOnce()
    {
        var(c,h)=Captured();c.Advance(h);c.WeaponDeath();Assert.True(c.DeathPending);
        c.Advance(h);c.Advance(h);Assert.Equal(1,h.Deaths);Assert.Equal(1,h.Releases);Assert.True(h.Ordinary);
    }
    [Theory]
    [InlineData(false, false, 410)]
    [InlineData(false, true, 398)]
    [InlineData(true, false, 410)]
    [InlineData(true, true, 398)]
    public void CapturedIntegerAssignmentsKeepPlayerFractionsAndFacingOffset(bool carrierRight, bool playerRight, int x)
    {
        // $87:C6B1 reads the player's direction on each placement. Body
        // motion and the direction chosen for the carrying run are separate.
        var c = new X1SkyClawControl();
        var body = new Vector(FixedSingle.FromSubpixels(404 * 256 + 211), FixedSingle.FromSubpixels(1650 * 256 + 12));
        c.Initialize(body, false, carrierRight);
        SetPhase(c, 2);
        typeof(X1SkyClawControl).GetProperty(nameof(c.Subphase))!.SetValue(c, (byte)4);
        typeof(X1SkyClawControl).GetProperty(nameof(c.Wait))!.SetValue(c, (byte)30);
        var h = new Host
        {
            CanCapturePlayer = true,
            PlayerFacesRight = !playerRight,
            PlayerOrigin = new(FixedSingle.FromSubpixels(404 * 256 + 37), FixedSingle.FromSubpixels(1668 * 256 + 91))
        };
        c.Advance(h);
        Assert.True(c.Capturing);
        h.PlayerFacesRight = playerRight;
        c.Advance(h);
        Assert.Equal(body, c.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(x * 256 + 37), h.PlayerOrigin.X);
        Assert.Equal(FixedSingle.FromSubpixels(1666 * 256 + 91), h.PlayerOrigin.Y);
    }
    [Theory]
    [InlineData(16,false)] [InlineData(17,true)]
    public void CaptureRequiresThePlayerStrictlyMoreThanSixteenPixelsBelowTheBody(int dy,bool captures)
    {
        var c=New();SetPhase(c,2);
        typeof(X1SkyClawControl).GetProperty(nameof(c.Subphase))!.SetValue(c,(byte)4);
        typeof(X1SkyClawControl).GetProperty(nameof(c.Wait))!.SetValue(c,(byte)30);
        var h=new Host{CanCapturePlayer=true,PlayerOrigin=(100,100+dy)};c.Advance(h);
        Assert.Equal(captures,c.Capturing);
    }
    [Theory]
    [InlineData(SkyClawFragmentKind.AmberChip,12)] [InlineData(SkyClawFragmentKind.GrayChip,13)] [InlineData(SkyClawFragmentKind.ClawHalf,14)]
    public void EachFragmentUsesItsOwnImageAndDrawsTwoVelocityValuesOnlyDuringInitialization(SkyClawFragmentKind kind,int image)
    {
        var c=new X1SkyClawFragmentControl();c.Initialize((100,100),kind,0);int draws=0;
        ushort Random(){draws++;return 0;}
        c.Advance(Random,0,0);Assert.Equal(2,draws);Assert.False(c.Visible);Assert.Equal(new Vector(100,100),c.Origin);
        c.Advance(Random,0,0);Assert.Equal(2,draws);Assert.Equal(image,c.Animation.Frame);
        Assert.Equal(new Vector(98,FixedSingle.FromSubpixels(100*256-720)),c.Origin);Assert.True(c.Visible);
        c.Advance(Random,0,0);Assert.False(c.Visible);Assert.Equal(2,draws);
        c.Advance(Random,1000,1000);Assert.False(c.Alive);Assert.Equal(2,draws);
    }
    [Fact]
    public void NativeBlastDamagesOnlyItsFlaggedImagesAndRetiresAtTheEndMarker()
    {
        var c=new X1SkyClawBlastControl();c.Initialize();
        for(int i=0;i<14;i++){Assert.True(c.Damaging);c.Advance();}
        Assert.False(c.Damaging);
        int count=14;while(c.Alive && count++<60)c.Advance();
        Assert.False(c.Alive);Assert.Equal(43,count);
    }
    private static X1SkyClawControl New(bool emerges=false,bool right=true)
    {var c=new X1SkyClawControl();c.Initialize((100,100),emerges,right);return c;}
    private static (X1SkyClawControl,Host) Captured(bool right=true)
    {
        var c=New(false,right);SetPhase(c,2);typeof(X1SkyClawControl).GetProperty(nameof(c.Subphase))!.SetValue(c,(byte)4);
        typeof(X1SkyClawControl).GetProperty(nameof(c.Wait))!.SetValue(c,(byte)30);
        var h=new Host{PlayerOrigin=(100,118),CanCapturePlayer=true};c.Advance(h);
        Assert.True(c.Capturing);Assert.Equal(4,c.Phase);return(c,h);
    }
    private static void SetPhase(X1SkyClawControl c,byte p)=>typeof(X1SkyClawControl).GetProperty(nameof(c.Phase))!.SetValue(c,p);
}
