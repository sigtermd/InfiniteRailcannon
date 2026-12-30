using HarmonyLib;
using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InfiniteRailcannon;

public static class Helpers
{
    // why is it like this
    private const string MainMenuGuid = "b3e7f2f8052488a45b35549efb98d902";
    public static float Charge = 1f;
    private static bool _cheatingFlag;
    private static Dictionary<int, AudioSource[]> _audioCache = [];
    
    public static bool IsInactive =>
        SceneManager.GetActiveScene().name == MainMenuGuid || GunControl.Instance?.currentSlotIndex != 4 ||
        Time.timeScale <= 0.1f || WeaponCharges.Instance.raicharge < 5.0f;
    
    [HarmonyPatch(typeof(StatsManager), "Awake")]
    public static class StatsManagerPatch
    {
        [HarmonyPostfix]
        [UsedImplicitly]
        static void ResetOnLevelLoad()
        {
            Charge = 1f;
            _cheatingFlag = false;
            _audioCache = [];
        }
    }

    public static void ResetPitches()
    {
        foreach (var aud in from auds in _audioCache.Values from aud in auds where aud select aud)
            aud.pitch = 1f;
    }

    public static void ResetSpecificPitch(int variant)
    {
        if (!_audioCache.TryGetValue(variant, out var audioCache)) return;
        foreach (var aud in audioCache)
            if (aud) aud.pitch = 1f;
        _audioCache.Remove(variant);
    }

    private static bool VariantNotDisabled(int variant)
    {
        return variant switch
        {
            0 => Plugin.ElecRailChanges.value,
            1 => Plugin.SDRailChanges.value,
            2 => Plugin.MalRailChanges.value,
            _ => false
        };
    }
    
    public static void Update(Railcannon r, WeaponPos wpos)
    {
        if (IsInactive || !VariantNotDisabled(r.variation)) return;
        
        var dt = Mathf.Min(Time.deltaTime, 0.05f);
        Charge += Plugin.ChargeRatePerSecond.value * dt;

        if (!_audioCache.TryGetValue(r.variation, out var audioCache))
        {
            audioCache = VariantNotDisabled(r.variation) ? r.GetComponentsInChildren<AudioSource>() : [];
            _audioCache[r.variation] = audioCache;
        }
        
        foreach (var aud in audioCache)
            if (aud)
                aud.pitch = 1f + ((Charge - 1f) * Plugin.PitchIncreaseRate.value);
        
        var jitter = Charge * 0.005f * Plugin.JitterIncreaseRate.value;
        r.transform.localPosition = new(wpos.currentDefault.x + Random.Range(-jitter, jitter),
            wpos.currentDefault.y + Random.Range(-jitter, jitter),
            wpos.currentDefault.z + Random.Range(-jitter, jitter));
        

        if (_cheatingFlag || Plugin.BitchMode.value) return;
        if (StatsManager.Instance) StatsManager.Instance.majorUsed = true;
        _cheatingFlag = true;
    }
}