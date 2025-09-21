using DalApi;
using DO;
using System.Runtime.CompilerServices;

namespace Dal
{
    /// <summary>
    /// Implementation of the IVolunteer interface for managing Volunteer data.
    /// </summary>
    internal class VolunteerImplementation : IVolunteer
    {
        /// <summary>
        /// Creates a new Volunteer and adds it to the data source.
        /// Throws an exception if a Volunteer with the same ID already exists.
        /// </summary>
        /// <param name="item">The Volunteer to be created.</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void Create(Volunteer item)
        {
            if (Read(item.Id) != null)
            {
                throw new DalAlreadyExistsException($"Volunteer with ID={item.Id} already exists");
            }
            else
            {
                DataSource.Volunteers.Add(item);
            }
        }

        /// <summary>
        /// Deletes a Volunteer by ID.
        /// Throws an exception if the Volunteer with the given ID does not exist.
        /// </summary>
        /// <param name="id">The ID of the Volunteer to be deleted.</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void Delete(int id)
        {
            if (Read(id) != null)
            {
                DataSource.Volunteers.RemoveAll(volunteer => volunteer.Id == id);
            }
            else
            {
                throw new DalDoesNotExistException($"Volunteer with ID={id} DoesNotExist");
            }
        }

        /// <summary>
        /// Deletes all Volunteers from the data source.
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void DeleteAll()
        {
            DataSource.Volunteers.Clear();
        }

        /// <summary>
        /// Reads a Volunteer by its ID.
        /// </summary>
        /// <param name="id">The ID of the Volunteer to be read.</param>
        /// <returns>The Volunteer with the specified ID, or null if not found.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public Volunteer? Read(int id)
        {
            Volunteer volunteer = DataSource.Volunteers.FirstOrDefault(volunteer => volunteer.Id == id);
            if (volunteer != null)
                return volunteer;
            return null;
        }

        /// <summary>
        /// Reads a Volunteer based on a custom filter.
        /// </summary>
        /// <param name="filter">The filter to apply to the Volunteer list.</param>
        /// <returns>The first Volunteer that matches the filter, or null if none is found.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public Volunteer? Read(Func<Volunteer, bool> filter)
        {
            return DataSource.Volunteers.FirstOrDefault(filter);
        }

        /// <summary>
        /// Reads all Volunteers that match a custom filter.
        /// </summary>
        /// <param name="filter">The filter to apply to the Volunteer list (optional).</param>
        /// <returns>An enumerable of Volunteers matching the filter, or all Volunteers if no filter is provided.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null) // stage 2
            => filter == null
            ? DataSource.Volunteers.Select(item => item)
            : DataSource.Volunteers.Where(filter);

        /// <summary>
        /// Updates an existing Volunteer in the data source.
        /// Throws an exception if the Volunteer with the specified ID does not exist.
        /// </summary>
        /// <param name="item">The Volunteer to be updated.</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void Update(Volunteer item)
        {
            int index = DataSource.Volunteers.FindIndex(volunteer => volunteer.Id == item.Id);
            if (index != -1)
            {
                DataSource.Volunteers[index] = item;
            }
            else
            {
                throw new DalDoesNotExistException($"Volunteer with ID={item.Id} DoesNotExist");
            }
        }
    }
}
