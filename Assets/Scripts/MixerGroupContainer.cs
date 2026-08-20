using System;
using UnityEngine;

public class MixerGroupContainer : MonoBehaviour
{
    [SerializeField] MixerGroups _group;

    private bool _isChangingVolume = false;

    public event Action VolumeChanged;

    private void OnEnable()
    {
        MixerGroupsServer.GroupVolumeChanged += OnGroupVolumeChanged;
    }

    private void OnDisable()
    {
        MixerGroupsServer.GroupVolumeChanged -= OnGroupVolumeChanged;
    }

    public void SetVoume(float volume)
    {
        _isChangingVolume = true;
        MixerGroupsServer.SetGroupVolume(_group, volume);
        _isChangingVolume = false;
    }

    public float GetVolume()
    {
        return MixerGroupsServer.GetGroupVolume(_group);
    }

    private void OnGroupVolumeChanged(MixerGroups groups)
    {
        if (groups == _group && _isChangingVolume == false)
            VolumeChanged?.Invoke();
    }
}