using DO;
using Helpers;

namespace BO;

/// <summary>
/// Represents a volunteer in the system.
/// </summary>
public class Volunteer
{

    /// <summary>
    /// Gets the unique identifier of the volunteer.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets or sets the full name of the volunteer.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the volunteer.
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Gets or sets the email address of the volunteer.
    /// </summary>
    public string Email { get; set; }
    /// <summary>
    /// Gets or sets the role of the volunteer.
    /// </summary>

    public Role Role { get; set; }

    /// <summary>
    /// Gets or sets whether the volunteer is active.
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls the volunteer has handled.
    /// </summary>
    public int TotalCallsHandled { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls the volunteer has canceled.
    /// </summary>
    public int TotalCallsCanceled { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls the volunteer chose to handle but expired.
    /// </summary>
    public int TotalCallsChoseToHandleAndHaveExpired { get; set; }

    /// <summary>
    /// Gets or sets the details of a call currently being handled by the volunteer.
    /// </summary>
    public BO.CallInProgress CallInVolunteerHandling { get; set; }

    /// <summary>
    /// Gets or sets the password of the volunteer.
    /// </summary>
    public string? Password { get; set; }


    /// <summary>
    /// Gets or sets the address of the volunteer.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the latitude of the volunteer's location.
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude of the volunteer's location.
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Gets or sets the maximum distance the volunteer is willing to travel.
    /// </summary>
    public double? MaximumDistance { get; set; }

    /// <summary>
    /// Gets or sets the type of distance measurement used for the volunteer.
    /// </summary>
    public DistanceType DistanceType { get; set; } = (DistanceType)0;

    /// <summary>
    /// Returns a string representation of the volunteer object.
    /// </summary>
    /// 

    public TypeOfTransportation TypeOfTransportation { get; set; } = (TypeOfTransportation)0;
    public override string ToString() => Tools.ToStringProperty(this);
}