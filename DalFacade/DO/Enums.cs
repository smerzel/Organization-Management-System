namespace DO;

/// <summary>
/// Represents different roles in the system.
/// </summary>
public enum Role
{
    /// <summary>Manager of the system.</summary>
    Manager,
    /// <summary>Volunteer in the system.</summary>
    Volunteer
}

/// <summary>
/// Defines types of distance measurements.
/// </summary>
public enum DistanceType
{
    /// <summary>Direct (aerial) distance between two points.</summary>
    AerialDistance,
    /// <summary>Distance measured for walking.</summary>
    WalkingDistance,
    /// <summary>Distance measured for driving.</summary>
    DrivingDistance
}

/// <summary>
/// Describes the outcome of call handling completion.
/// </summary>
public enum TypeOfCallHandlingCompletion
{
    /// <summary>The call was successfully treated.</summary>
    WasTreated,
    /// <summary>The caller canceled the request themselves.</summary>
    SelfCancellation,
    /// <summary>The request was canceled by an administrator.</summary>
    CancelingAnAdministrator,
    /// <summary>The call was canceled because it expired.</summary>
    CancellationHasExpired
}

/// <summary>
/// Represents different types of calls.
/// </summary>
public enum CallType
{
    /// <summary>Call related to thefts.</summary>
    Thefts,
    /// <summary>Call related to licentiousness.</summary>
    licentiousness
}
//הוספנו
public enum TypeOfTransportation
{

    Motorcycle,
    None,
    Car
}
