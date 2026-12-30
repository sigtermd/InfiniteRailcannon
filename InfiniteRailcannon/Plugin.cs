using BepInEx;
using System.IO;
using System.Reflection;
using HarmonyLib;
using PluginConfig.API;
using PluginConfig.API.Fields;

namespace InfiniteRailcannon;

[BepInPlugin("sigtermd.ultrakill.infiniterailcannon", "InfiniteRailcannon", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    private static readonly string IconPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "icon.png");
    private static readonly PluginConfigurator PConfig = PluginConfigurator.Create("Infinite Railcannon", "infiniterailcannon");

    public static BoolField BitchMode;
    public static FloatField ChargeRatePerSecond;
    public static FloatField PitchIncreaseRate;
    public static FloatField JitterIncreaseRate;
    
    public static BoolField MeterStretching;
    public static FloatField MeterStretchRate;

    public static BoolField ElecRailChanges;
    public static FloatField BeamDamageMult;
    
    public static BoolField SDRailChanges;
    public static FloatField SDDamageMult;
    public static FloatField SDSpeedMult;
    
    public static BoolField MalRailChanges;
    public static FloatField ExplosionMultScale;
    public static FloatField UnblockableThreshold;
    
    private void Awake()
    {
        PConfig.SetIconWithURL(IconPath);
        PConfig.displayName = "Infinite Railcannon Config";
        
        var enabler = new BoolField(PConfig.rootPanel, "Enabled", "enabler", true);
        var enabledDiv = new ConfigDivision(PConfig.rootPanel, "enabledDiv");
        enabledDiv.interactable = enabler.value;
        BitchMode = new(enabledDiv, "oh look at me i LOOOOVE CHEATINGGGG >:P", "flagAsCheated", false);
        ChargeRatePerSecond = new(enabledDiv, "Over-Charge Rate Per Second", "chargeRatePerSecond", 0.75f);
        PitchIncreaseRate = new(enabledDiv, "Pitch Increase Rate", "pitchIncreaseRate", 0.15f);
        JitterIncreaseRate = new(enabledDiv, "Jitter Increase Rate", "jitterIncreaseRate", 1f);
        
        MeterStretching = new(enabledDiv, "Meter Stretching", "meterStretching", true);
        var meterStretchDiv = new ConfigDivision(enabledDiv, "meterStretchDiv");
        meterStretchDiv.interactable = MeterStretching.value;
        MeterStretchRate = new(meterStretchDiv, "Meter Stretch Rate", "meterStretchRate", 1f);
        
        ElecRailChanges = new(enabledDiv, "Electric Rail Changes", "electricRailChanges", true);
        var elecRailDiv = new ConfigDivision(enabledDiv, "elecRailDiv");
        elecRailDiv.interactable = ElecRailChanges.value;
        BeamDamageMult = new(elecRailDiv, "Beam Damage Multiplier", "beamDamageMultiplier", 0.33f);
        
        SDRailChanges = new(enabledDiv, "Screwdriver Changes", "sdRailChanges", true);
        var sdRailDiv = new ConfigDivision(enabledDiv, "sdRailDiv");
        sdRailDiv.interactable = SDRailChanges.value;
        SDDamageMult = new(sdRailDiv, "Screwdriver Dmg Multiplier", "sdDamageMult", 0.5f);
        SDSpeedMult = new(sdRailDiv, "Screwdriver Velocity Multiplier", "sdSpeedMult", 100f);
        
        MalRailChanges = new(enabledDiv, "Mal Rail Changes", "malRailChanges", true);
        var malRailDiv = new ConfigDivision(enabledDiv, "malRailDiv");
        malRailDiv.interactable = MalRailChanges.value;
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
        MeterStretching.onValueChange += e =>
        {
            meterStretchDiv.interactable = e.value;
            HUDPatches.ResetMeters();
        };
        MalRailChanges .onValueChange += e =>
        {
            malRailDiv.interactable = e.value;
            Helpers.ResetSpecificPitch(2);
        };
        SDRailChanges  .onValueChange += e =>
        {
            sdRailDiv.interactable = e.value;
            Helpers.ResetSpecificPitch(1);
        };
        ElecRailChanges.onValueChange += e =>
        {
            elecRailDiv.interactable = e.value;
            Helpers.ResetSpecificPitch(0);
        };
        
        Logger.LogInfo("[InfiniteRailcannon] SOUND CHECK (everything is normal)");
    }
}