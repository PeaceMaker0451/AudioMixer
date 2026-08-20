using UnityEngine;

public static class VolumeConvert
{
    private const float MinLinearThreshold = 0.0001f;

    public static float LinearToDecibel(float linear)
    {
        if (linear <= MinLinearThreshold)
            return -80f;

        return Mathf.Log10(linear) * 20f;
    }

    public static float DecibelToLinear(float db)
    {
        if (db <= -80f)
            return 0f;

        return Mathf.Pow(10f, db / 20f);
    }
}
