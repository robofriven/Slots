using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewReelDie", menuName = "SlotMachine/Reel die")]
public class ReelDie : ScriptableObject
{

    [Header("Base Reel Settings")] // Physics
    public Vector2 startSpeedVariance = new Vector2(0.9f, 1.1f);
    public Vector2 baseDrag = new Vector2(38f, 42f);
    public Vector2 speedDrag = new Vector2(0.5f, 0.7f);
    public Vector2 settleSpeed = new Vector2(18, 2);
    public Vector2 snapFraction = new Vector2(0.07f, 0.08f);
    public Vector2 settleSpring = new Vector2(24.5f, 25.5f);
    public Vector2 settleDamping = new Vector2(10f, 10f);
    public Vector2 stopSpeed = new Vector2(3f, 3f);

    [Header("Advanced Reel Settings")]
    public bool useAdvancedSettings = false;
    public bool useAdvancedDrag = false;
    public AnimationCurve dragCurve;

    [Tooltip("Time in milliseconds for reel to start spinning after spin button pressed")]
    public Vector2 clutchTiming = new Vector2(0.1f, 0.2f);

    public WobbleParams wobble = new WobbleParams (0.04f, 8f, 12f, null);

    [Header("Reel Modifiers")]
    public List<ReelModifier> modifiers = new List<ReelModifier>();

    public float GetDrag(float speed)
    {
        if (useAdvancedDrag && dragCurve != null)
            return dragCurve.Evaluate(speed);

        return baseDrag.x + speedDrag.x * speed;
    }

}
