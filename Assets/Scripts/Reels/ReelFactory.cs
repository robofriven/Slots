using System.Collections.Generic;
using static Logger;

public class ReelFactory
{
    private readonly SymbolFactory _symbolFactory;
    private readonly EventHub _eventHub;

    public ReelFactory(SymbolFactory symbolFactory, EventHub eventHub)
    {
        _eventHub = eventHub;
        _symbolFactory = symbolFactory;
        Log($"ReelFactory created with {symbolFactory}.");
    }

    /// <summary>
    /// Builds a concrete reel from the blueprint (data only).
    /// </summary>
    public ReelModel CreateReel(ReelSpec reelSpec)
    {
        if (reelSpec == null)
        {
            throw new System.ArgumentNullException(nameof(reelSpec));
        }

    ReelModel reel = StampReel(reelSpec.reelDie);
    reel.strip = new ReelStrip(reelSpec.reelStripLayout, _symbolFactory);

        Log("Reel created with " + reel.Count + " symbols.");

        return reel;
    }

    private ReelModel StampReel(ReelDie reelDie)
    {
        ReelModel reel = new ReelModel(
            eventHub: _eventHub,
            baseDrag: reelDie.baseDrag,
            speedDrag: reelDie.speedDrag,
            snapFraction: reelDie.snapFraction,
            settleSpring: reelDie.settleSpring,
            settleDamping: reelDie.settleDamping,
            stopSpeed: reelDie.stopSpeed,
            useAdvancedDrag: reelDie.useAdvancedDrag,
            dragCurve: reelDie.dragCurve,
            clutchTiming: reelDie.clutchTiming,
            wobble: new WobbleParams(
                reelDie.wobble.Amplitude,
                reelDie.wobble.Frequency,
                reelDie.wobble.Jitter,
                reelDie.wobble.DragCurve
            ),
            modifiers: new List<ReelModifier>(reelDie.modifiers)
        );
        return reel;
    }

    // No longer needed: ReelStrip now builds itself from a layout using the factory.

}
