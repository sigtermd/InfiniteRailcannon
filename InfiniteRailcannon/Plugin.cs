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

    public static BoolField BitchMode;
    public static FloatField ChargeRatePerSecond;
    
    public static BoolField MeterStretching;
    public static FloatField MeterStretchRate;

    private static BoolField _elecRailChanges;
    public static FloatField BeamDamageMult;
    
    private static BoolField _malRailChanges;
    public static FloatField ExplosionMultScale;
    public static FloatField UnblockableThreshold;
    
    private void Awake()
    {
        PConfig.SetIconWithURL(IconPath);
        PConfig.displayName = "Infinite Railcannon Config";
        
        var enabler = new BoolField(PConfig.rootPanel, "Enabled", "enabler", true);
        var enabledDiv = new ConfigDivision(PConfig.rootPanel, "enabledDiv");
        BitchMode = new(enabledDiv, "oh look at me i LOOOOVE CHEATINGGGG >:P", "flagAsCheated", false);
        ChargeRatePerSecond = new(enabledDiv, "Over-Charge Rate Per Second", "chargeRatePerSecond", 0.75f);
        
        MeterStretching = new(enabledDiv, "Meter Stretching", "meterStretching", true);
        var meterStretchDiv = new ConfigDivision(enabledDiv, "meterStretchDiv");
        MeterStretchRate = new(meterStretchDiv, "Meter Stretch Rate", "meterStretchRate", 1f);
        
        _elecRailChanges = new(enabledDiv, "Electric Rail Changes", "electricRailChanges", true);
        var elecRailDiv = new ConfigDivision(enabledDiv, "elecRailDiv");
        BeamDamageMult = new(elecRailDiv, "Beam Damage Multiplier", "beamDamageMultiplier", 0.33f);
        
        _malRailChanges = new(enabledDiv, "Mal Rail Changes", "malRailChanges", true);
        var malRailDiv = new ConfigDivision(enabledDiv, "malRailDiv");
        ExplosionMultScale = new(malRailDiv, "Explosion Multiplier Scale", "explosionMultScale", 0.75f);
        UnblockableThreshold = new(malRailDiv, "Expl. Unblockable Threshold", "unblockableThreshold", 5f);
        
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
        MeterStretching .onValueChange += e => meterStretchDiv.interactable = e.value;
        _malRailChanges .onValueChange += e => malRailDiv.interactable = e.value;
        _elecRailChanges.onValueChange += e => elecRailDiv.interactable = e.value;
        
        Logger.LogInfo("[InfiniteRailcannon] SOUND CHECK (everything is normal)");
    }


}