namespace DO;

/// <summary>
/// Represents the assignment of a volunteer to handle a specific call.
/// </summary>
public record Assignment
(
    /// <summary>Unique identifier for the assignment.</summary>
    int Id,

    /// <summary>Identifier of the associated call.</summary>
    int CallId,

    /// <summary>Identifier of the assigned volunteer.</summary>
    int VolunteerId,

    /// <summary>The time the volunteer started handling the call.</summary>
    DateTime CallHandlingEntryTime,

    /// <summary>The actual time the call handling was completed (optional).</summary>
    DateTime? ActualCallHandlingCompletionTime = null,

    /// <summary>The type of completion for the call handling (optional).</summary>
    TypeOfCallHandlingCompletion? TypeOfCallHandlingCompletion = null
)
{
public Assignment() : this(0,0,0,DateTime.Now)
    {

    }
}