namespace DalApi
{
    /// <summary>
    /// Generic CRUD interface for managing data entities.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    public interface ICrud<T> where T : class
    {
        /// <summary>Creates a new entity.</summary>
        void Create(T item);

        /// <summary>Reads an entity by ID.</summary>
        T? Read(int id);

        /// <summary>Reads the first entity matching a condition.</summary>
        T? Read(Func<T, bool> filter);

        /// <summary>Reads all entities, optionally filtered.</summary>
        IEnumerable<T> ReadAll(Func<T, bool>? filter = null);

        /// <summary>Updates an existing entity.</summary>
        void Update(T item);

        /// <summary>Deletes an entity by ID.</summary>
        void Delete(int id);

        /// <summary>Deletes all entities.</summary>
        void DeleteAll();
    }
}
