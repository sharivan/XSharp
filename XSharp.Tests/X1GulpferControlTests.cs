using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1GulpferControlTests
{
    private sealed class Host : IX1GulpferServices
    {
        public Vector PlayerOrigin {get;set;}=new(200,200);
        public Box PlayerHitbox=>PlayerOrigin+new Box(-8,-15,16,30);
        public bool Available=true;
        public bool CanCapturePlayer=>Available && !OwnsPlayer;
        public bool OwnsPlayer {get;set;}
        public bool JumpPressed {get;set;}
        public bool HorizontalHeld {get;set;}
        public bool Hidden;
        public int Pulls,RandomCalls,Damage,Cues,Releases;
        public byte Tile=0x0D,Roll=0;
        public List<(bool Rising,int Offset)> Bubbles=[];
        public bool CapturePlayer(){OwnsPlayer=true;return true;}
        public void SuctionPlayer(Vector delta){Pulls++;PlayerOrigin+=delta;}
        public void PlaceCapturedPlayer(Vector origin,bool swallowed){PlayerOrigin=origin;Hidden=swallowed;}
        public void ReleasePlayer(){if(OwnsPlayer)Releases++;OwnsPlayer=Hidden=false;}
        public void DamagePlayer(int damage)=>Damage+=damage;
        public void DeathSound()=>Cues++;
        public void EmitBubble(bool rising,int offset)=>Bubbles.Add((rising,offset));
        public byte NextRandom(){RandomCalls++;return Roll;}
        public byte Terrain(ushort x,ushort y)=>Tile;
    }
    private static (X1GulpferControl Fish,Host Host) Open(bool available=false)
    {
        var fish=new X1GulpferControl();var host=new Host{Available=available};fish.Initialize((100,200));
        for(int i=0;i<30;i++)fish.Advance(host);
        Assert.Equal(4,fish.Phase);Assert.True(fish.BubbleActive);
        return(fish,host);
    }
    private static (X1GulpferControl Fish,Host Host) Swallow()
    {
        var(fish,host)=Open(true);host.PlayerOrigin=fish.Origin+(16,0);
        fish.Advance(host);Assert.True(host.OwnsPlayer);Assert.Equal(4,fish.Subphase);
        for(int i=0;i<100 && !fish.Swallowed;i++)fish.Advance(host);
        Assert.True(fish.Swallowed);Assert.True(host.Hidden);Assert.Equal(1,host.RandomCalls);
        return(fish,host);
    }
    [Theory]
    [InlineData(true,115.5)] [InlineData(false,85.5)]
    public void InitialDriftIsExactlyThirtyHalfPixelMovesAndThenAllocatesTheAnchoredBubble(bool right,double expectedX)
    {
        var fish=new X1GulpferControl();var host=new Host{Available=false,PlayerOrigin=right?new(500,200):new(0,200)};
        fish.Initialize((100.5,200.75));
        for(int i=0;i<29;i++)fish.Advance(host);
        Assert.Equal(2,fish.Phase);Assert.Empty(host.Bubbles);
        fish.Advance(host);Assert.Equal(new Vector(expectedX,200.75),fish.Origin);
        Assert.Equal(new[]{(false,0)},host.Bubbles);Assert.Equal(0,host.RandomCalls);
    }
    [Theory]
    [InlineData(true,95,true)] [InlineData(true,96,false)]
    [InlineData(false,-96,true)] [InlineData(false,-97,false)]
    public void SuctionRetainsTheAsymmetricNativeHorizontalBoundaries(bool right,int delta,bool pulls)
    {
        var fish=new X1GulpferControl();var host=new Host{PlayerOrigin=right?new(500,200):new(0,200),Available=false};
        fish.Initialize((200,200));for(int i=0;i<30;i++)fish.Advance(host);
        host.Available=true;host.PlayerOrigin=fish.Origin+(delta,0);fish.Advance(host);
        Assert.Equal(pulls?1:0,host.Pulls);Assert.False(host.OwnsPlayer);
    }
    [Fact]
    public void CaptureSuspendsOnceThenSwallowsAndDealsSilentPeriodicDamageEvery180Updates()
    {
        var(fish,host)=Swallow();Assert.Equal(new[]{(false,0),(true,16)},host.Bubbles);
        Assert.Equal(new Box(-20,-23,40,46),fish.Hitbox);
        for(int i=0;i<179;i++)fish.Advance(host);
        Assert.Equal(0,host.Damage);fish.Advance(host);Assert.Equal(2,host.Damage);
        Assert.Equal(1,host.RandomCalls);Assert.Equal(0,host.Cues);
    }
    [Fact]
    public void FiveJumpStrugglesUseOwnDeathAnimationReleasePlayerAndEmitOnlyOneDeathCue()
    {
        var(fish,host)=Swallow();
        for(int press=0;press<5;press++)
        {
            host.JumpPressed=true;fish.Advance(host);host.JumpPressed=false;
            Assert.Equal(8-press*2,fish.Health);
            if(press<4)
            {
                int updates=0;while(fish.Subphase==4 && updates++<100)fish.Advance(host);
                Assert.Equal(0,fish.Subphase);
            }
        }
        Assert.True(fish.Dying);Assert.False(host.OwnsPlayer);Assert.Equal(1,host.Cues);Assert.Equal(1,host.Releases);
        for(int i=0;i<200 && fish.Alive;i++)fish.Advance(host);
        Assert.False(fish.Alive);Assert.Equal((true,0),host.Bubbles.Last());Assert.Equal(1,host.Cues);
    }
    [Fact]
    public void WeaponDeathDuringMouthAnimationRestoresSuspendedStateAndDrawsRngOnlyOnce()
    {
        var(fish,host)=Open(true);host.PlayerOrigin=fish.Origin+(16,0);fish.Advance(host);
        Assert.True(host.OwnsPlayer);fish.WeaponDamage(host,0);fish.WeaponDamage(host,0);
        Assert.True(fish.Dying);Assert.Equal(1,fish.Animation.Frame);Assert.Equal(1,host.RandomCalls);
        Assert.Equal(1,host.Cues);Assert.False(host.OwnsPlayer);
    }
    [Theory]
    [InlineData(0x0D,true)] [InlineData(0x0E,false)] [InlineData(0,false)]
    public void RoamingUpwardMotionRequiresTheOriginalWaterProbe(byte tile,bool movesUp)
    {
        var(fish,host)=Open();for(int i=0;i<180;i++)fish.Advance(host);Assert.Equal(6,fish.Phase);
        host.Tile=tile;host.PlayerOrigin=fish.Origin+(0,-100);var before=fish.Origin;fish.Advance(host);
        Assert.Equal(before+(0,movesUp?-.5:0),fish.Origin);Assert.Equal(0,host.RandomCalls);
    }
    [Fact]
    public void UnavailablePlayerCannotBePulledAndLostOwnershipCannotLeaveAnInvisiblePlayer()
    {
        var(fish,host)=Open();host.PlayerOrigin=fish.Origin+(16,0);fish.Advance(host);Assert.Equal(0,host.Pulls);
        host.Available=true;fish.Advance(host);Assert.True(host.OwnsPlayer);
        host.OwnsPlayer=false;host.Available=false;fish.Advance(host);Assert.False(fish.Capturing);Assert.False(host.Hidden);
        Assert.Equal(1,host.RandomCalls);
    }
    [Fact]
    public void BothBubbleProgramsHaveOwnImagesAndRisingBubblesEndOutsideWaterOrTheDrawWindow()
    {
        var bubble=new X1GulpferBubbleControl();bubble.Initialize((100,100),false);
        Assert.Equal(0,bubble.Animation.Frame);bubble.Advance(false,(_,_)=>0x0D,0,0);Assert.False(bubble.Alive);
        bubble.Initialize((100,100),true);Assert.Equal(7,bubble.Animation.Frame);
        bubble.Advance(false,(_,_)=>0x0E,0,0);Assert.True(bubble.Alive);Assert.Equal(new Vector(100,99),bubble.Origin);
        bubble.Advance(false,(_,_)=>0,0,0);Assert.False(bubble.Alive);
        bubble.Initialize((500,100),true);bubble.Advance(false,(_,_)=>0x0D,0,0);Assert.False(bubble.Alive);
    }
    [Theory]
    [InlineData(0,false)] [InlineData(1,true)]
    public void RoamingConsumesRngOnlyAfterFourThirtyUpdateSegments(byte roll,bool reopens)
    {
        var(fish,host)=Open();for(int i=0;i<180;i++)fish.Advance(host);
        host.PlayerOrigin=fish.Origin+(300,0);host.Roll=roll;
        for(int i=0;i<120;i++)fish.Advance(host);Assert.Equal(0,host.RandomCalls);
        fish.Advance(host);Assert.Equal(1,host.RandomCalls);Assert.Equal(reopens,(fish.Phase==4));
    }
}
