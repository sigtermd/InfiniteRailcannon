using System;
using System.Linq;
using JetBrains.Annotations;
using HarmonyLib;
using UnityEngine;

namespace InfiniteRailcannon;

[HarmonyPatch(typeof(Railcannon), "Update")]
public static class UpdatePatch
{
    // nevermind :/
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Postfix(Railcannon __instance, ref WeaponPos ___wpos) => Helpers.Update(__instance, ___wpos);
}

[HarmonyPatch(typeof(Railcannon), "Shoot")]
public static class ShootPatch
{
    public static event Action OnFire;
    public static bool MalFired;
    
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Shoot(Railcannon __instance)
    {
        var beam = UnityEngine.Object.FindObjectsOfType<RevolverBeam>().LastOrDefault();
        if (beam != null && beam.sourceWeapon == __instance.gameObject)
            beam.damage += Helpers.Charge * Plugin.BeamDamageMult.value;
        
        Helpers.ResetPitches();
        OnFire?.Invoke();
        
        if (__instance.variation != 2) Helpers.Charge = 1f;
        if (__instance.variation == 2) MalFired = true;
    }
}

[HarmonyPatch(typeof(Explosion), "Start")]
public static class ExplosionPatch
{
    [HarmonyPrefix]
    [UsedImplicitly]
    private static void Start(Explosion __instance)
    {
        if (!ShootPatch.MalFired) return;
        
        var charge = Helpers.Charge;
        Helpers.Charge = 1f;
        
        var mult = 1f + ((charge - 1f) * Plugin.ExplosionMultScale.value);
        Plugin.logger.LogInfo($"okay great {__instance.name}");
        
        __instance.maxSize *= mult;
        __instance.speed *= mult;
        __instance.damage = Mathf.RoundToInt(__instance.damage * mult);
        __instance.playerDamageOverride = 50;
        if (charge >= Plugin.UnblockableThreshold.value) __instance.unblockable = true;
        ShootPatch.MalFired = false;
    }
}