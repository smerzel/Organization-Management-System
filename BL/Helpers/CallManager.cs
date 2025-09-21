

using BlApi;
using BlImplementation;
using DalApi;

namespace Helpers;

internal static class CallManager
{
    /// <summary>
    /// Provides access to the data layer.
    /// </summary>
    private static IDal s_dal =DalApi.Factory.Get; //stage 4

    internal static ObserverManager Observers = new(); //stage 5 


    /// <summary>
    /// Provides access to the admin functionalities.
    /// </summary>
    private static IAdmin manager = new AdminImplementation();

    /// <summary>
    /// Determines the current status of a call based on its assignment and expiration time.
    /// </summary>
    

    internal static BO.Status DetermineStatus(int id)
    {
        DO.Call? doCall;
        IEnumerable<DO.Assignment> assignments;

        lock (AdminManager.BlMutex)
        {
            doCall = s_dal.Call.Read(id);
            assignments = s_dal.Assignment.ReadAll(a => a.CallId == id);
        }
        TimeSpan range = s_dal.Config.RiskRange;
    

        if (doCall == null)
            throw new BO.BlDoesNotExistException($"Call with ID={id} does not exist");

        DateTime now = ClockManager.Now;
        TimeSpan? timeRemaining = doCall.CallFinishMaximumTime.HasValue
            ? doCall.CallFinishMaximumTime.Value - now
            : null;

        bool isExpired = timeRemaining <= TimeSpan.Zero;
        bool isAtRisk = timeRemaining.HasValue && timeRemaining <= s_dal.Config.RiskRange;

        // 🔍 הקצאה פעילה = עדיין בטיפול (שני שדות ריקים)
        var activeAssignment = assignments.FirstOrDefault(a =>
            a.ActualCallHandlingCompletionTime == null &&
            a.TypeOfCallHandlingCompletion == null);

        if (activeAssignment != null)
        {
            // קריאה בטיפול
            return isAtRisk ? BO.Status.IsBeingTreatedAtRisk : BO.Status.IsBeingTreated;
        }

        // ❌ אין הקצאה פעילה – כלומר, או שאין הקצאות, או שכולן הסתיימו
        if (assignments.Any(a => a.TypeOfCallHandlingCompletion == DO.TypeOfCallHandlingCompletion.WasTreated))
            return BO.Status.Closed;

        if (isExpired)
            return BO.Status.Expired;

        // פתוחה אבל בסיכון?
        return isAtRisk ? BO.Status.OpenAtRisk : BO.Status.Open;
    }

    //internal static void PeriodicCallsUpdates(DateTime oldClock, DateTime newClock)
    //{
    //    bool callUpdated = false;
    //    bool yearChanged = oldClock.Year != newClock.Year;

    //    List<DO.Call> list;
    //    TimeSpan riskRange;

    //    // שלב 1: קריאה חד-פעמית לנתונים מה-DAL בתוך lock
    //    lock (AdminManager.BlMutex)
    //    {
    //        list = s_dal.Call.ReadAll().ToList();
    //        riskRange = s_dal.Config.RiskRange;
    //    }

    //    foreach (var doCall in list)
    //    {
    //        bool singleCallUpdated = false;

    //        if (ClockManager.Now.Year - doCall.OpeningTime.Year >= (int)(riskRange.TotalDays / 365))
    //        {
    //            singleCallUpdated = true;

    //            lock (AdminManager.BlMutex)
    //            {
    //                var doAssignment = s_dal.Assignment.Read(a => a.CallId == doCall.Id);
    //                if (doAssignment != null)
    //                {
    //                    s_dal.Assignment.Update(
    //                        doAssignment with
    //                        {
    //                            TypeOfCallHandlingCompletion = DO.TypeOfCallHandlingCompletion.CancellationHasExpired
    //                        });
    //                }
    //                s_dal.Call.Update(doCall);
    //            }

    //            callUpdated = true;
    //            Observers.NotifyItemUpdated(doCall.Id);
    //        }

    //        if (doCall.CallFinishMaximumTime.HasValue && ClockManager.Now >= doCall.CallFinishMaximumTime.Value)
    //        {
    //            // TO_DO: השלמה של טיפול בקריאה שחרגה מהזמן המותר
    //        }
    //    }

    //    // עדכון הרשימה הכללית אם צריך
    //    if (yearChanged || callUpdated)
    //        Observers.NotifyListUpdated();
    //}
    internal static void PeriodicCallsUpdates(DateTime oldClock, DateTime newClock)
    {
        bool callUpdated = false;
        bool timeChanged = oldClock != newClock;

        List<DO.Call> calls;
        TimeSpan riskRange;

        // שליפת הקריאות וה־RiskRange תחת LOCK
        lock (AdminManager.BlMutex)
        {
            calls = s_dal.Call.ReadAll().ToList();
            riskRange = s_dal.Config.RiskRange;
        }

        foreach (var doCall in calls)
        {
            bool singleCallUpdated = false;

            // 1. קריאה פתוחה יותר מדי זמן - נחשבת ככזו שיש לבטל את ההקצאה (אם קיימת)
            if (ClockManager.Now - doCall.OpeningTime >= riskRange)
            {
                lock (AdminManager.BlMutex)
                {
                    var doAssignment = s_dal.Assignment.Read(a => a.CallId == doCall.Id);
                    if (doAssignment != null)
                    {
                        s_dal.Assignment.Update(
                            doAssignment with
                            {
                                TypeOfCallHandlingCompletion = DO.TypeOfCallHandlingCompletion.CancellationHasExpired
                            });
                    }

                    // אפשר גם לעדכן את הקריאה עצמה אם יש צורך
                    s_dal.Call.Update(doCall);
                }

                singleCallUpdated = true;
            }

            // 2. אם עבר זמן הסיום של הקריאה, והיא עדיין פתוחה
            if (doCall.CallFinishMaximumTime.HasValue &&
                ClockManager.Now >= doCall.CallFinishMaximumTime.Value)
            {
                lock (AdminManager.BlMutex)
                {
                    var doAssignments = s_dal.Assignment.ReadAll(a => a.CallId == doCall.Id).ToList();

                    foreach (var assignment in doAssignments.Where(a => a.ActualCallHandlingCompletionTime == null))
                    {
                        s_dal.Assignment.Update(
                            assignment with
                            {
                                TypeOfCallHandlingCompletion = DO.TypeOfCallHandlingCompletion.CancellationHasExpired
                            });
                    }

                    // גם כאן, נעדכן את הקריאה אם יש צורך
                    s_dal.Call.Update(doCall);
                }

                singleCallUpdated = true;
            }

            if (singleCallUpdated)
            {
                callUpdated = true;
                Observers.NotifyItemUpdated(doCall.Id); // עדכון פריט בודד
            }
        }

        // אם זמן השתנה או שהיו עדכונים – נעדכן את התצוגה הכללית
        if (timeChanged || callUpdated)
            Observers.NotifyListUpdated();
    }

    internal static void MarkCallsAtRisk(TimeSpan range)
    {
        DateTime now = ClockManager.Now;

        List<DO.Call> calls;
        lock (AdminManager.BlMutex)
        {
            calls = s_dal.Call.ReadAll().ToList();
        }

        foreach (var call in calls)
        {
            // רק קריאות עם זמן סיום ידוע
            if (call.CallFinishMaximumTime.HasValue)
            {
                TimeSpan remaining = call.CallFinishMaximumTime.Value - now;

                // רק קריאות שזמן הסיום שלהן בטווח שנבחר
                if (remaining > TimeSpan.Zero && remaining <= range)
                {
                    List<DO.Assignment> assignments;
                    lock (AdminManager.BlMutex)
                    {
                        assignments = s_dal.Assignment.ReadAll(a => a.CallId == call.Id).ToList();
                    }

                    bool hasActiveAssignment = assignments.Any(a => a.ActualCallHandlingCompletionTime == null);
                    if (!hasActiveAssignment)
                    {
                        // נבצע עדכון קטן שיכפה חישוב סטטוס חדש (כמו עידכון זמן סיום ב־1 שניה)
                        var updatedCall = call with
                        {
                            VerbalDescription = call.VerbalDescription + " ", // טריגר לעדכון
                        };

                        lock (AdminManager.BlMutex)
                        {
                            s_dal.Call.Update(updatedCall);
                        }

                        Observers.NotifyItemUpdated(call.Id);
                    }
                }
            }
        }

        Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Validates whether a given call type is defined in the enumeration.
    /// </summary>
    internal static bool IsValidCallType(BO.CallType callType)
    {
        return Enum.IsDefined(typeof(BO.CallType), callType);
    }

    /// <summary>
    /// Determines the current status of a call in relation to its risk range.
    /// </summary>
    internal static BO.CallStatus GetCallStatus(DO.Call call)
    {
        DateTime? CallFinishMaximumTime = call.CallFinishMaximumTime;
        DateTime clock = ClockManager.Now;
        TimeSpan? range = manager.GetRiskRange();

        if (CallFinishMaximumTime - clock <= range)
        {
            return BO.CallStatus.InRiskTreatment; // The call is nearing its end and is at risk.
        }
        return BO.CallStatus.InTreatment; // The call is in progress without risk.
    }
    internal static double GetDistance(DO.Volunteer volunteer, DO.Call call)
    {
        // רדיוס כדור הארץ בקילומטרים
        const double EarthRadius = 6371;

        // בדיקת תקינות קואורדינטות המתנדב
        if (volunteer.Latitude == null || volunteer.Longitude == null)
        {
            throw new ArgumentNullException("Volunteer latitude or longitude cannot be null.");
        }

        double lat1 = DegreesToRadians(volunteer.Latitude.Value);
        double lon1 = DegreesToRadians(volunteer.Longitude.Value);
        double lat2 = DegreesToRadians(call.Latitude);
        double lon2 = DegreesToRadians(call.Longitude);

        // חישוב ההפרש בקווי רוחב ובאורך
        double dLat = lat2 - lat1;
        double dLon = lon2 - lon1;

        // חישוב המרחק בעזרת נוסחת Haversine
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(lat1) * Math.Cos(lat2) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        // חישוב המרחק (רדיוס כדור הארץ * זווית הקשת)
        double distance = EarthRadius * c;

        return distance;
    }

    /// <summary>
    /// פונקציה להמרת מעלות לרדיאנים.
    /// </summary>
    /// <param name="degrees">הזווית במעלות</param>
    /// <returns>הזווית ברדיאנים</returns>
    private static double DegreesToRadians(double degrees)
    {
        return degrees * (Math.PI / 180);
    }
    public static async Task UpdateCallCoordinatesAsync(DO.Call call)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        try
        {
            var (lat, lon) = await Helpers.Tools.GetCoordinatesFromAddressAsync(call.CallFullAddress);

            if (!Helpers.Tools.AreCoordinatesValid(lat, lon))
            {
                Console.WriteLine($"No valid coordinates found for: {call.CallFullAddress}");
                return;
            }

            var updatedCall = call with { Latitude = lat, Longitude = lon };

            lock (AdminManager.BlMutex)
            {
                s_dal.Call.Update(updatedCall);
            }

            CallManager.Observers.NotifyItemUpdated(updatedCall.Id);
            CallManager.Observers.NotifyListUpdated();

            // כאן כבר לא צריך להחזיר מתנדבים
            // וגם לא לקרוא ל-GetVolunteersToNotify
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in UpdateCallCoordinatesAsync: {ex.Message}");
        }
    }

}

