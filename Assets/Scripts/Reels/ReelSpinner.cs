using UnityEngine;
using System;
using System.Collections.Generic;
public class ReelSpinner : MonoBehaviour
{
    public ReelResult reelResult{get; private set; }
    private ReelModel model;

    private float angle;
    private float angularVelocity;
    public float targetAngle{get; private set; }
    private bool spinning;
    private bool settling;

    private float catchAngle;

    private int SymbolCount => model.strip.Count;
    private RandomGenerator RNG => GameController.RNG;
    private int currentIndex;
    private int lastIndex = 0;
    private EventHub hub;

    public void Init(ReelModel model, EventHub eventHub)
    {
        this.model = model ?? throw new ArgumentNullException(nameof(model));
        this.hub = eventHub ?? throw new ArgumentNullException(nameof(eventHub));
        catchAngle = 360f / SymbolCount;
    }

    private void FixedUpdate()
    {
        if (spinning) UpdateSpin();
        else if (settling) UpdateSettling();
    }

    public void Spin(float angularVelocity)
    {
        if (spinning || settling) return;

        this.angularVelocity = angularVelocity * RNG.NextFloat(model.startSpeedVariance);
        spinning = true;
        settling = false;
    }

    private void UpdateSpin()
    {
        float dt = Time.deltaTime;

        float drag = GetDrag(angularVelocity);
        float sign = Mathf.Sign(angularVelocity);
        // Debug.Log(sign);

        angularVelocity -= sign * drag * dt;

        if (Mathf.Sign(angularVelocity) != sign)
        {
            // Debug.Log("Angular velocity sign changed, stopping reel.");
            // angularVelocity = 0f;
        }

        angle = Mathf.Repeat(angle + angularVelocity * dt, 360f);

        transform.localRotation = Quaternion.Euler(angle, 0f, 0f);

        currentIndex = (int)(angle / (360f / SymbolCount));

        if (currentIndex != lastIndex)
        {
            // Debug.Log("Reel at catch angle: " + angle + " with angular velocity: " + angularVelocity);
            if (angularVelocity <= RNG.NextFloat(model.stopSpeed))
            {
            //    Debug.Log("Reel caught at angle: " + angle);
                Stop(currentIndex);
            }
        }
        // if (Mathf.Abs(angularVelocity) <= RNG.NextFloat(model.stopSpeed))
        //     BeginSettling();
    }

    private void Stop(int currentIndex)
    {
        int stopIndex = currentIndex + 1;

        float degPerSymbol = 360f / SymbolCount;
        targetAngle = Mathf.Repeat(stopIndex * degPerSymbol, 360f);
        transform.localRotation = Quaternion.Euler(targetAngle, 0f, 0f);

        spinning = false;
        settling = false;
        angularVelocity = 0f;

        reelResult = BuildReelResult(stopIndex % SymbolCount, model);
        Debug.Log($"Reel {model.id} stopped at index {stopIndex % SymbolCount} (angle: {targetAngle})");
        Debug.Log($"Publishing OnReelStop event for reel {model.id}");
        hub.OnReelStop.Publish();
    }

    private float GetDrag(float speed)
    {
        if (model.useAdvancedDrag && model.dragCurve != null)
            return model.dragCurve.Evaluate(speed);

        return model.baseDrag.x + model.speedDrag.x * speed;
    }

    private void BeginSettling()
    {
    }

    private void UpdateSettling()
    {
    }

    private ReelResult BuildReelResult(int stopIndex, ReelModel model)
    {
        ReelResult result = new ReelResult(stopIndex, model);
        return result;
    }
}
