

using Helpers;

namespace BO;
/// <summary>
/// Represents the assignment details for a volunteer on a call.
/// </summary>
public class CallAssignInList
{
    /// <summary>
    /// Gets or sets the volunteer's unique identifier. Can be null if no volunteer is assigned.
    /// </summary>
    public int? VolunteerId {  get; set; }
    
    /// <summary>
    /// Gets or sets the full name of the volunteer assigned to the call.
    /// </summary>
    public string FullName { get; set; }
   
    /// <summary>
    /// Gets or sets the time when the volunteer started handling the call.
    /// </summary>
    public DateTime? CallHandlingEntryTime { get; set; }
   
    /// <summary>
    /// Gets or sets the actual time when the volunteer completed handling the call.
    /// </summary>
    public DateTime? ActualCallHandlingCompletionTimeActualCallHandlingCompletionTime { get; set; }
    
    /// <summary>
    /// Gets or sets the type of call handling completion (e.g., treated, self-canceled).
    /// </summary>
    public TypeOfCallHandlingCompletion? TypeOfCallHandlingCompletion {  get; set; }

    /// <summary>
    /// Returns a string representation of the assignment details for the volunteer on the call.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
