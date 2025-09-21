
namespace BO;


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
public enum OpenCallSortingField
{
    Id,
    TypeCall,
    Description,
    Adress,
    OpeningTimeCall,
    MaxTimeFinishCall,
    CallDistanceFromVolunteer
}
public enum CloseCallSortingField
{
    Id,
    CallType,
    CallFullAddress
  
   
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
    licentiousness,
    None
}

/// <summary>
/// Represents the status of a call.
/// </summary>
public enum Status
{
    /// <summary>The call is open and waiting for assignment.</summary>
    Open,
    /// <summary>A volunteer is currently handling the call.</summary>
    IsBeingTreated,
    IsBeingTreatedAtRisk,
    /// <summary>The call has been resolved and closed.</summary>
    Closed,
    /// <summary>The call was not handled in time and expired.</summary>
    Expired,
    /// <summary>An open call that has been marked as high-risk.</summary>
    OpenAtRisk,
    All

}
public enum CallSortParams
{
    /// <summary>Sort by call ID.</summary>
    Id,
    /// <summary>Sort by opening time of the call.</summary>
    OpeningTime,
    /// <summary>Sort by maximum time allowed for the call to finish.</summary>
    CallFinishMaximumTime,
    /// <summary>Sort by status of the call.</summary>
    Status
}
public enum CallFilterParams
{
    Status
}
/// <summary>
/// Defines possible filters for volunteers.
/// </summary>
public enum VolunteerFilterParams
{
    TypeOfTransportation,
    Role,
    CallType
}
public enum TypeOfTransportation
{
   
    Car,
    Motorcycle, 
    All,
    None
}
public enum SortVolunteer
{
    /// <summary>Filter by volunteer ID.</summary>
    Id,
    /// <summary>Filter by full name of the volunteer.</summary>
    FullName,
    /// <summary>Filter by maximum distance a volunteer can travel.</summary>
    Distance,
    /// <summary>Filter by whether the volunteer is carrying a weapon.</summary>
    carryingWeapon,
    None

}
public enum SortCall
{
    /// <summary>Filter by volunteer ID.</summary>
    Id,
    /// <summary>Filter by full name of the volunteer.</summary>
    OpeningTime,
    /// <summary>Filter by maximum distance a volunteer can travel.</summary>
    CallFinishMaximumTimeeningTime,
    /// <summary>Filter by whether the volunteer is carrying a weapon.</summary>
   
}
/// <summary>
/// Represents different units of time.
/// </summary>
public enum TimeUnit
{
    /// <summary>Time measured in minutes.</summary>
    Minute,

    /// <summary>Time measured in hours.</summary>
    Hour,
    /// <summary>Time measured in days.</summary>
    Day,
    /// <summary>Time measured in months.</summary>
    Month,
    Year
}

/// <summary>
/// Represents different statuses of a call in progress.
/// </summary>
public enum CallStatus
{
    /// <summary>The call is currently being handled.</summary>
    InTreatment,

    /// <summary>The call is being treated as high-risk.</summary>
    InRiskTreatment
}

/// <summary>
/// Defines fields for sorting or filtering calls in a list.
/// </summary>
public enum CallInListField
{
    /// <summary>Sort or filter by call ID.</summary>
    Id,
    /// <summary>Sort or filter by address of the call.</summary>
    address,
    /// <summary>Sort or filter by latitude coordinate.</summary>
    OpeningTime,
    /// <summary>Sort or filter by longitude coordinate.</summary>
    CallFinishMaximumTime,
    /// <summary>Sort or filter by type of call.</summary>
    CallType
}