
using DalApi;
using System.Runtime.CompilerServices;

namespace Dal;

internal class ConfigImplementation:IConfig
{
    /// <summary>
    /// Gets or sets the current system clock.
    /// </summary>
    public DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Clock;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Clock = value;
    }

    /// <summary>
    /// Gets or sets the system's risk range. 
    /// Throws a <see cref="NotImplementedException"/> for now, as the functionality is not implemented.
    /// </summary>
    public TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.RiskRange;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.RiskRange = value;
    }

    /// <summary>
    /// Resets the system's configuration to its initial state.
    /// Calls the static Reset method from the Config class.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Reset()
    {
        Config.Reset();
    }
}
