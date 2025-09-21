
using BlApi;
namespace BlImplementation;

internal class Bl : IBl
{
    /// <summary>
    /// Gets the volunteer implementation.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();
    /// <summary>
    /// Gets the call implementation.
    /// </summary>
    public ICall Call {  get; }=new CallImplementation();
    /// <summary>
    /// Gets the admin implementation.
    /// </summary>
    public IAdmin Admin {  get; } =new AdminImplementation();
}
