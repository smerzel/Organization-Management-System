namespace DO;

/// <summary>
/// Represents a record for a call with details about its type, location, and timing.
/// </summary>
public record Call(
    /// <summary>Unique identifier of the call.</summary>
    int Id,

    /// <summary>Type of the call (e.g., emergency, service).</summary>
    CallType CallType,

    /// <summary>Full address of the call location.</summary>
    string CallFullAddress,

    /// <summary>Latitude of the call's location.</summary>
    double Latitude,

    /// <summary>Longitude of the call's location.</summary>
    double Longitude,

    /// <summary>Time when the call was opened.</summary>
    DateTime OpeningTime,

    /// <summary>Optional description of the call.</summary>
    string? VerbalDescription = null,

    /// <summary>Optional maximum time to finish the call.</summary>
    DateTime? CallFinishMaximumTime = null
)
{
    public Call() : this(0, 0, "", 0.0, 0.0, DateTime.Now) { }

}

