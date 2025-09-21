

using Helpers;

namespace BO;

/// <summary>
/// Represents an open call in a list view.
/// </summary>
public class OpenCallInList
{

    /// <summary>
    /// Gets the unique identifier of the call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets or sets the type of the call.
    /// </summary>
    public CallType CallType { get; set; }

    /// <summary>
    /// Gets or sets the full address of the call.
    /// </summary>
    public string CallFullAddress { get; set; }

    /// <summary>
    /// Gets or sets the distance of the call from the volunteer.
    /// </summary>
    public double CallDistanceFromTheVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; set; }

    /// <summary>
    /// Gets or sets a verbal description of the call.
    /// </summary>
    public string? VerbalDescription { get; set; }

    /// <summary>
    /// Gets or sets the maximum time allowed for call resolution.
    /// </summary>
    public DateTime? CallFinishMaximumTime { get; set; }

    /// <summary>
    /// Returns a string representation of the object.
    /// </summary>
    public override string ToString() => Tools.ToStringProperty(this);
}
