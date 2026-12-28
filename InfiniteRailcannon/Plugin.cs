using BepInEx;

namespace InfiniteRailcannon;

[BepInPlugin("sigtermd.ultrakill.infiniterailcannon", "InfiniteRailcannon", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("[InfiniteRailcannon] SOUND CHECK (everything is normal)");
    }
}