using BO;

namespace BlApi;
using System.Configuration;


public interface ICall : IObservable
{
    /// <summary>
    /// Gets the number of calls.
    /// </summary>
    int[] GetAmountCalls();
    /// <summary>
    /// Gets a list of calls with optional filters and sorting.
    /// </summary>
    //IEnumerable<BO.CallInList> GetCallInList(BO.CallInListField? CallTypeForFilter, object? value, BO.CallInListField? CallTypeForSorting);
    IEnumerable<BO.CallInList> GetCallInList(BO.CallFilterParams? CallTypeForFilter, object? value, BO.SortCall? CallTypeForSorting);
    /// <summary>
    /// Gets the details of a specific call.
    /// </summary>
    BO.Call GetCallDetails(int id);
    /// <summary>
    /// Updates the details of a call.
    /// </summary>
    void UpdateCallDetails(BO.Call boCall);
    public void CancelAssignment(int callId);

    /// <summary>
    /// Deletes a call by ID.
    /// </summary>
    void DeleteCall(int id);
    /// <summary>
    /// Creates a new call.
    /// </summary>
    void CreateCall(BO.Call boCall);
    /// <summary>
    /// Gets a list of closed calls.
    /// </summary>
    public IEnumerable<BO.ClosedCallInList> GetClosedCallList(int volunteerId, BO.CallType? callType, BO.CloseCallSortingField? sortField);
    /// <summary>
    /// Gets a list of open calls.
    /// </summary>
    public List<BO.OpenCallInList> GetOpenCallList(int volunteerId, BO.CallType? callType = null, BO.CallInListField? sortBy = null);
    /// <summary>
    /// Updates the treatment status to 'end of treatment'.
    /// </summary>
    void EndOfTreatmentUpdate(int volunteerId, int assigmentId);
    /// <summary>
    /// Undoes the treatment update.
    /// </summary>
    void UndoOfTreatmentUpdate(int volunteerId, int assigmentId);
    /// <summary>
    /// Chooses a call for treatment.
    /// </summary>
    public void ChoosingCallForTreatment(int volunteerId, int callId);
   
   public int? GetVolunteerIdByCallId(int callId);
    public void SendAssignmentCancellationEmail(int volunteerId);

}