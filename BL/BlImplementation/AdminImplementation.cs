

using BlApi;
using Helpers;
using System.Diagnostics;


namespace BlImplementation;

internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public void AddClockObserver(Action clockObserver)
    {
        AdminManager.ClockUpdatedObservers += clockObserver;
    }

    public void AddConfigObserver(Action configObserver)
    {
        AdminManager.ConfigUpdatedObservers += configObserver;
    }

    /// <summary>
    /// Forwards the system clock by a specified time unit (Month, Day, Hour, or Minute).
    /// </summary>
    public void ForwardClock(BO.TimeUnit unit)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // Ensure the simulator is not running before forwarding the clock
        DateTime newTime = unit switch
        {
           
            BO.TimeUnit.Day => ClockManager.Now.AddDays(1),
            BO.TimeUnit.Hour => ClockManager.Now.AddHours(1),
            BO.TimeUnit.Minute => ClockManager.Now.AddMinutes(1),
            _ => throw new ArgumentOutOfRangeException(nameof(unit), "Invalid time unit provided")
        };

        ClockManager.UpdateClock(newTime);
    }

    /// <summary>
    /// Gets the current system clock time.
    /// </summary>
    public DateTime GetClock()
    {
        DateTime now = ClockManager.Now;
        return now;
    }

    /// <summary>
    /// Gets the maximum allowed range (Risk Range).
    /// </summary>
    public TimeSpan GetRiskRange()
    {
        //return AdminManager.RiskRange;
        return _dal.Config.RiskRange;
    }
    /// <summary>
    /// Initializes the database, resets it, and updates the clock.
    /// </summary>
    public void InitializeDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // Ensure the simulator is not running before initializing the database
        AdminManager.InitializeDB();
    }

    public void RemoveClockObserver(Action clockObserver)
    {
        AdminManager.ClockUpdatedObservers -= clockObserver;
    }

    public void RemoveConfigObserver(Action configObserver)
    {
        AdminManager.ConfigUpdatedObservers -= configObserver;
    }

    /// <summary>
    /// Resets the database configuration.
    /// </summary>
    public void ResetDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // Ensure the simulator is not running before resetting the database
        AdminManager.ResetDB();

        //מה זה אומר לרוקן
        //את כל רשימות הנתונים
    }
    /// <summary>
    /// Sets the maximum allowed range (Risk Range).
    /// </summary>
    public void SetRiskRange(TimeSpan maxRange)
    {
        //AdminManager.ThrowOnSimulatorIsRunning(); // Ensure the simulator is not running before setting the max range
        //AdminManager.RiskRange= maxRange;
        AdminManager.ThrowOnSimulatorIsRunning();
        _dal.Config.RiskRange = maxRange;
        CallManager.MarkCallsAtRisk(maxRange); // Update call statuses based on the new risk range
                                               //CallManager.DetermineStatus(); // Update call statuses based on the new risk range
        CallManager.Observers.NotifyListUpdated();

        // אם יש לך עוד ישויות עם משקיפים - תוסיף גם להם NotifyListUpdated אם רלוונטי
        VolunteerManager.Observers.NotifyListUpdated();

    }
    public void StartSimulator(int interval)  //stage 7
    {
        //lock (AdminManager.BlMutex)
        //{
            AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
            AdminManager.Start(interval); //stage 7
        //}
    
    }
    public void StopSimulator()
        => AdminManager.Stop(); //stage 7
}
