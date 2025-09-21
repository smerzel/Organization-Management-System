
namespace BlApi;

/// <summary>
/// Interface for the business logic layer (BL).
/// </summary>
public interface IBl
{
    /// <summary>
    /// Gets the volunteer interface.
    /// </summary>
    IVolunteer Volunteer { get; }
    /// <summary>
    /// Gets the call interface.
    /// </summary>
    ICall Call { get; }
    /// <summary>
    /// Gets the admin interface.
    /// </summary>
    IAdmin Admin { get; }
}
