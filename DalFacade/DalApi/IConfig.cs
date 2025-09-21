namespace DalApi;

/// <summary>
/// Represents the configuration settings for the DAL.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the current time of the system clock.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// Gets or sets the range of time considered a "risk" for certain operations.
    /// </summary>
    TimeSpan RiskRange { get; set; }

    /// <summary>
    /// Resets the configuration to its default state.
    /// </summary>
    void Reset();
}
