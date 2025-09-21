
using Helpers;

namespace BO;

/// <summary>
/// Represents a closed call in the system, including details of its handling and completion.
/// </summary>
public class ClosedCallInList
{
    /// <summary>
    /// Gets the unique identifier of the closed call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets or sets the type of the call (e.g., emergency, inquiry).
    /// </summary>
    public CallType CallType { get; set; }

    /// <summary>
    /// Gets or sets the full address where the call occurred.
    /// </summary>
    public string CallFullAddress { get; set; }

    /// <summary>
    /// Gets the timestamp when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; set; }

    /// <summary>
    /// Gets the timestamp when a volunteer started handling the call.
    /// </summary>
    public DateTime CallHandlingEntryTime { get; set; }

    /// <summary>
    /// Gets the timestamp when the call handling was actually completed, if available.
    /// </summary>
    public DateTime? ActualCallHandlingCompletionTime { get; set; }

    /// <summary>
    /// Gets or sets the type of call handling completion (e.g., successfully handled, canceled).
    /// </summary>

    public TypeOfCallHandlingCompletion? TypeOfCallHandlingCompletion { get; set; }

    /// <summary>
    /// Returns a string representation of the closed call.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
