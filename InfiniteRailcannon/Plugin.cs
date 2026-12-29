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
    public static BoolField MeterStretching;
    public static FloatField MeterStretchRate;
    
    private void Awake()
    {
        PConfig.SetIconWithURL(IconPath);
        PConfig.displayName = "Infinite Railcannon Config";
        var enabler = new BoolField(PConfig.rootPanel, "Enabled", "enabler", true);
        var enabledDiv = new ConfigDivision(PConfig.rootPanel, "enabledDiv");
        var meterStretchDiv = new ConfigDivision(PConfig.rootPanel, "meterStretchDiv");
        ChargeRatePerSecond = new(enabledDiv, "Over-Charge Rate Per Second", "chargeRatePerSecond", 0.75f);
        MeterStretching = new(enabledDiv, "Meter Stretching", "meterStretching", true);
        MeterStretchRate = new(meterStretchDiv, "Meter Stretch Rate", "meterStretchRate", 1f);
        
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
        MeterStretching.onValueChange += e => meterStretchDiv.interactable = e.value;
        
        Logger.LogInfo("[InfiniteRailcannon] SOUND CHECK (everything is normal)");
    }
}