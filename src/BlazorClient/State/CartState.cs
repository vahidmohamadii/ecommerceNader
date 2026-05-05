namespace BlazorClient.State;
public class CartState
{
    public int Count { get; private set; }
    public event Action? Changed;
    public void SetCount(int count) { Count = count; Changed?.Invoke(); }
    public void Increment() { Count++; Changed?.Invoke(); }
}
