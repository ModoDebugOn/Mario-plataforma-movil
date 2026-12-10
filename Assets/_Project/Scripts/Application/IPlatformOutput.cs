namespace Platform.Application
{
    /// <summary>Where the session shows what happens. Infrastructure implements it.</summary>
    public interface IPlatformOutput
    {
        void Show(CarryState state);
    }
}
