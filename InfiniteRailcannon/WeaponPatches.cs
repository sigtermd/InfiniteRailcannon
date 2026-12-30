using System;
using System.Linq;
using JetBrains.Annotations;
using HarmonyLib;
using UnityEngine;

namespace InfiniteRailcannon;

[HarmonyPatch(typeof(Railcannon), "Update")]
public static class UpdatePatch
{
    // never-mind :/
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Postfix(Railcannon __instance, ref WeaponPos ___wpos) => Helpers.Update(__instance, ___wpos);
}

[HarmonyPatch(typeof(Railcannon), "Shoot")]
public static class ShootPatch
{
    public static event Action OnFire;
    public static GameObject Instance;
    
    [HarmonyPostfix]
    [UsedImplicitly]
    private static void Shoot(Railcannon __instance)
    {
        var beam = UnityEngine.Object.FindObjectsOfType<RevolverBeam>().LastOrDefault();
        if (Plugin.ElecRailChanges.value && beam && beam.sourceWeapon == __instance.gameObject)
            beam.damage += Helpers.Charge * Plugin.BeamDamageMult.value;
        
        Helpers.ResetPitches();
        OnFire?.Invoke();

        Instance = __instance.gameObject;
        if (__instance.variation == 0 || !Plugin.MalRailChanges.value || !Plugin.SDRailChanges.value) Helpers.Charge = 1f;
    }
}

[HarmonyPatch(typeof(Explosion), "Start")]
public static class ExplosionPatch
{
    [HarmonyPrefix]
    [UsedImplicitly]
    private static void Start(Explosion __instance)
    {
        if (__instance.sourceWeapon != ShootPatch.Instance || !Plugin.MalRailChanges.value) return;
        
        var charge = Helpers.Charge;
        Helpers.Charge = 1f;
        
        var mult = 1f + ((charge - 1f) * Plugin.ExplosionMultScale.value);
        
        __instance.maxSize *= mult;
        __instance.speed *= mult;
        __instance.damage = Mathf.RoundToInt(__instance.damage * mult);
        __instance.playerDamageOverride = 50;
        if (charge >= Plugin.UnblockableThreshold.value) __instance.unblockable = true;
    }
}

[HarmonyPatch(typeof(Harpoon), "Start")]
public static class HarpoonPatch
{
    [HarmonyPrefix]
    [UsedImplicitly]
    private static void Start(Harpoon __instance)
    {
        if (__instance.sourceWeapon != ShootPatch.Instance || !Plugin.SDRailChanges.value) return;
        
        var charge = Helpers.Charge;
        Helpers.Charge = 1f;
        
        __instance.gameObject.GetComponent<Rigidbody>().AddForce(__instance.gameObject.transform.forward * (charge * 0.1f) * Plugin.SDSpeedMult.value, ForceMode.VelocityChange);
        __instance.damage *= (1f + (charge - 1f) * Plugin.SDDamageMult.value);
    }
}