using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider), typeof(MixerGroupContainer))]
public class VolumeSlider : MonoBehaviour
{
    private MixerGroupContainer _group;
    private Slider _slider;
    
    private void Awake()
    {
        _group = GetComponent<MixerGroupContainer>();
        _slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
        _group.VolumeChanged += UpdateDisplayedValue;
    }

    private void Start()
    {
        UpdateDisplayedValue();
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        _group.VolumeChanged -= UpdateDisplayedValue;
    }

    private void UpdateDisplayedValue()
    {
        _slider.SetValueWithoutNotify(VolumeConvert.DecibelToLinear(_group.GetVolume()));
    }

    private void OnSliderValueChanged(float value)
    {
        _group.SetVoume(VolumeConvert.LinearToDecibel(value));
    }
}
