using HarmonyLib;
using JetBrains.Annotations;

namespace InfiniteRailcannon;

[HarmonyPatch(typeof(RailcannonMeter), "Update")]
public class HUDPatches
{
    private const float DefaultWidth = 1f;
    private static bool _subscribed;
    private static RailcannonMeter _instance;

    private static void SetMeters(float value)
    {
        if (!_instance) return;
        
        // i'm hard-coding these indices i don't even care
        var scale = _instance.meters[0].gameObject.transform.localScale;
        scale.y = value * Plugin.MeterStretchRate.value;
        _instance.meters[0].gameObject.transform.localScale = scale;
        
        var altScale = _instance.meters[3].gameObject.transform.localScale;
        altScale.x = value * Plugin.MeterStretchRate.value;
        _instance.meters[3].gameObject.transform.localScale = altScale;
    }

    public static void ResetMeters() => SetMeters(DefaultWidth);
    private static void OnFire() => SetMeters(DefaultWidth);
    
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Update(RailcannonMeter __instance)
    {
        if (Helpers.IsInactive || !Plugin.MeterStretching.value) return;
        
        if (!_instance)
             _instance = __instance;
        
        if (!_subscribed)
        {
            ShootPatch.OnFire += OnFire;
            _subscribed = true;
        }
        
        SetMeters(Helpers.Charge);
    }
}