using PL.Volunteer;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using System;
using PL.Call;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Threading;

namespace PL
{
    public partial class MainWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private int _currentVolunteerId;
        private volatile bool _configObserverWorking = false;

        public MainWindow(int id)
        {
            try
            {
                InitializeComponent();
                _currentVolunteerId = id;
                CurrentTime = s_bl.Admin.GetClock();
                RiskRange = s_bl.Admin.GetRiskRange();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת חלון ראשי:\n" + ex.Message);
                this.Close();
            }
        }

        public bool IsSimulatorRunning
        {
            get => (bool)GetValue(IsSimulatorRunningProperty);
            set => SetValue(IsSimulatorRunningProperty, value);
        }

        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow));

        public ObservableCollection<KeyValuePair<BO.Status, int>> StatusCounts
        {
            get => (ObservableCollection<KeyValuePair<BO.Status, int>>)GetValue(StatusCountsProperty);
            set => SetValue(StatusCountsProperty, value);
        }

        public static readonly DependencyProperty StatusCountsProperty =
            DependencyProperty.Register("StatusCounts", typeof(ObservableCollection<KeyValuePair<BO.Status, int>>), typeof(MainWindow), new PropertyMetadata(null));

        public int Interval
        {
            get => (int)GetValue(IntervalProperty);
            set => SetValue(IntervalProperty, value);
        }

        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow));

        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow), new PropertyMetadata(DateTime.Now, OnCurrentTimeChanged));

        private static void OnCurrentTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MainWindow window)
                window.UpdateClockDisplay();
        }

        private void UpdateClockDisplay()
        {
          
        }

        public TimeSpan RiskRange
        {
            get { return (TimeSpan)GetValue(RiskRangeProperty); }
            set { SetValue(RiskRangeProperty, value); }
        }

        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(MainWindow));

        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Minute);
                CurrentTime = s_bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהוספת דקה:\n" + ex.Message);
            }
        }

        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Hour);
                CurrentTime = s_bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהוספת שעה:\n" + ex.Message);
            }
        }

        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.ForwardClock(BO.TimeUnit.Day);
                CurrentTime = s_bl.Admin.GetClock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהוספת יום:\n" + ex.Message);
            }
        }

    

        private void btnRiskRange(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetRiskRange(RiskRange);
                MessageBox.Show("טווח זמן סיכון עודכן בהצלחה.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעדכון טווח זמן סיכון:\n" + ex.Message);
            }
        }
        private volatile DispatcherOperation? _ClockObserverOperation = null;
        
        private void clockObserver()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock();
                });
                if (_ClockObserverOperation is null || _ClockObserverOperation.Status == DispatcherOperationStatus.Completed)
                    _ClockObserverOperation = Dispatcher.BeginInvoke(() =>
                    {
                        CurrentTime = s_bl.Admin.GetClock();

                    });
            
            }
            catch { }
        }

        private volatile DispatcherOperation? _ConfigObserverOperation = null;

        private void configObserver()
        {
            if (_ConfigObserverOperation is null || _ConfigObserverOperation.Status == DispatcherOperationStatus.Completed)
            {
                _ConfigObserverOperation = Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        RiskRange = s_bl.Admin.GetRiskRange();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("שגיאה בעדכון טווח זמן סיכון:\n" + ex.Message);
                    }
                });
            }
        }

        private void mainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            CurrentTime = s_bl.Admin.GetClock();
            RiskRange = s_bl.Admin.GetRiskRange();

            s_bl.Admin.AddClockObserver(clockObserver);
            s_bl.Admin.AddConfigObserver(configObserver);

            StatusCounts = new ObservableCollection<KeyValuePair<BO.Status, int>>();
            s_bl.Call.AddObserver(StatusCountsObserver);
            StatusCountsObserver();
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בטעינת המסך הראשי:\n" + ex.Message);
        }
    }

    private void mainWindow_Closed(object sender, EventArgs e)
    {
        try
        {
            s_bl.Admin.RemoveClockObserver(clockObserver);
            s_bl.Admin.RemoveConfigObserver(configObserver);
            s_bl.Call.RemoveObserver(StatusCountsObserver);

            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בסגירת החלון:\n" + ex.Message);
        }
    }

    private void StatusCountsObserver()
    {
        try
        {
            Dispatcher.Invoke(() =>
            {
                int[] counts = s_bl.Call.GetAmountCalls();
                if (counts == null) return;

                var statuses = Enum.GetValues(typeof(BO.Status)).Cast<BO.Status>().ToList();
                if (statuses.Count != counts.Length) return;

                StatusCounts.Clear();
                for (int i = 0; i < statuses.Count; i++)
                {
                    StatusCounts.Add(new KeyValuePair<BO.Status, int>(statuses[i], counts[i]));
                }
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בעדכון סטטיסטיקת קריאות:\n" + ex.Message);
        }
    }

    private void StatusButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button btn && btn.DataContext is KeyValuePair<BO.Status, int> pair)
            {
                new CallListWindow(_currentVolunteerId, pair.Key).Show();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בפתיחת רשימת קריאות:\n" + ex.Message);
        }
    }

    private void StatusItem_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        try
        {
            if (sender is ListBox listBox && listBox.SelectedItem is KeyValuePair<BO.Status, int> pair)
            {
                new CallListWindow(_currentVolunteerId, pair.Key).Show();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בפתיחת פרטי סטטוס:\n" + ex.Message);
        }
    }

    private void btnHandleVolunteers(object sender, RoutedEventArgs e)
    {
        try
        {
            new VolunteerListWindow(_currentVolunteerId).Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בפתיחת מסך מתנדבים:\n" + ex.Message);
        }
    }

    private void btnResetDB(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("האם אתה בטוח שברצונך לאפס את בסיס הנתונים?", "אישור איפוס", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
        {
            try
            {
                s_bl.Admin.ResetDB();
                MessageBox.Show("בסיס הנתונים אופס בהצלחה.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה באיפוס בסיס הנתונים:\n" + ex.Message);
            }
        }
    }

    private void btnInitializeDB(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("האם אתה בטוח שברצונך לאתחל את בסיס הנתונים?", "אישור אתחול", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
        {
            try
            {
                s_bl.Admin.InitializeDB();
                MessageBox.Show("בסיס הנתונים אתחל בהצלחה.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה באתחול בסיס הנתונים:\n" + ex.Message);
            }
        }
    }

    public IEnumerable<BO.VolunteerInList> VolunteerInList
    {
        get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
        set { SetValue(VolunteerListProperty, value); }
    }

    public static readonly DependencyProperty VolunteerListProperty =
        DependencyProperty.Register("VolunteerList", typeof(IEnumerable<BO.VolunteerInList>), typeof(MainWindow), new PropertyMetadata(null));

    public IEnumerable<BO.CallInList> CallInList
    {
        get { return (IEnumerable<BO.CallInList>)GetValue(CallInListProperty); }
        set { SetValue(CallInListProperty, value); }
    }

    public static readonly DependencyProperty CallInListProperty =
        DependencyProperty.Register("CallList", typeof(IEnumerable<BO.CallInList>), typeof(MainWindow), new PropertyMetadata(null));

    private void btnHandleCalls(object sender, RoutedEventArgs e)
    {
        try
        {
            new CallListWindow(_currentVolunteerId).Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בפתיחת מסך קריאות:\n" + ex.Message);
        }
    }

    private void btn_StartStop_Simulator(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!IsSimulatorRunning)
            {
                s_bl.Admin.StartSimulator(Interval);
                IsSimulatorRunning = true;
            }
            else
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בהפעלת/עצירת הסימולטור:\n" + ex.Message);
        }
    }
}
}

