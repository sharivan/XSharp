using XSharp.Engine.Content;

namespace XSharp.LevelSandbox;

/// <summary>Full module set shared by the sandbox and its packaged level tests.</summary>
internal static class SandboxContent
{
    internal static IGameContentModule[] CreateModules(bool nativePlayerAnimation = false, bool nativeCameraBounds = false, bool nativeDust = false) =>
    [
        new Enemies.X1.X1EnemiesModule(),
        new Objects.X1.X1ObjectsModule(),
        new Objects.X2.X2ObjectsModule(),
        new Enemies.X2.X2EnemiesModule { EnableAclanda = true },
        new Enemies.X3.X3EnemiesModule(),
        new Gameplay.X2.X2GameplayModule
        {
            EnableNativeDust = nativeDust,
            EnableNativePlayerAnimation = nativePlayerAnimation,
            EnableNativeCameraBounds = nativeCameraBounds
        },
        new Bosses.X1.X1BossesModule(),
        new Bosses.X2.X2BossesModule(),
        new Bosses.X3.X3BossesModule()
    ];
}
