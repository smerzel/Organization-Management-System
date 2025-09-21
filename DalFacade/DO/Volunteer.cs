//using System.Text.Json.Serialization;

namespace DO;

/// <summary>
/// Represents a volunteer and their associated details.
/// </summary>

public record Volunteer
(
    /// <summary>Unique identifier for the volunteer.</summary>
    int Id,

    /// <summary>Full name of the volunteer.</summary>
    string FullName,

    /// <summary>Phone number of the volunteer.</summary>
    string Phone,

    /// <summary>Email address of the volunteer.</summary>
    string Email,

    /// <summary>The role of the volunteer (e.g., Manager or Volunteer).</summary>
    Role Role,

    /// <summary>Indicates whether the volunteer is currently active.</summary>
    bool Active,

    /// <summary>Optional password for the volunteer's account.</summary>
    string? Password = null,

    /// <summary>Optional address of the volunteer.</summary>
    string? Address = null,

    /// <summary>Optional latitude of the volunteer's location.</summary>
    double? Latitude = null,

    /// <summary>Optional longitude of the volunteer's location.</summary>
    double? Longitude = null,

    /// <summary>Optional maximum distance the volunteer is willing to travel.</summary>
    double? MaximumDistance = null,

    /// <summary>The type of distance calculation preferred by the volunteer.</summary>
    DistanceType DistanceType = 0,
    ////הוספנו
    //bool WeaponsCarrier=false,
    TypeOfTransportation TypeOfTransportation = 0
)
{
    public Volunteer() : this(0, "", "", "", 0, false) { }
}