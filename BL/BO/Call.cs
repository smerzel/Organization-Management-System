

using Helpers;

namespace BO;

/// <summary>
/// Represents a call for volunteer assignment.
/// </summary>
public class Call
{
    /// <summary>
    /// Gets or sets the unique identifier for the call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets or sets the type of the call (e.g., emergency, non-emergency).
    /// </summary>
    public CallType CallType { get; set; }
    /// <summary>
    /// Gets or sets the status of the call (e.g., active, completed).
    /// </summary>
    public Status Status  { get; set; }
    /// <summary>
    /// Gets or sets the latitude where the call took place.
    /// </summary>
    public double Latitude { get; set; }
    /// <summary>
    /// Gets or sets the longitude where the call took place.
    /// </summary>
    public double Longitude { get; set; }
    /// <summary>
    /// Gets or sets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; set; }
    /// <summary>
    /// Gets or sets the full address where the call is located.
    /// </summary>
    public string CallFullAddress { get; set; }
    /// <summary>
    /// Gets or sets the verbal description of the call. It can be null if not provided.
    /// </summary>
    public string? VerbalDescription { get; set; }
    /// <summary>
    /// Gets or sets the list of assignments for the call. This can be null if no assignments are made.
    /// </summary>
    public List<BO.CallAssignInList>? ListOfAssignmentsForCalls { get; set; }
    /// <summary>
    /// Gets or sets the maximum time allowed for the call to finish.
    /// </summary>
    public DateTime? CallFinishMaximumTime { get; set; }
    /// <summary>
    /// Returns a string representation of the call object, showing its properties.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);

}
