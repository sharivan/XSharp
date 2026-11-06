namespace XSharp.Engine.Entities;

/// <summary>Optional simulation phases around player control and completed player motion.</summary>
public interface IPlayerUpdateObserver
{
    void BeforePlayerUpdate(Player player);
    void AfterPlayerMotion(Player player);
}
