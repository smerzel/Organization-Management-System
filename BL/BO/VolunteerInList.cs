
using Helpers;
using System.Net.NetworkInformation;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BO;

/// <summary>
/// Represents a volunteer in a summarized list format.
/// </summary>
public class VolunteerInList
{
    /// <summary>
    /// Gets or sets the unique identifier of the volunteer.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the full name of the volunteer.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the volunteer is active.
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls successfully handled by the volunteer.
    /// </summary>
    public int TotalCallsHandledByTheVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls that were canceled by the volunteer.
    /// </summary>
    public int TotalCallsCanceledByTheVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the total number of expired calls that the volunteer chose to handle.
    /// </summary>
    public int TotalNumberOfExpiredCallsByTheVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the ID number of the call currently being processed by the volunteer, if any.
    /// </summary>
    public int? IdNumberOfTheCallBeingProcessed { get; set; }

    /// <summary>
    /// Gets or sets the type of call the volunteer is currently handling.
    /// </summary>
    public CallType CallType { get; set; }


    /// <summary>
    /// Returns a string representation of the volunteer object.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
