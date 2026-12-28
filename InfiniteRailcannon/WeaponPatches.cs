using HarmonyLib;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InfiniteRailcannon;

internal static class Helpers
{
    private const string MainMenuGuid = "b3e7f2f8052488a45b35549efb98d902";
    public static float Charge = 1f;

    private static bool IsInactive =>
        SceneManager.GetActiveScene().name == MainMenuGuid || GunControl.Instance?.currentSlotIndex != 4 ||
        Time.timeScale <= 0.1f || WeaponCharges.Instance.raicharge < 5.0f;

    public static void Update()
    {
        if (IsInactive) return;
        
        var dt = Mathf.Min(Time.deltaTime, 0.05f);
        Charge += Plugin.ChargeRatePerSecond.value * dt;
        
        Plugin.logger.LogInfo($"bababooey {Charge}");
    }
}

[HarmonyPatch(typeof(WeaponCharges), "Charge")]
public class ChargePatch
{
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void ChargeFunc() => Helpers.Update();
}

[HarmonyPatch(typeof(WeaponCharges), "MaxCharges")]
public class MaxChargesPatch
{
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void MaxCharges() => Helpers.Update();
}

[HarmonyPatch(typeof(Railcannon), "Shoot")]
public class ShootPatch
{
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Shoot(Railcannon __instance)
    {
        var beam = Object.FindObjectsOfType<RevolverBeam>().LastOrDefault();
        if (beam != null)
            beam.damage += Helpers.Charge * 0.5f;

        Helpers.Charge = 1f;
    }
}