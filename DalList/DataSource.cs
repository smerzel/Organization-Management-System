namespace Dal
{
    /// <summary>
    /// Static class holding the in-memory data collections for Volunteers, Calls, and Assignments.
    /// </summary>
    internal static class DataSource
    {
        /// <summary>
        /// List of all Volunteers.
        /// </summary>
        internal static List<DO.Volunteer> Volunteers { get; } = new();

        /// <summary>
        /// List of all Calls.
        /// </summary>
        internal static List<DO.Call> Calls { get; } = new();

        /// <summary>
        /// List of all Assignments.
        /// </summary>
        internal static List<DO.Assignment> Assignments { get; } = new();
    }
}
