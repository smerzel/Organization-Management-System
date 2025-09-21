
namespace BO;


    public class BlDoesNotExistException : Exception
    {
        /// <summary>Initializes a new instance with a specified error message.</summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public BlDoesNotExistException(string? message) : base(message) { }
        public BlDoesNotExistException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when attempting to add an entity that already exists in the DAL.
    /// </summary>
    [Serializable]
    public class BlAlreadyExistsException : Exception
    {
        /// <summary>Initializes a new instance with a specified error message.</summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public BlAlreadyExistsException(string? message) : base(message) { }
        public BlAlreadyExistsException(string message, Exception innerException)
                : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when deletion of an entity in the DAL is not possible.
    /// </summary>
    [Serializable]
    public class BlDeletionImpossible : Exception
    {
        /// <summary>Initializes a new instance with a specified error message.</summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public BlDeletionImpossible(string? message) : base(message) { }
        public BlDeletionImpossible(string message, Exception innerException)
            : base(message, innerException) { }
    }
    [Serializable]
    public class BlXMLFileLoadCreateException : Exception
    {
        /// <summary>Initializes a new instance with a specified error message.</summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public BlXMLFileLoadCreateException(string? message) : base(message) { }
        public BlXMLFileLoadCreateException(string message, Exception innerException)
    : base(message, innerException) { }
    }
[Serializable]
public class BlNoAccessPermissionException : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public BlNoAccessPermissionException(string? message) : base(message) { }

}
[Serializable]
public class BlInvalidValueException : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public BlInvalidValueException(string? message) : base(message) { }

}

