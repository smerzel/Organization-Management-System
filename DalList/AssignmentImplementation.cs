using DalApi;
using DO;
using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// Implementation of the IAssignment interface for managing assignment data in the DAL.
/// </summary>
internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Creates a new assignment and adds it to the data source.
    /// </summary>
    /// <param name="item">The assignment to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        int id = Config.NextAssignmentId;
        Assignment assignment = item with { Id = id };
        DataSource.Assignments.Add(assignment);
    }

    /// <summary>
    /// Deletes an assignment by its ID.
    /// Throws <see cref="DalDoesNotExistException"/> if the assignment does not exist.
    /// </summary>
    /// <param name="id">The ID of the assignment to delete.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        if (Read(id) != null)
        {
            DataSource.Assignments.RemoveAll(assignment => assignment.Id == id);
        }
        else
        {
            throw new DalDoesNotExistException($"Assignment with ID={id} DoesNotExist");
        }
    }

    /// <summary>
    /// Deletes all assignments from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Assignments.Clear();
    }

    /// <summary>
    /// Reads an assignment by its ID.
    /// </summary>
    /// <param name="id">The ID of the assignment to read.</param>
    /// <returns>The assignment, or <c>null</c> if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        return DataSource.Assignments.FirstOrDefault(assignment => assignment.Id == id);
    }

    /// <summary>
    /// Reads an assignment based on a filter function.
    /// </summary>
    /// <param name="filter">A function to filter the assignments.</param>
    /// <returns>The first assignment matching the filter, or <c>null</c> if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        return DataSource.Assignments.FirstOrDefault(filter);
    }

    /// <summary>
    /// Reads all assignments, optionally filtered by a predicate.
    /// </summary>
    /// <param name="filter">An optional filter to apply to the assignments.</param>
    /// <returns>A collection of all assignments, or filtered assignments.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
  => filter == null
            ? DataSource.Assignments.Select(item => item)
            : DataSource.Assignments.Where(filter);

    // ...


    /// <summary>
    /// Updates an existing assignment.
    /// Throws <see cref="DalDoesNotExistException"/> if the assignment does not exist.
    /// </summary>
    /// <param name="item">The updated assignment data.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        int index = DataSource.Assignments.FindIndex(assignment => assignment.Id == item.Id);
        if (index != -1)
        {
            DataSource.Assignments[index] = item;
        }
        else
        {
            throw new DalDoesNotExistException($"Assignment with ID={item.Id} DoesNotExist");
        }
    }
}
