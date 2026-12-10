namespace Platform.Application
{
    /// <summary>One way of carrying the character. Each mode (F1-F4) is its own implementation.</summary>
    public interface ICarryUseCase
    {
        CarryMode Mode { get; }
        CarryResult Advance(CarryFrame frame);
        void Reset();
    }
}
