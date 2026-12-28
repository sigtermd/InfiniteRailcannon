using BepInEx;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using PluginConfig.API;
using PluginConfig.API.Fields;

namespace InfiniteRailcannon;

[BepInPlugin("sigtermd.ultrakill.infiniterailcannon", "InfiniteRailcannon", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    public static readonly ManualLogSource logger = BepInEx.Logging.Logger.CreateLogSource("InfiniteRailcannon");
    private static readonly string IconPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "icon.png");
    private static readonly PluginConfigurator PConfig = PluginConfigurator.Create("Infinite Railcannon", "infiniterailcannon");

    public static FloatField ChargeRatePerSecond;
    
    private void Awake()
    {
        PConfig.SetIconWithURL(IconPath);
        var enabler = new BoolField(PConfig.rootPanel, "Enabled", "enabler", true);
        var enabledDiv = new ConfigDivision(PConfig.rootPanel, "enabledDiv");
        ChargeRatePerSecond = new(enabledDiv, "Over-Charge Rate Per Second", "chargeRatePerSecond", 0.75f);
        
        var harmony = new Harmony("sigtermd.ultrakill.infiniterailcannon");
        if (enabler.value) harmony.PatchAll();
        enabler.onValueChange += e =>
        {
            enabledDiv.interactable = e.value;
            if (e.value)
            {
                harmony.UnpatchSelf();
                harmony.PatchAll();
            }
            else harmony.UnpatchSelf();
        };
        
        Logger.LogInfo("[InfiniteRailcannon] SOUND CHECK (everything is normal)");
    }
}