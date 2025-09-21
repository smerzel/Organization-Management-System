using System.Runtime.CompilerServices;

namespace Dal
{
    /// <summary>
    /// Static class responsible for managing configuration settings.
    /// Provides properties and methods for handling call and assignment IDs, clock settings, and risk range.
    /// </summary>
    internal static class Config
    {
        // Initial values for call and assignment IDs
        internal const int numberCall = 1;
        internal const int assignmentId = 1;

        // Next available call and assignment IDs
        private static int nextCallId = numberCall;
        private static int nextAssignmentId = assignmentId;

        /// <summary>
        /// Gets the next available Call ID and increments the internal counter.
        /// </summary>
        internal static int NextCallId { get => nextCallId++; }

        /// <summary>
        /// Gets the next available Assignment ID and increments the internal counter.
        /// </summary>
        
        internal static int NextAssignmentId { get => nextAssignmentId++; }

        // Clock setting, initially set to the current date and time
        internal static DateTime Clock { get; set; } = DateTime.Now;

        // Default risk range (set to 1 second)

        internal static TimeSpan RiskRange { get; set; } = TimeSpan.FromSeconds(1);

        /// <summary>
        /// Resets the configuration to its initial state, including resetting the IDs and clock.
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        internal static void Reset()
        {
            nextCallId = numberCall;
            nextAssignmentId = assignmentId;
            RiskRange = TimeSpan.FromSeconds(1);
            Clock = DateTime.Now;
        }
    }
}
