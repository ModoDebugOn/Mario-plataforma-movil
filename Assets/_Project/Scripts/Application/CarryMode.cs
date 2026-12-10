namespace Platform.Application
{
    /// <summary>The four ways of carrying the character (F1-F4). Only a label: each one has its own use case.</summary>
    public enum CarryMode
    {
        None,
        Friction,
        Parented,
        InheritedDisplacement
    }
}
