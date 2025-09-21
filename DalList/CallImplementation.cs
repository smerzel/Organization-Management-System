using DalApi;
using DO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// Implementation of the ICall interface for managing call data in the DAL.
/// </summary>
internal class CallImplementation : ICall
{
    /// <summary>
    /// Creates a new call and adds it to the data source.
    /// </summary>
    /// <param name="item">The call to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        int id = Config.NextCallId;
        Call call = item with { Id = id };
        DataSource.Calls.Add(call);
    }

    /// <summary>
    /// Deletes a call by its ID.
    /// Throws <see cref="DalDoesNotExistException"/> if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        if (Read(id) != null)
        {
            DataSource.Calls.RemoveAll(call => call.Id == id);
        }
        else
        {
            throw new DalDoesNotExistException($"Call with ID={id} DoesNotExist");
        }
    }

    /// <summary>
    /// Deletes all calls from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
  
    public void DeleteAll()
    {
        DataSource.Calls.Clear();
    }

    /// <summary>
    /// Reads a call by its ID.
    /// </summary>
    /// <param name="id">The ID of the call to read.</param>
    /// <returns>The call, or <c>null</c> if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        return DataSource.Calls.FirstOrDefault(call => call.Id == id);
    }

    /// <summary>
    /// Reads a call based on a filter function.
    /// </summary>
    /// <param name="filter">A function to filter the calls.</param>
    /// <returns>The first call matching the filter, or <c>null</c> if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        return DataSource.Calls.FirstOrDefault(filter);
    }

    /// <summary>
    /// Reads all calls, optionally filtered by a predicate.
    /// </summary>
    /// <param name="filter">An optional filter to apply to the calls.</param>
    /// <returns>A collection of all calls, or filtered calls.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)=>
    filter == null
            ? DataSource.Calls.Select(item=>item)
            : DataSource.Calls.Where(filter);


    /// <summary>
    /// Updates an existing call.
    /// Throws <see cref="DalDoesNotExistException"/> if the call does not exist.
    /// </summary>
    /// <param name="item">The updated call data.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        int index = DataSource.Calls.FindIndex(call => call.Id == item.Id);
        if (index != -1)
        {
            DataSource.Calls[index] = item;
        }
        else
        {
            throw new DalDoesNotExistException($"Call with ID={item.Id} DoesNotExist");
        }
    }
}
