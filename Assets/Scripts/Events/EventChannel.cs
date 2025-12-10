
public sealed class EventChannel
{
    private event System.Action Handlers;

    public void Subscribe(System.Action handler) => Handlers += handler;
    public void Unsubscribe(System.Action handler) => Handlers -= handler;
    public void Publish() => Handlers?.Invoke();
}

public sealed class EventChannel<T>
{
    private event System.Action<T> Handlers;
    public void Subscribe(System.Action<T> handler) => Handlers += handler;
    public void Unsubscribe(System.Action<T> handler) => Handlers -= handler;
    public void Publish(T arg) => Handlers?.Invoke(arg);
}