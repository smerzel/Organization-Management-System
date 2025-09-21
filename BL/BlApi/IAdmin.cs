

namespace BlApi;
/// <summary>
/// Interface for administrative operations in the application.
/// </summary>
public interface IAdmin
{
    /// <summary>
    /// Gets the current time (clock).
    /// </summary>
    DateTime GetClock();
    /// <summary>
    /// Forwards the system clock by a specified time unit.
    /// </summary>
    void ForwardClock(BO.TimeUnit unit);
    /// <summary>
    /// Gets the maximum range allowed for certain operations.
    /// </summary>
    TimeSpan GetRiskRange();
    /// <summary>
    /// Sets the maximum range for certain operations.
    /// </summary>
    void SetRiskRange(TimeSpan riskRange);
    /// <summary>
    /// Resets the database to its initial state.
    /// </summary>
    void ResetDB();
    /// <summary>
    /// Initializes the database.
    /// </summary>
    void InitializeDB();
    void AddConfigObserver(Action configObserver);
    void RemoveConfigObserver(Action configObserver);
    void AddClockObserver(Action clockObserver);
    void RemoveClockObserver(Action clockObserver);
    void StartSimulator(int interval); //stage 7
    void StopSimulator(); //stage 7
}
