

namespace DalApi;
using DO;
/// <summary>
/// Represents the interface for managing `Call` entities in the DAL.
/// Inherits basic CRUD operations from <see cref="ICrud{T}"/>.
/// </summary>
public interface ICall : ICrud<Call>
{
    //void Create(Call item); //Creates new entity object in DAL
    //Call? Read(int id); //Reads entity object by its ID
    //List<Call> ReadAll(); //stage 1 only, Reads all entity objects
    //void Update(Call item); //Updates entity object
    //void Delete(int id); //Deletes an object by its Id
    //void DeleteAll(); //Delete all entity objects
}
