using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using JetBrains.Annotations;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InfiniteRailcannon;

internal static class Helpers
{
    // why is it like this
    private const string MainMenuGuid = "b3e7f2f8052488a45b35549efb98d902";
    public static float Charge = 1f;

    public static bool IsInactive =>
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

[HarmonyPatch]
public class ChargePatch
{
    // un-redundancy ??
    [UsedImplicitly]
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(WeaponCharges), "MaxCharges");
        yield return AccessTools.Method(typeof(WeaponCharges), "Charge");
    }
    
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Postfix() => Helpers.Update();
}

[HarmonyPatch(typeof(Railcannon), "Shoot")]
public class ShootPatch
{
    public static event Action OnFire;
    
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Shoot(Railcannon __instance)
    {
        var beam = UnityEngine.Object.FindObjectsOfType<RevolverBeam>().LastOrDefault();
        if (beam != null)
            beam.damage += Helpers.Charge * 0.3f;

        Helpers.Charge = 1f;
        OnFire?.Invoke();
    }
}