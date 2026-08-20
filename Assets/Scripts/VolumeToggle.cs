using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle), typeof(MixerGroupContainer))]
public class VolumeToggle : MonoBehaviour
{
    private MixerGroupContainer _group;
    private Toggle _toggle;

    private void Awake()
    {
        _group = GetComponent<MixerGroupContainer>();
        _toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        _toggle.onValueChanged.AddListener(OnValueChanged);
        _group.VolumeChanged += UpdateDisplayedValue;
    }

    private void Start()
    {
        UpdateDisplayedValue();
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(OnValueChanged);
        _group.VolumeChanged -= UpdateDisplayedValue;
    }

    private void UpdateDisplayedValue()
    {
        _toggle.SetIsOnWithoutNotify(VolumeConvert.DecibelToLinear(_group.GetVolume()) > 0);
    }

    private void OnValueChanged(bool value)
    {
        if (value)
            _group.SetVoume(VolumeConvert.LinearToDecibel(1));
        else
            _group.SetVoume(VolumeConvert.LinearToDecibel(0));
    }
}