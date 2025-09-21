
namespace DalApi;
using DO;
/// <summary>
/// Represents the interface for managing `Assignment` entities in the DAL.
/// Inherits basic CRUD operations from <see cref="IAssignment{T}"/>.
/// </summary>
public interface IAssignment : ICrud<Assignment> 
{
    //void Create(Assignment item); //Creates new entity object in DAL
    //Assignment? Read(int id); //Reads entity object by its ID
    //List<Assignment> ReadAll(); //stage 1 only, Reads all entity objects
    //void Update(Assignment item); //Updates entity object
    //void Delete(int id); //Deletes an object by its Id
    //void DeleteAll(); //Delete all entity objects
}

