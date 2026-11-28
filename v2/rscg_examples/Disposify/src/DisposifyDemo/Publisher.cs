namespace Disposify;

public sealed class Publisher
{
    public event Action<string>? Changed;

    public void Raise(string value)
    {
        Changed?.Invoke(value);
    }
}
