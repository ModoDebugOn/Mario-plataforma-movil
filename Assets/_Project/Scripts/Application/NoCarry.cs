namespace Platform.Application
{
    /// <summary>F1: the platform leaves and the character stays.</summary>
    public class NoCarry : ICarryUseCase
    {
        public CarryMode Mode => CarryMode.None;
        public CarryResult Advance(CarryFrame frame) => default;
        public void Reset() { }
    }
}
