using UnityEngine;
using System.Collections.Generic;

public class ReelModel
{
    public int id;
    public ReelManager reelManager;
    public EventHub hub;
    public Vector2 startSpeedVariance = new Vector2(0.9f, 1.1f);
    public Vector2 baseDrag;
    public Vector2 speedDrag;
    public Vector2 snapFraction;
    public Vector2 settleSpring;
    public Vector2 settleDamping;
    public Vector2 stopSpeed;

    public bool useAdvancedDrag;
    public AnimationCurve dragCurve;
    public Vector2 clutchTiming;
    public WobbleParams wobble;

    public ReelStrip strip;

    public List<ReelModifier> modifiers;
    public ReelSpinner reelSpinner;

    public IReadOnlyList<Symbol> Symbols => strip.Symbols;



    public ReelModel(Vector2 baseDrag, Vector2 speedDrag, Vector2 snapFraction, Vector2 settleSpring, Vector2 settleDamping, Vector2 stopSpeed, bool useAdvancedDrag, AnimationCurve dragCurve, Vector2 clutchTiming, WobbleParams wobble, List<ReelModifier> modifiers, EventHub eventHub)
    {
        this.hub = eventHub;
        this.baseDrag = baseDrag;
        this.speedDrag = speedDrag;
        this.snapFraction = snapFraction;
        this.settleSpring = settleSpring;
        this.settleDamping = settleDamping;
        this.stopSpeed = stopSpeed;
        this.useAdvancedDrag = useAdvancedDrag;
        this.dragCurve = dragCurve;
        this.clutchTiming = clutchTiming;
        this.wobble = wobble;
        this.modifiers = modifiers;
    }

    public int Count
    {
        get { return strip != null ? strip.Count : 0; }
    }
    
    public void Spin(float angularVelocity)
    {
        reelSpinner.Spin(angularVelocity);
    }
}
