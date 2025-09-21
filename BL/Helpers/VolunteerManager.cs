using BlImplementation;
using DalApi;
using DO;
using System.Collections.Concurrent;
using System.Net.Mail;
using System.Text.RegularExpressions;


namespace Helpers;

internal static class VolunteerManager
{
    internal static ObserverManager Observers = new(); //stage 5 
    //private static IDal s_dal = Factory.Get; //stage 4
    //internal static ObserverManager Observers = new(); //stage 5 

    //internal static void PeriodicVolunteersUpdates(DateTime oldClock, DateTime newClock) //stage 4
    //{
    //    bool volunteerUpdated=false; //stage 5
    //    var list = s_dal.Volunteer.ReadAll().ToList();
    //    foreach (var doVolunteer in list) //stage 4
    //    {
    //        //if student study for more than MaxRange years
    //        //then student should be automatically updated to 'not active'
    //        //if (ClockManager.Now.Year - doVolunteer.RegistrationDate?.Year >= s_dal.Config.RiskRange) //stage 4
    //        //{
    //            volunteerUpdated = true; //stage 5
    //            s_dal.Volunteer.Update(doVolunteer with { Active = false }); //stage 4
    //            Observers.NotifyItemUpdated(doVolunteer.Id); //stage 5
    //        //}
    //    }
    //    //if the current year was changed
    //    //it means that we need to announce that the whole list of student was updated
    //    bool yearChanged = oldClock.Year != newClock.Year; //stage 5
    //    if (yearChanged || volunteerUpdated) //stage 5
    //        Observers.NotifyListUpdated();
    //}

    /// <summary>
    /// Calculates the distance in kilometers between two geographic points using the Haversine formula.
    /// </summary>
    internal static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // רדיוס כדור הארץ בק"מ
        double ToRadians(double angle) => angle * (Math.PI / 180);

        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }


    /// <summary>
    /// Validates if the given email is in a valid format.
    /// </summary>
    internal static bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zAZ0-9.-]+\.[a-zA-Z]{2,}$");
    }

    /// <summary>
    /// Validates if the given phone number is in a valid Israeli format.
    /// </summary>
    internal static bool IsValidPhone(string phone)
    {
        return Regex.IsMatch(phone, @"^05\d-?\d{7}$");
    }

    /// <summary>
    /// Validates if the full name is in a valid format.
    /// </summary>
    internal static bool IsValidFullName(string fullName)
    {
        return Regex.IsMatch(fullName, @"^[\p{L}]+([\s-][\p{L}]+)+$");
    }

    /// <summary>
    /// Validates if the address is in a valid format.
    /// </summary>


    /// <summary>
    /// Validates if the password meets required security criteria.
    /// </summary>
    internal static bool IsValidPassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false; // עכשיו חובה להזין סיסמה

        // בדיקת חוזק בסיסית: אות גדולה, ספרה, תו מיוחד, 8 תווים לפחות
        return Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
    }


    /// <summary>
    /// Validates if the latitude is within the valid range.
    /// </summary>
    internal static bool IsValidLatitude(double? latitude)
    {
        return latitude is null || (latitude >= -90 && latitude <= 90);
    }

    /// <summary>
    /// Validates if the longitude is within the valid range.
    /// </summary>
    internal static bool IsValidLongitude(double? longitude)
    {
        return longitude is null || (longitude >= -180 && longitude <= 180);
    }

    /// <summary>
    /// Validates if the maximum distance is valid (non-negative).
    /// </summary>
    internal static bool IsValidMaximumDistance(double? maximumDistance)
    {
        return maximumDistance is null || maximumDistance >= 0;
    }

    /// <summary>
    /// Validates if the role is a defined value in the Role enum.
    /// </summary>
    internal static bool IsValidRole(BO.Role role)
    {
        return Enum.IsDefined(typeof(BO.Role), role);
    }

    /// <summary>
    /// Validates if the distance type is a defined value in the DistanceType enum.
    /// </summary>
    internal static bool IsValidDistanceType(BO.DistanceType distanceType)
    {
        return Enum.IsDefined(typeof(BO.DistanceType), distanceType);
    }

    /// <summary>
    /// Validates if the active status is either true or false.
    /// </summary>
    internal static bool IsValidActive(bool active)
    {
        
        return active == true || active == false;
    }

    //internal static BO.VolunteerInList ConvertFromDoToBo(DO.Volunteer volunteer, DalApi.IDal _dal)
    //{
    //    IEnumerable<DO.Assignment> assignmentsOfVolunteer;
    //    lock (AdminManager.BlMutex)
    //    {
    //        assignmentsOfVolunteer = _dal.Assignment
    //            .ReadAll()
    //            .Where(a => a.VolunteerId == volunteer.Id)
    //            .ToList();
    //    }

    //    int totalHandled = assignmentsOfVolunteer
    //        .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.WasTreated);

    //    int totalCanceled = assignmentsOfVolunteer
    //        .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.SelfCancellation);

    //    int totalExpired = assignmentsOfVolunteer
    //        .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.CancellationHasExpired);

    //    var callBeingHandled = assignmentsOfVolunteer.FirstOrDefault(a =>
    //        a.ActualCallHandlingCompletionTime == null &&
    //        a.TypeOfCallHandlingCompletion != DO.TypeOfCallHandlingCompletion.SelfCancellation &&
    //        a.TypeOfCallHandlingCompletion != DO.TypeOfCallHandlingCompletion.CancelingAnAdministrator &&
    //        a.TypeOfCallHandlingCompletion != DO.TypeOfCallHandlingCompletion.CancellationHasExpired
    //    );

    //    IEnumerable<DO.Call> allCalls;
    //    lock (AdminManager.BlMutex)
    //    {
    //        allCalls = _dal.Call.ReadAll().ToList();
    //    }

    //    var callsOfVolunteer = allCalls
    //        .Where(call => assignmentsOfVolunteer.Any(a => a.CallId == call.Id))
    //        .ToList();

    //    BO.CallType callType = BO.CallType.None;

    //    if (callBeingHandled != null)
    //    {
    //        var call = allCalls.FirstOrDefault(c => c.Id == callBeingHandled.CallId);
    //        if (call != null)
    //            callType = (BO.CallType)call.CallType;
    //    }




    //    return new BO.VolunteerInList
    //    {
    //        Id = volunteer.Id,
    //        FullName = volunteer.FullName,
    //        Active = volunteer.Active,
    //        TotalCallsHandledByTheVolunteer = totalHandled,
    //        TotalCallsCanceledByTheVolunteer = totalCanceled,
    //        TotalNumberOfExpiredCallsByTheVolunteer = totalExpired,
    //        IdNumberOfTheCallBeingProcessed = callBeingHandled?.Id ?? 0,
    //        CallType = callType
    //    };
    //}


    internal static BO.VolunteerInList ConvertFromDoToBo(DO.Volunteer volunteer, DalApi.IDal _dal)
    {
        IEnumerable<DO.Assignment> assignmentsOfVolunteer;
        lock (AdminManager.BlMutex)
        {
            assignmentsOfVolunteer = _dal.Assignment
                .ReadAll()
                .Where(a => a.VolunteerId == volunteer.Id)
                .ToList();
        }

        int totalHandled = assignmentsOfVolunteer
            .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.WasTreated);

        int totalCanceled = assignmentsOfVolunteer
            .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.SelfCancellation);

        int totalExpired = assignmentsOfVolunteer
            .Count(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.CancellationHasExpired);

        // רק הקצאה שהיא באמת קריאה בטיפול
        var callBeingHandled = assignmentsOfVolunteer.FirstOrDefault(a =>
            a.ActualCallHandlingCompletionTime == null &&
            a.TypeOfCallHandlingCompletion == null
        );

        BO.CallType callType = BO.CallType.None;

        if (callBeingHandled != null)
        {
            // טוען את כל הקריאות פעם אחת בתוך המנעול
            IEnumerable<DO.Call> allCalls;
            lock (AdminManager.BlMutex)
            {
                allCalls = _dal.Call.ReadAll().ToList();
            }

            var call = allCalls.FirstOrDefault(c => c.Id == callBeingHandled.CallId);
            if (call != null)
            {
                callType = (BO.CallType)call.CallType;
            }
        }

        return new BO.VolunteerInList
        {
            Id = volunteer.Id,
            FullName = volunteer.FullName,
            Active = volunteer.Active,
            TotalCallsHandledByTheVolunteer = totalHandled,
            TotalCallsCanceledByTheVolunteer = totalCanceled,
            TotalNumberOfExpiredCallsByTheVolunteer = totalExpired,
            IdNumberOfTheCallBeingProcessed = callBeingHandled?.CallId ?? 0,
            CallType = callType
        };
    }



    internal static string EncryptPassword(string password)
    {
       
        using (var sha = System.Security.Cryptography.SHA256.Create())
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
    //internal static void Simulate()
    //{
    //    BlApi.ICall callImplementation = new CallImplementation();
    //    BlApi.IVolunteer volunteerImplementation = new VolunteerImplementation();

    //    var activeVolunteers = volunteerImplementation
    //        .GetVolunteersInList(true, null, null, null)
    //        .ToList(); 

    //    var random = new Random();
    //    bool listUpdated = false;

    //    foreach (var volunteer in activeVolunteers)
    //    {
    //        if (volunteer.IdNumberOfTheCallBeingProcessed == null)
    //        {
    //            if (random.Next(1, 6) == 1)
    //            {
    //                try
    //                {
    //                    var openCalls = callImplementation
    //                        .GetOpenCallList(volunteer.Id)
    //                        .Where(c => c.CallDistanceFromTheVolunteer > 0) 
    //                        .OrderBy(c => c.CallDistanceFromTheVolunteer)
    //                        .ToList();

    //                    if (openCalls.Any())
    //                    {
    //                        var selectedCall = openCalls.First();
    //                        lock (AdminManager.BlMutex)
    //                        {
    //                            callImplementation.ChoosingCallForTreatment(volunteer.Id, selectedCall.Id);
    //                        }
    //                        listUpdated = true;
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    Console.WriteLine($"⚠️ שגיאה בשיבוץ קריאה למתנדב {volunteer.Id}: {ex.Message}");
    //                    continue;
    //                }
    //            }
    //        }
    //        else
    //        {
    //            int callId = volunteer.IdNumberOfTheCallBeingProcessed.Value;


    //            try
    //            {

    //                var currentCall = callImplementation.GetCallDetails(callId);

    //                DateTime entryTime = currentCall.OpeningTime; 
    //                double distance = 0;

    //                int randomExtraDays = random.Next(0, 3);
    //                int treatmentTimeDays = 7 + (int)(distance / 2) + randomExtraDays;

    //                if (entryTime.AddDays(treatmentTimeDays) <= ClockManager.Now)
    //                {
    //                    callImplementation.EndOfTreatmentUpdate(volunteer.Id, callId);
    //                    listUpdated = true;
    //                }
    //                else if (random.Next(1, 11) == 1) 
    //                {
    //                    callImplementation.UndoOfTreatmentUpdate(volunteer.Id, callId);
    //                    listUpdated = true;
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                Console.WriteLine($"⚠️ שגיאה בטיפול בקריאה פעילה למתנדב {volunteer.Id}: {ex.Message}");
    //            }
    //        }
    //    }

    //    if (listUpdated)
    //    {
    //        Observers.NotifyListUpdated();
    //    }
    //}
    internal static void Simulate()
    {
        BlApi.ICall callImplementation = new CallImplementation();
        BlApi.IVolunteer volunteerImplementation = new VolunteerImplementation();

        var activeVolunteers = volunteerImplementation
            .GetVolunteersInList(true, null, null, null)
            .ToList();

        var random = new Random();
        bool listUpdated = false;

        foreach (var volunteer in activeVolunteers)
        {
            // אין קריאה משוייכת כרגע - אולי נבחר לו אחת
            if (volunteer.IdNumberOfTheCallBeingProcessed == null || volunteer.IdNumberOfTheCallBeingProcessed == 0)
            {
                if (random.Next(1, 6) == 1) // 1 מתוך 5 סיכוי שיבחר קריאה חדשה
                {
                    try
                    {
                        var openCalls = callImplementation
                            .GetOpenCallList(volunteer.Id)
                            .Where(c => c.CallDistanceFromTheVolunteer > 0)
                            .OrderBy(c => c.CallDistanceFromTheVolunteer)
                            .ToList();

                        if (openCalls.Any())
                        {
                            var selectedCall = openCalls.First();
                            lock (AdminManager.BlMutex)
                            {
                                callImplementation.ChoosingCallForTreatment(volunteer.Id, selectedCall.Id);
                            }
                            listUpdated = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ שגיאה בשיבוץ קריאה למתנדב {volunteer.Id}: {ex.Message}");
                        continue;
                    }
                }
            }
            else
            {
                // ודא שהמזהה תקף
                int? callIdNullable = volunteer.IdNumberOfTheCallBeingProcessed;
                if (callIdNullable == null || callIdNullable == 0)
                    continue;

                int callId = callIdNullable.Value;

                try
                {
                    var currentCall = callImplementation.GetCallDetails(callId);

                    if (currentCall == null)
                    {
                        Console.WriteLine($"⚠️ לא נמצאה קריאה עם מזהה {callId} למתנדב {volunteer.Id}");
                        continue;
                    }

                    DateTime entryTime = currentCall.OpeningTime;
                    double distance = 0; // כאן אולי תרצי לחשב את המרחק אם זה רלוונטי

                    int randomExtraDays = random.Next(0, 3);
                    int treatmentTimeDays = 7 + (int)(distance / 2) + randomExtraDays;

                    if (entryTime.AddDays(treatmentTimeDays) <= ClockManager.Now)
                    {
                        callImplementation.EndOfTreatmentUpdate(volunteer.Id, callId);
                        listUpdated = true;
                    }
                    else if (random.Next(1, 11) == 1) // 1 מתוך 10 סיכוי לביטול טיפול
                    {
                        callImplementation.UndoOfTreatmentUpdate(volunteer.Id, callId);
                        listUpdated = true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ שגיאה בטיפול בקריאה פעילה למתנדב {volunteer.Id}: {ex.Message}");
                }
            }
        }

        if (listUpdated)
        {
            Observers.NotifyListUpdated();
        }
    }





}
public class SessionManager
{
    private static SessionManager _instance;
    private static readonly object _lock = new object();

    // מילון מתנדבים פעילים - thread-safe
    private readonly ConcurrentDictionary<int, BO.Volunteer> _volunteers
        = new ConcurrentDictionary<int, BO.Volunteer>();

    // פרטי הבנאי פרטי כדי למנוע יצירה חיצונית
    private SessionManager() { }

    // יצירת מופע סינגלטון (בפעם הראשונה בלבד)
    public static void CreateInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new SessionManager();
            }
        }
        else
        {
            throw new InvalidOperationException("SessionManager already created.");
        }
    }

    // גישה למופע הסינגלטון
    public static SessionManager Instance
    {
        get
        {
            if (_instance == null)
                throw new InvalidOperationException("SessionManager not initialized.");
            return _instance;
        }
    }

    // הוספת מתנדב לסשן (או עדכון אם קיים)
    public void AddOrUpdateVolunteer(BO.Volunteer volunteer)
    {
        _volunteers.AddOrUpdate(volunteer.Id, volunteer, (key, oldValue) => volunteer);
    }

    // הסרת מתנדב לפי מזהה
    public bool RemoveVolunteer(int volunteerId)
    {
        return _volunteers.TryRemove(volunteerId, out _);
    }

    // קבלת מתנדב לפי מזהה, או null אם לא קיים
    public BO.Volunteer? GetVolunteer(int volunteerId)
    {
        _volunteers.TryGetValue(volunteerId, out var volunteer);
        return volunteer;
    }

    // קבלת כל המתנדבים הפעילים
    public IEnumerable<BO.Volunteer> GetAllVolunteers()
    {
        return _volunteers.Values;
    }

    // איפוס הסשנים - מנקה את כל המתנדבים
    public void Reset()
    {
        _volunteers.Clear();
    }
}

