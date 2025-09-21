
using DalApi;
using System.Diagnostics;
namespace Dal;

sealed internal class DalXml : IDal
{
    public static IDal Instance { get; } = new DalXml();
    private DalXml() { }

    /// <summary>
    /// Gets the Call implementation for managing call records.
    /// </summary>
    public ICall Call {  get;  }=new CallImplementation();

    /// <summary>
    /// Gets the Assignment implementation for managing assignment records.
    /// </summary>
    public IAssignment Assignment{ get; }=new AssignmentImplementation();

    /// <summary>
    /// Gets the Volunteer implementation for managing volunteer records.
    /// </summary>
    public IVolunteer Volunteer { get; }=new VolunteerImplementation();

    /// <summary>
    /// Gets the Config implementation for managing system configuration.
    /// </summary>
    public IConfig Config{ get; }= new ConfigImplementation();
    /// <summary>
    /// Resets the entire database by deleting all records and resetting configuration.
    /// </summary>
    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}
