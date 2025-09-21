using DalApi;
using DO;

namespace Dal
{
    /// <summary>
    /// Implementation of the IDal interface, managing access to different data sources.
    /// Provides implementations for managing Volunteers, Calls, Assignments, and Config.
    /// </summary>
    sealed internal class DalList : IDal
    {
        public static IDal Instance { get; } = new DalList();
        private DalList() { }

        /// <summary>
        /// Property for accessing Volunteer data operations.
        /// </summary>
        public IVolunteer Volunteer { get; } = new VolunteerImplementation();

        /// <summary>
        /// Property for accessing Call data operations.
        /// </summary>
        public ICall Call { get; } = new CallImplementation();

        /// <summary>
        /// Property for accessing Assignment data operations.
        /// </summary>
        public IAssignment Assignment { get; } = new AssignmentImplementation();

        /// <summary>
        /// Property for accessing Config data operations.
        /// </summary>
        public IConfig Config { get; } = new ConfigImplementation();

        /// <summary>
        /// Resets the database by deleting all data in Volunteer, Call, and Assignment,
        /// and resetting the Config settings.
        /// </summary>
        public void ResetDB()
        {
            Volunteer.DeleteAll();
            Call.DeleteAll();
            Assignment.DeleteAll();
            Config.Reset();
        }
    }
}
