

namespace BlApi;

public interface IVolunteer :IObservable
{
    /// <summary>
    /// Logs in a volunteer using their name and password.
    /// </summary>
   int LogIn(int id,string password);

    /// <summary>
    /// Gets a list of volunteers with optional filters.
    /// </summary>
    //IEnumerable<BO.VolunteerInList> GetVolunteerList(bool ?isActive, BO.FilterVolunteer ?boFilter);
    //public IEnumerable<BO.VolunteerInList> ReadAll(BO.SortVolunteer? sort = null,BO.TypeOfTransportation? filter = null,object? value = null);
    public IEnumerable<BO.VolunteerInList> GetVolunteerList(bool? isActive, BO.SortVolunteer? boSortVolunteer);
    //public IEnumerable<BO.VolunteerInList> GetVolunteerList(bool? isActive, BO.TypeOfTransportation? boFilter);
    /// <summary>
    /// Gets the details of a specific volunteer.
    /// </summary>
    public List<BO.VolunteerInList> FilterVolunteersInList(BO.VolunteerFilterParams? volunteerFilterParams = null, object? filterValue = null);
    BO.Volunteer GetVolunteerDetails(int id);
    /// <summary>
    /// Updates the details of a specific volunteer.
    /// </summary>
    void UpdateVolunteerDetails(int id, BO.Volunteer boVolunteer);
    /// <summary>
    /// Deletes a specific volunteer by ID.
    /// </summary>
    public void DeleteVolunteer(int id);
    /// <summary>
    /// Creates a new volunteer.
    /// </summary>
    void CreateVolunteer(BO.Volunteer boVolunteer);
    public IEnumerable<BO.VolunteerInList> GetVolunteersInList(
bool? isActive = null,
BO.VolunteerFilterParams? filterByField = null,
object? filterValue = null,
BO.SortVolunteer? sortByField = null);
   

}
