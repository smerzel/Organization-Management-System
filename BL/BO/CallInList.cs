

using Helpers;
using System.Xml.Linq;

namespace BO;

/// <summary>
/// Represents a summarized view of a call, including its details and handling status.
/// </summary>
public class CallInList
{
    /// <summary>
    /// Gets the unique identifier of the call.
    /// </summary>
    public int CallId { get; init; }
    /// <summary>
    /// Gets or sets the type of call (e.g., emergency, inquiry).
    /// </summary>
    public CallType CallType { get; set; }
    /// <summary>
    /// Gets or sets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; set; }

    /// <summary>
    /// Gets or sets the current status of the call.
    /// </summary>
    public Status Status { get; set; }
    /// <summary>
    /// Gets or sets the total number of times the call has been assigned to volunteers.
    /// </summary>
    public int TotalAllocations { get; set; }
    /// <summary>
    /// Gets the optional ID associated with the call (if applicable).
    /// </summary>
    public int ? Id { get; init; }
    /// <summary>
    /// Gets or sets the time taken to complete the treatment of the call.
    /// </summary>
    public TimeSpan? TreatmentCompletionTime { get; set; }


    /// <summary>
    /// Gets or sets the name of the last volunteer who handled the call.
    /// </summary>
    public string? LastVolunteerName { get; set; }

    /// <summary>
    /// Gets or sets the total duration taken to complete the call handling.
    /// </summary>
    public TimeSpan? RemainingTimeToDeadline { get; set; }


    /// <summary>
    /// Returns a string representation of the call summary.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
