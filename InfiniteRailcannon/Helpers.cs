using HarmonyLib;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InfiniteRailcannon;

public static class Helpers
{
    // why is it like this
    private const string MainMenuGuid = "b3e7f2f8052488a45b35549efb98d902";
    public static float Charge = 1f;
    private static bool _cheatingFlag;
    
    [HarmonyPatch(typeof(StatsManager), "Awake")]
    public class StatsManagerPatch
    {
        [HarmonyPostfix]
        [UsedImplicitly]
        static void ResetOnLevelLoad()
        {
            Charge = 1f;
            _cheatingFlag = false;
        }
    }

    public static bool IsInactive =>
        SceneManager.GetActiveScene().name == MainMenuGuid || GunControl.Instance?.currentSlotIndex != 4 ||
        Time.timeScale <= 0.1f || WeaponCharges.Instance.raicharge < 5.0f;

    public static void Update()
    {
        if (IsInactive) return;
        
        var dt = Mathf.Min(Time.deltaTime, 0.05f);
        Charge += Plugin.ChargeRatePerSecond.value * dt;
        
        Plugin.logger.LogInfo($"bababooey {Charge}");
        
        if (_cheatingFlag || Plugin.BitchMode.value) return;
        if (StatsManager.Instance) StatsManager.Instance.majorUsed = true;
        _cheatingFlag = true;
    }
}