using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public static class MixerGroupsServer
{
    private const string MixerGroupPath = "General";

    private static AudioMixer s_mixer;
    private static readonly Dictionary<MixerGroups, string> s_volumeParameters = new()
    {
        {MixerGroups.Master, "MasterVol" },
        {MixerGroups.UI, "UIVol" },
        {MixerGroups.Music, "MusicVol" },
    };

    public static event Action<MixerGroups> GroupVolumeChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        s_mixer = Resources.Load<AudioMixer>(MixerGroupPath);

        if (s_mixer == null)
            throw new System.Exception("Микcер не загрузился. Попробуй загрузить блендер");
    }

    public static void SetGroupVolume(MixerGroups group, float volume)
    {
        s_mixer.SetFloat(GetVolumeParameterName(group), volume);
        GroupVolumeChanged?.Invoke(group);
    }

    public static float GetGroupVolume(MixerGroups group)
    {
        float volume = 0f;
        s_mixer.GetFloat(GetVolumeParameterName(group), out volume);

        return volume;
    }

    private static string GetVolumeParameterName(MixerGroups group)
    {
        return s_volumeParameters[group];
    }
}
