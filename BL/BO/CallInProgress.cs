

using Helpers;

namespace BO;

/// <summary>
/// Represents a call that is currently in progress, including its details and status.
/// </summary>
public class CallInProgress
{
    /// <summary>
    /// Gets the unique identifier of the volunteer handling the call.
    /// </summary>
    public int Id { get; init; }
    /// <summary>
    /// Gets the unique identifier of the call.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// Gets or sets the type of call (e.g., emergency, inquiry).
    /// </summary>
    public CallType CallType { get; set; }

    /// <summary>
    /// Gets or sets the verbal description of the call, providing additional details.
    /// </summary>
    public string ? VerbalDescription { get; set; }

    /// <summary>
    /// Gets or sets the full address where the call originated.
    /// </summary>
    public string CallFullAddress { get; set; }


    /// <summary>
    /// Gets the timestamp when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; init; }
    /// <summary>
    /// Gets the maximum time by which the call must be resolved (if applicable).
    /// </summary>
    public DateTime? CallFinishMaximumTime { get; init; }

    /// <summary>
    /// Gets or sets the timestamp when a volunteer began handling the call.
    /// </summary>
    public DateTime? CallHandlingEntryTime { get; set; }

    /// <summary>
    /// Gets or sets the distance between the volunteer and the call location.
    /// </summary>
    public double ReadingDistanceFromTheCaringVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the current status of the call (e.g., in progress, completed).
    /// </summary>
    public CallStatus CallStatus { get; set; }

    /// <summary>
    /// Returns a string representation of the call in progress.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
