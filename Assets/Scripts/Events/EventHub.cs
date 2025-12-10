public sealed class EventHub
{
    public readonly EventChannel OnSpinButton = new EventChannel();
    public readonly EventChannel OnSpinStart = new EventChannel();
    public readonly EventChannel OnReelStop = new EventChannel();
    public readonly EventChannel<SpinResult> OnSpinComplete = new EventChannel<SpinResult>();
    public readonly EventChannel<PayoutResult> OnPayout = new EventChannel<PayoutResult>();
}
