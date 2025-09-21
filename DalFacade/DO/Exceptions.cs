namespace DO;

/// <summary>
/// Exception thrown when a requested entity does not exist in the DAL.
/// </summary>
[Serializable]
public class DalDoesNotExistException : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public DalDoesNotExistException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when attempting to add an entity that already exists in the DAL.
/// </summary>
[Serializable]
public class DalAlreadyExistsException : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public DalAlreadyExistsException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when deletion of an entity in the DAL is not possible.
/// </summary>
[Serializable]
public class DalDeletionImpossible : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public DalDeletionImpossible(string? message) : base(message) { }
}
[Serializable]
public class DalXMLFileLoadCreateException : Exception
{
    /// <summary>Initializes a new instance with a specified error message.</summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public DalXMLFileLoadCreateException(string? message) : base(message) { }
}