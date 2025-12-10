using UnityEngine;
public class WobbleParams
{
    private float amplitude = 0.1f;
    private float frequency = 1.0f;
    private float jitter = 1.0f;
    private AnimationCurve dragCurve;


    public float Amplitude => amplitude;
    public float Frequency => frequency;
    public float Jitter => jitter;
    public AnimationCurve DragCurve => dragCurve;

public WobbleParams(float amplitude, float frequency, float jitter, AnimationCurve dragCurve)
    {
        this.amplitude = amplitude;
        this.frequency = frequency;
        this.jitter = jitter;
        this.dragCurve = dragCurve;
    }
}
