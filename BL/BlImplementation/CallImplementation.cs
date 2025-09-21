
using BO;
using DalApi;
using DO;
using Helpers;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Configuration;


namespace BlImplementation;
internal class CallImplementation : BlApi.ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    /// <summary>
    /// Chooses a call for treatment by a volunteer.
    /// </summary>
    /// 
    public void AddObserver(Action listObserver) =>
        CallManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
        CallManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
        CallManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
       CallManager.Observers.RemoveObserver(id, observer); //stage 5
    public void ChoosingCallForTreatment(int volunteerId, int callId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        IEnumerable<DO.Assignment> callAssignments;

        lock (AdminManager.BlMutex)
        {
            callAssignments = _dal.Assignment.ReadAll(assignment =>
                assignment.CallId == callId &&
                assignment.ActualCallHandlingCompletionTime == null &&
                assignment.TypeOfCallHandlingCompletion == null);
        }

        if (callAssignments.Any())
        {
            throw new BO.BlAlreadyExistsException($"Call with ID={callId} is already being handled.");
        }

        // בדיקת פקיעת זמן קריאה
        DO.Call? call;
        lock (AdminManager.BlMutex)
        {
            call = _dal.Call.Read(callId);
        }

        if (call == null)
            throw new BO.BlDoesNotExistException($"Call with ID={callId} does not exist.");

        if (call.CallFinishMaximumTime.HasValue && call.CallFinishMaximumTime.Value < ClockManager.Now)
            throw new BO.BlDoesNotExistException($"Call with ID={callId} has expired.");

        var newAssignment = new DO.Assignment
        {
            VolunteerId = volunteerId,
            CallId = callId,
            CallHandlingEntryTime = ClockManager.Now,
            ActualCallHandlingCompletionTime = null,
            TypeOfCallHandlingCompletion = null
        };

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Assignment.Create(newAssignment);
            }

            CallManager.Observers.NotifyItemUpdated(callId);
            VolunteerManager.Observers.NotifyListUpdated();
            CallManager.Observers.NotifyListUpdated();
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"CALL with ID={callId} already exists", ex);
        }
    }




    /// <summary>
    /// Creates a new call.
    /// </summary>

    //public void CreateCall(BO.Call boCall)
    //{

    //    AdminManager.ThrowOnSimulatorIsRunning();
    //    // בדיקת כתובת
    //    if (!Tools.IsValidAddress(boCall.CallFullAddress))
    //        throw new BO.BlInvalidValueException("Address is not valid");

    //    // יצירת מזהה ייחודי זמני לזיהוי הקריאה לאחר ההוספה
    //    string uniqueMarker = Guid.NewGuid().ToString();
    //    string descriptionWithMarker = $"{boCall.VerbalDescription} [UID:{uniqueMarker}]";

    //    // יצירת הקריאה עם קואורדינטות זמניות
    //    var doCall = new DO.Call(
    //        Id: 0,
    //        CallType: (DO.CallType)boCall.CallType,
    //        CallFullAddress: boCall.CallFullAddress,
    //        Latitude: -1,
    //        Longitude: -1,
    //        OpeningTime: boCall.OpeningTime,
    //        CallFinishMaximumTime: boCall.CallFinishMaximumTime,
    //        VerbalDescription: descriptionWithMarker
    //    );

    //    try
    //    {
    //        lock (AdminManager.BlMutex)
    //        {
    //            _dal.Call.Create(doCall);
    //        }


    //    }
    //    catch (DO.DalAlreadyExistsException ex)
    //    {
    //        throw new BO.BlAlreadyExistsException($"Call already exists", ex);
    //    }

    //    // שליפת הקריאה לפי המזהה הייחודי
    //    DO.Call? createdCall = null;
    //    lock (AdminManager.BlMutex)
    //    {
    //        createdCall = _dal.Call.ReadAll()
    //            .FirstOrDefault(c => c.VerbalDescription.Contains(uniqueMarker));
    //    }

    //    if (createdCall == null)
    //    {
    //        Console.WriteLine("⚠ Warning: Could not locate created call for coordinate update.");
    //        return;
    //    }

    //    // ניקוי התיאור מה־UID
    //    var cleanedCall = createdCall with
    //    {
    //        VerbalDescription = createdCall.VerbalDescription.Replace($" [UID:{uniqueMarker}]", "")
    //    };

    //    lock (AdminManager.BlMutex)
    //    {
    //        _dal.Call.Update(cleanedCall);
    //    }

    //    // הפעלת עדכון קואורדינטות אסינכרוני
    //    _ = CallManager.UpdateCallCoordinatesAsync(cleanedCall);
    //}

    public void CreateCall(BO.Call boCall)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        string marker = Guid.NewGuid().ToString();
        string taggedAddress = $"{boCall.CallFullAddress} [MARKER:{marker}]";

        // יוצרים אובייקט DO.Call עם Id=0 (ה-DAL ייתן Id חדש)
        var doCall = new DO.Call(
            0,
            (DO.CallType)boCall.CallType,
            taggedAddress,
            -1,
            -1,
            DateTime.Now,
            boCall.VerbalDescription,
            boCall.CallFinishMaximumTime
        );

        // יצירת הקריאה ב-DAL
        lock (AdminManager.BlMutex)
        {
            _dal.Call.Create(doCall);
        }

        // קוראים את כל הקריאות כדי למצוא את הקריאה שיצרנו לפי ה-marker
        DO.Call? createdCall;
        lock (AdminManager.BlMutex)
        {
            createdCall = _dal.Call.ReadAll()
                .FirstOrDefault(c => c.CallFullAddress.Contains(marker));
        }

        // אם לא נמצא - יוצאים
        if (createdCall == null || createdCall.Id <= 0)
        {
            Console.WriteLine("⚠ Could not find the created call or Id invalid.");
            return;
        }

        // יוצרים אובייקט חדש עם הכתובת נקייה מה-marker, וה-Id התקין
        var cleanedCall = new DO.Call(
            createdCall.Id,
            createdCall.CallType,
            createdCall.CallFullAddress.Replace($" [MARKER:{marker}]", ""),
            createdCall.Latitude,
            createdCall.Longitude,
            createdCall.OpeningTime,
            createdCall.VerbalDescription,
            createdCall.CallFinishMaximumTime
        );

        // עדכון הקריאה ב-DAL עם הכתובת המתוקנת
        lock (AdminManager.BlMutex)
        {
            _dal.Call.Update(cleanedCall);
        }

        // קוראים את ה-Update של הקורדינטות (אסינכרוני, לא מחכה לתוצאה)
        _ = CallManager.UpdateCallCoordinatesAsync(cleanedCall);
    }







    public void DeleteCall(int id)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Call? call;

        lock (AdminManager.BlMutex)
        {
            call = _dal.Call.Read(id);
        }

        if (call == null)
            throw new BO.BlDoesNotExistException($"Call with ID {id} does not exist.");

        BO.Status status = CallManager.DetermineStatus(call.Id);

        List<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = _dal.Assignment.ReadAll().Where(a => a.CallId == id).ToList();
        }

        if (assignments.Count > 0)
        {
            throw new BO.BlDeletionImpossible($"Cannot delete call ID {id} because it has {assignments.Count} assignment(s). Please cancel or delete the assignments first.");
        }

        if (status != BO.Status.Open)
        {
            throw new BO.BlDeletionImpossible($"Cannot delete call ID {id} because its status is '{status}'. Only calls with status 'Open' can be deleted.");
        }

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Call.Delete(id);
            }
            CallManager.Observers.NotifyListUpdated();
        }
        catch (DO.DalDeletionImpossible ex)
        {
            throw new BO.BlDeletionImpossible($"Call with ID {id} was not deleted due to data layer restrictions.", ex);
        }
    }


    /// <summary>
    /// Updates the call details after treatment.
    /// </summary>
    public void EndOfTreatmentUpdate(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer doVolunteer;
        DO.Assignment doAssignment;

        try
        {
            lock (AdminManager.BlMutex)
            {
                doVolunteer = _dal.Volunteer.Read(volunteerId);
                doAssignment = _dal.Assignment.Read(assignmentId);
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with out assignment ", ex);
        }

        if (doAssignment.VolunteerId != volunteerId)
        {
            throw new BO.BlInvalidValueException("Assignment is not in progress or has expired.");
        }

        if (doAssignment.ActualCallHandlingCompletionTime != null)
        {
            throw new BO.BlInvalidValueException("Assignment has already been completed or is no longer valid.");
        }

        var assignmentUpdate = new DO.Assignment
        {
            Id = assignmentId,
            VolunteerId = volunteerId,
            CallId = doAssignment.CallId,
            ActualCallHandlingCompletionTime = ClockManager.Now,
            TypeOfCallHandlingCompletion = DO.TypeOfCallHandlingCompletion.WasTreated
        };

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Assignment.Update(assignmentUpdate);
            }
            VolunteerManager.Observers.NotifyItemUpdated(assignmentUpdate.Id);
            VolunteerManager.Observers.NotifyListUpdated();
            CallManager.Observers.NotifyListUpdated();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with out assignment ", ex);
        }
    }

    /// <summary>
    /// Returns an array representing the count of calls grouped by their status.
    /// </summary>
    public int[] GetAmountCalls()
    {
        List<DO.Call> doCalls;

        // שליפה בטוחה של הקריאות ברשימה קונקרטית
        lock (AdminManager.BlMutex)
        {
            doCalls = _dal.Call.ReadAll().ToList();
        }

        // קיבוץ לפי סטטוס
        var statusGroups = doCalls
            .GroupBy(call => CallManager.DetermineStatus(call.Id))
            .ToDictionary(group => group.Key, group => group.Count());

        // יצירת מערך תוצאות לפי הסדר של ה־enum
        var result = Enum.GetValues(typeof(BO.Status))
            .Cast<BO.Status>()
            .Select(status => statusGroups.TryGetValue(status, out int count) ? count : 0)
            .ToArray();

        return result;
    }

    /// <summary>
    /// Gets detailed information about a call.
    /// </summary>
    public BO.Call? GetCallDetails(int id)
    {
        try
        {
            DO.Call? doCall;

            // שליפת הקריאה עצמה
            lock (AdminManager.BlMutex)
            {
                doCall = _dal.Call.Read(c => c.Id == id);
            }

            if (doCall == null)
                return null;

            // שליפת כל ההשמות לקריאה
            List<DO.Assignment> doAssignments;
            lock (AdminManager.BlMutex)
            {
                doAssignments = _dal.Assignment.ReadAll(c => c.CallId == id).ToList();
            }

            List<BO.CallAssignInList> assignmentListForCall = new();

            foreach (var assignment in doAssignments)
            {
                DO.Volunteer? doVolunteer;
                lock (AdminManager.BlMutex)
                {
                    doVolunteer = _dal.Volunteer.Read(v => v.Id == assignment.VolunteerId);
                }

                if (doVolunteer != null)
                {
                    assignmentListForCall.Add(new BO.CallAssignInList
                    {
                        VolunteerId = assignment.VolunteerId,
                        FullName = doVolunteer.FullName,
                        CallHandlingEntryTime = assignment.CallHandlingEntryTime,
                        ActualCallHandlingCompletionTimeActualCallHandlingCompletionTime = assignment.ActualCallHandlingCompletionTime,
                        // טיפול בערך Nullable נכון:
                        TypeOfCallHandlingCompletion = assignment.TypeOfCallHandlingCompletion.HasValue
                            ? (BO.TypeOfCallHandlingCompletion)assignment.TypeOfCallHandlingCompletion.Value
                            : (BO.TypeOfCallHandlingCompletion?)null
                    });
                }
            }

            // בניית האובייקט הסופי – מחוץ ל־lock
            return new BO.Call
            {
                Id = id,
                CallType = (BO.CallType)doCall.CallType,
                Latitude = doCall.Latitude,
                Longitude = doCall.Longitude,
                CallFullAddress = doCall.CallFullAddress,
                OpeningTime = doCall.OpeningTime,
                CallFinishMaximumTime = doCall.CallFinishMaximumTime,
                VerbalDescription = doCall.VerbalDescription,
                ListOfAssignmentsForCalls = assignmentListForCall,
                 Status = CallManager.DetermineStatus(id)
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching call details: {ex.Message}", ex);
        }
    }






    public IEnumerable<BO.CallInList> GetCallInList(
        BO.CallFilterParams? filterByField,
        object? filterValue,
        BO.SortCall? sortByField)
    {
        List<DO.Call> doCalls;
        lock (AdminManager.BlMutex)
        {
            doCalls = _dal.Call.ReadAll().ToList();
        }

        var callIds = doCalls.Select(c => c.Id).ToList();

        List<DO.Assignment> allAssignments;
        lock (AdminManager.BlMutex)
        {
            allAssignments = _dal.Assignment
                .ReadAll(a => callIds.Contains(a.CallId))
                .ToList();
        }

        var volunteerIds = allAssignments
            .Select(a => a.VolunteerId)
            .Distinct()
            .ToList();

        Dictionary<int, DO.Volunteer> volunteers;
        lock (AdminManager.BlMutex)
        {
            volunteers = volunteerIds
                .Select(id => _dal.Volunteer.Read(id))
                .Where(v => v != null)
                .ToDictionary(v => v.Id!);
        }

        var callInList = doCalls
            .Select(call =>
            {
                var assignmentsForCall = allAssignments
                    .Where(a => a.CallId == call.Id)
                    .ToList();

                var lastAssignment = assignmentsForCall
                    .OrderByDescending(a => a.CallHandlingEntryTime)
                    .FirstOrDefault();

                string? lastVolunteerName = null;
                if (lastAssignment != null && volunteers.TryGetValue(lastAssignment.VolunteerId, out var volunteer))
                {
                    lastVolunteerName = volunteer.FullName;
                }

                TimeSpan? treatmentTime = null;
                if (lastAssignment?.ActualCallHandlingCompletionTime != null)
                {
                    treatmentTime = lastAssignment.ActualCallHandlingCompletionTime.Value - call.OpeningTime;
                }

                TimeSpan? remainingTime = null;
                if (call.CallFinishMaximumTime.HasValue)
                {
                    var finishTime = call.CallFinishMaximumTime.Value;
                    var now = ClockManager.Now;

                    // ✅ אם הקריאה טופלה בפועל — הזמן שנותר הוא אפס
                    bool wasHandled = assignmentsForCall.Any(a => a.ActualCallHandlingCompletionTime != null);

                    if (wasHandled)
                    {
                        remainingTime = TimeSpan.Zero;
                    }
                    else
                    {
                        var r = finishTime - now;
                        remainingTime = r > TimeSpan.Zero ? r : TimeSpan.Zero;
                    }
                }

                return new BO.CallInList
                {
                    Id = lastAssignment?.Id,
                    CallId = call.Id,
                    CallType = (BO.CallType)call.CallType,
                    OpeningTime = call.OpeningTime,
                    RemainingTimeToDeadline = remainingTime,
                    LastVolunteerName = lastVolunteerName,
                    TreatmentCompletionTime = treatmentTime,
                    Status = CallManager.DetermineStatus(call.Id),
                    TotalAllocations = assignmentsForCall.Count
                };
            });

        if (filterByField.HasValue && filterValue != null)
        {
            callInList = filterByField.Value switch
            {
                BO.CallFilterParams.Status => ((BO.Status)Enum.Parse(typeof(BO.Status), filterValue.ToString() ?? "")) == BO.Status.All
                    ? callInList
                    : callInList.Where(call =>
                        call.Status == (BO.Status)Enum.Parse(typeof(BO.Status), filterValue.ToString() ?? "")),
                _ => callInList
            };
        }

        if (sortByField.HasValue)
        {
            callInList = sortByField.Value switch
            {
                BO.SortCall.Id => callInList.OrderBy(call => call.Id),
                BO.SortCall.OpeningTime => callInList.OrderBy(call => call.OpeningTime),
                _ => callInList
            };
        }

        return callInList.ToList();
    }



    public IEnumerable<ClosedCallInList> GetClosedCallList(int id, BO.CallType? callType, BO.CloseCallSortingField? sortField)
    {
        List<DO.Assignment> assignments;
        List<DO.Call> calls;

        lock (AdminManager.BlMutex)
        {
            assignments = _dal.Assignment.ReadAll()
                .Where(a => a.VolunteerId == id )//&& a.TypeOfCallHandlingCompletion.HasValue)
                .ToList();

            calls = assignments
                .Select(a => _dal.Call.Read(a.CallId))
                .Distinct()
                .ToList();
        }

        if (callType.HasValue)
        {
            calls = calls
                .Where(c => (BO.CallType)c.CallType == callType.Value)
                .ToList();
        }

        if (sortField.HasValue)
        {
            switch (sortField.Value)
            {
                case BO.CloseCallSortingField.Id:
                    calls = calls.OrderBy(c => c.Id).ToList();
                    break;

                //case BO.CloseCallSortingField.address:
                //    calls = calls.OrderBy(c => c.CallFullAddress).ToList();
                //    break;

                //case BO.CallInListField.Latitude:
                //    calls = calls.OrderBy(c => c.Latitude).ToList();
                //    break;

                //case BO.CallInListField.Longitude:
                //    calls = calls.OrderBy(c => c.Longitude).ToList();
                //    break;

                case BO.CloseCallSortingField.CallType:
                    calls = calls.OrderBy(c => c.CallType).ToList();
                    break;
            }
        }
        else
        {
            calls = calls.OrderBy(c => c.Id).ToList();
        }

        var closedCalls = calls.Select(c => new BO.ClosedCallInList
        {
            Id = c.Id,
            CallType = (BO.CallType)c.CallType,
            CallFullAddress = c.CallFullAddress,
            OpeningTime = c.OpeningTime,
        });

        return closedCalls.ToList();
    }


    /// <summary>
    /// Retrieves a list of open calls for a volunteer with optional filtering.
    /// </summary>


    public List<BO.OpenCallInList> GetOpenCallList(int volunteerId, BO.CallType? callType = null, BO.CallInListField? sortBy = null)
    {
        DO.Volunteer? volunteer;
        lock (AdminManager.BlMutex)
        {
            volunteer = _dal.Volunteer.Read(volunteerId);
        }

        if (volunteer == null)
            throw new Exception($"Volunteer with ID {volunteerId} not found");

        List<DO.Call> allCalls;
        lock (AdminManager.BlMutex)
        {
            allCalls = _dal.Call.ReadAll().ToList();
        }

        // סינון סטטוס מחוץ ל-lock, כי CallManager.DetermineStatus כנראה קורא ל-DAL
        var openCalls = allCalls
            .Where(c => CallManager.DetermineStatus(c.Id) == BO.Status.Open ||
                        CallManager.DetermineStatus(c.Id) == BO.Status.OpenAtRisk)
            .ToList();

        var result = openCalls
            .Select(c => new BO.OpenCallInList
            {
                Id = c.Id,
                CallType = (BO.CallType)c.CallType,
                VerbalDescription = c.VerbalDescription,
                CallFullAddress = c.CallFullAddress,
                OpeningTime = c.OpeningTime,
                CallFinishMaximumTime = c.CallFinishMaximumTime,
                CallDistanceFromTheVolunteer = Helpers.CallManager.GetDistance(volunteer, c)
            })
            .ToList();

        if (callType.HasValue)
        {
            result = result.Where(c => c.CallType == callType.Value).ToList();
        }

        result = result.Where(c => c.CallDistanceFromTheVolunteer <= volunteer.MaximumDistance).ToList();

        result = sortBy switch
        {
            BO.CallInListField.CallType => result.OrderBy(c => c.CallType).ToList(),
            BO.CallInListField.address => result.OrderBy(c => c.CallFullAddress).ToList(),
            BO.CallInListField.OpeningTime => result.OrderBy(c => c.OpeningTime).ToList(),
            BO.CallInListField.CallFinishMaximumTime => result.OrderBy(c => c.CallFinishMaximumTime).ToList(),
            _ => result.OrderBy(c => c.Id).ToList()
        };

        return result;
    }



    /// <summary>
    /// Cancels an assignment (undo treatment update) if allowed.
    /// </summary>
    public void UndoOfTreatmentUpdate(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        DO.Volunteer doVolunteer;
        DO.Assignment doAssignment;

        try
        {
            lock (AdminManager.BlMutex)
            {
                doVolunteer = _dal.Volunteer.Read(volunteerId);
                doAssignment = _dal.Assignment.Read(assignmentId);
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call without assignment", ex);
        }

        // בדיקת הרשאות
        if (doVolunteer.Role != DO.Role.Manager && volunteerId != doAssignment.VolunteerId)
        {
            throw new BO.BlNoAccessPermissionException("Unauthorized cancellation attempt.");
        }

        // אפשר לבטל רק אם הקריאה עוד לא הסתיימה
        if (doAssignment.ActualCallHandlingCompletionTime != null || doAssignment.TypeOfCallHandlingCompletion != null)
        {
            throw new BO.BlInvalidValueException("Assignment has already been completed and cannot be canceled.");
        }

        // עדכון בטוח - יצירת עותק עם שדות מעודכנים בלבד
        var updatedAssignment = doAssignment with
        {
            ActualCallHandlingCompletionTime = ClockManager.Now,
            TypeOfCallHandlingCompletion = doAssignment.VolunteerId == volunteerId
                ? DO.TypeOfCallHandlingCompletion.SelfCancellation
                : DO.TypeOfCallHandlingCompletion.CancelingAnAdministrator
        };

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Assignment.Update(updatedAssignment);
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error updating assignment: {ex.Message}", ex);
        }

        // עדכון ממשק משתמש
        VolunteerManager.Observers.NotifyListUpdated();
        CallManager.Observers.NotifyItemUpdated(doAssignment.CallId);
        CallManager.Observers.NotifyListUpdated();
    }



    /// <summary>
    /// Updates call details with validations.
    /// </summary>
    public void UpdateCallDetails(BO.Call boCall)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        if (boCall.CallFinishMaximumTime.HasValue && boCall.CallFinishMaximumTime.Value <= boCall.OpeningTime)
        {
            throw new BO.BlInvalidValueException("finish time is not valid");
        }

        if (!Tools.IsValidAddress(boCall.CallFullAddress))
        {
            throw new BO.BlInvalidValueException("Address is not valid");
        }

        var doCall = new DO.Call
        (
            boCall.Id,
            (DO.CallType)boCall.CallType,
            boCall.CallFullAddress,
            boCall.Latitude,
            boCall.Longitude,
            boCall.OpeningTime,
            boCall.VerbalDescription,
            boCall.CallFinishMaximumTime
        );

        lock (AdminManager.BlMutex)
        {
            _dal.Call.Update(doCall);
        }
        CallManager.Observers.NotifyItemUpdated(doCall.Id);
        CallManager.Observers.NotifyListUpdated();

        _ = CallManager.UpdateCallCoordinatesAsync(doCall);
    }

    
    public void CancelAssignment(int callId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        DO.Assignment assignment;
        int volunteerId;

        lock (AdminManager.BlMutex)
        {
            assignment = _dal.Assignment.Read(a => a.Id == callId)
                ?? throw new BO.BlDoesNotExistException("No assignment found for this call.");

            if (assignment.ActualCallHandlingCompletionTime != null)
                throw new BO.BlInvalidValueException("Cannot cancel an assignment that is already completed.");

            volunteerId = assignment.VolunteerId; // ← לשים לב שהשדה הזה קיים

            var updated = assignment with
            {
                ActualCallHandlingCompletionTime = AdminManager.Now,
                TypeOfCallHandlingCompletion = DO.TypeOfCallHandlingCompletion.CancelingAnAdministrator
            };

            _dal.Assignment.Update(updated);
        }

        // קריאות למשקיפים:
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId); // ← זו השורה שתחייה לך את העדכון ב־UI של מתנדב
        VolunteerManager.Observers.NotifyListUpdated();
        CallManager.Observers.NotifyItemUpdated(callId);
        CallManager.Observers.NotifyListUpdated();
    }

    public int? GetVolunteerIdByCallId(int callId)
    {
        lock (AdminManager.BlMutex)
        {
            var assignment = _dal.Assignment.ReadAll(a => a.Id == callId).FirstOrDefault();

            if (assignment == null)
                throw new Exception("No assignment found for the given call ID.");


            return assignment.VolunteerId;
        }

    }
    public void SendAssignmentCancellationEmail(int volunteerId)
    {
        try
        {
            // קבלת פרטי המתנדב
            var bl = BlApi.Factory.Get();

            BO.Volunteer volunteerDetail;
            lock (AdminManager.BlMutex)
            {
                volunteerDetail = bl.Volunteer.GetVolunteerDetails(volunteerId);
            }

            if (volunteerDetail == null)
                throw new BlDoesNotExistException($"Volunteer with ID {volunteerId} not found.");

            // הגדרות אימייל
            string emailUser = ConfigurationManager.AppSettings["EmailUser"]
                ?? throw new Exception("Missing email user configuration.");
            string emailPassword = ConfigurationManager.AppSettings["EmailPassword"]
                ?? throw new Exception("Missing email password configuration.");

            // בניית ההודעה
            var message = new MailMessage
            {
                From = new MailAddress(emailUser, "Guardians Organization", Encoding.UTF8),
                Subject = "עדכון ביטול הקצאה",
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(volunteerDetail.Email));

            string htmlBody = $@"
        <html>
        <body>
            <h2>שלום {volunteerDetail.FullName},</h2>
            <p>ההקצאה שלך בוטלה על ידי מנהל המערכת.</p>
        </body>
        </html>";

            var htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");
            message.AlternateViews.Add(htmlView);

            // שליחת האימייל
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(emailUser, emailPassword),
                EnableSsl = true
            };

            client.Send(message);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to send cancellation email: {ex.Message}", ex);
        }
    }

}
