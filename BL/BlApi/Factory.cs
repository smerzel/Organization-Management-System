

namespace BlApi;

public static class Factory
{
    /// <summary>
    /// Creates and returns a new instance of IBl.
    /// </summary>
    public static IBl Get() => new BlImplementation.Bl();
}
