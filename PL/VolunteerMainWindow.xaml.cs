//using BO;
//using System;
//using System.Net;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Threading;

//namespace PL
//{
//    public partial class VolunteerMainWindow : Window
//    {
//        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

//        public VolunteerMainWindow(int volunteerId)
//        {
//            InitializeComponent();
//            try
//            {
//                LoadVolunteer(volunteerId);
//                this.DataContext = this;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("שגיאה בטעינת חלון מתנדב:\n" + ex.Message);
//                this.Close();
//            }
//        }

//        public BO.Volunteer? CurrentVolunteer
//        {
//            get => (BO.Volunteer?)GetValue(CurrentVolunteerProperty);
//            set => SetValue(CurrentVolunteerProperty, value);
//        }

//        public static readonly DependencyProperty CurrentVolunteerProperty =
//            DependencyProperty.Register(nameof(CurrentVolunteer), typeof(BO.Volunteer), typeof(VolunteerMainWindow), new PropertyMetadata(null));

//        public Uri? MapView
//        {
//            get => (Uri?)GetValue(MapViewProperty);
//            set => SetValue(MapViewProperty, value);
//        }

//        public static readonly DependencyProperty MapViewProperty =
//            DependencyProperty.Register(nameof(MapView), typeof(Uri), typeof(VolunteerMainWindow), new PropertyMetadata(new Uri("about:blank", UriKind.Absolute)));

//        public CallInProgress? CallInVolunteerHandling
//        {
//            get => (CallInProgress?)GetValue(CallInVolunteerHandlingProperty);
//            set => SetValue(CallInVolunteerHandlingProperty, value);
//        }

//        public static readonly DependencyProperty CallInVolunteerHandlingProperty =
//            DependencyProperty.Register(nameof(CallInVolunteerHandling), typeof(CallInProgress), typeof(VolunteerMainWindow),
//                new PropertyMetadata(null, OnCallInHandlingChanged));

//        public static readonly DependencyProperty IsVolunteerAvailableToSelectCallProperty =
//            DependencyProperty.Register(nameof(IsVolunteerAvailableToSelectCall), typeof(bool), typeof(VolunteerMainWindow), new PropertyMetadata(false));

//        public static readonly DependencyProperty IsVolunteerAvailableToDeactivateProperty =
//            DependencyProperty.Register(nameof(IsVolunteerAvailableToDeactivate), typeof(bool), typeof(VolunteerMainWindow), new PropertyMetadata(false));

//        public bool IsVolunteerAvailableToSelectCall
//        {
//            get => (bool)GetValue(IsVolunteerAvailableToSelectCallProperty);
//            set => SetValue(IsVolunteerAvailableToSelectCallProperty, value);
//        }

//        public bool IsVolunteerAvailableToDeactivate
//        {
//            get => (bool)GetValue(IsVolunteerAvailableToDeactivateProperty);
//            set => SetValue(IsVolunteerAvailableToDeactivateProperty, value);
//        }

//        private static void OnCallInHandlingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
//        {
//            if (d is VolunteerMainWindow vmw)
//            {
//                var call = e.NewValue as CallInProgress;
//                vmw.IsVolunteerAvailableToSelectCall = call == null && vmw.CurrentVolunteer?.Active == true;
//                vmw.IsVolunteerAvailableToDeactivate = call == null;

//                if (call != null)
//                {
//                    vmw.InitializeMap();
//                }
//                else
//                {
//                    vmw.MapView = new Uri("about:blank");
//                }
//            }
//        }

//        private void UpdateVolunteerAvailability()
//        {
//            IsVolunteerAvailableToSelectCall = (CallInVolunteerHandling == null) && (CurrentVolunteer?.Active == true);
//        }

//        private void LoadVolunteer(int id)
//        {
//            try
//            {
//                CurrentVolunteer = s_bl.Volunteer.GetVolunteerDetails(id)!;
//                CallInVolunteerHandling = CurrentVolunteer.CallInVolunteerHandling;
//                UpdateVolunteerAvailability();
//                InitializeMap();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"שגיאה בטעינת נתוני מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
//                Close();
//            }
//        }

//        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
//        {
//            try
//            {
//                s_bl.Volunteer.UpdateVolunteerDetails(CurrentVolunteer!.Id, CurrentVolunteer);
//                MessageBox.Show("הפרטים עודכנו בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
//                LoadVolunteer(CurrentVolunteer.Id);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"שגיאה בעדכון הפרטים: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }

//        private void BtnSelectCall_Click(object sender, RoutedEventArgs e)
//        {
//            try
//            {
//                var window = new VolunteerOpenCallsWindow(CurrentVolunteer!.Id);
//                window.ShowDialog();
//                LoadVolunteer(CurrentVolunteer.Id);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("שגיאה בפתיחת חלון קריאות פתוחות:\n" + ex.Message);
//            }
//        }

//        private void BtnEndCall_Click(object sender, RoutedEventArgs e)
//        {
//            if (CallInVolunteerHandling == null)
//                return;

//            try
//            {
//                s_bl.Call.EndOfTreatmentUpdate(CurrentVolunteer!.Id, CallInVolunteerHandling.Id);
//                MessageBox.Show("הטיפול בקריאה הסתיים", "סיום טיפול", MessageBoxButton.OK, MessageBoxImage.Information);
//                LoadVolunteer(CurrentVolunteer.Id);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("שגיאה בסיום טיפול:\n" + ex.Message);
//            }
//        }

//        private void BtnCancelCall_Click(object sender, RoutedEventArgs e)
//        {
//            if (CallInVolunteerHandling == null)
//                return;

//            try
//            {
//                s_bl.Call.UndoOfTreatmentUpdate(CurrentVolunteer!.Id, CallInVolunteerHandling.Id);
//                MessageBox.Show("הטיפול בוטל", "ביטול טיפול", MessageBoxButton.OK, MessageBoxImage.Information);
//                LoadVolunteer(CurrentVolunteer.Id);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("שגיאה בביטול טיפול:\n" + ex.Message);
//            }
//        }

//        private void BtnCallHistory_Click(object sender, RoutedEventArgs e)
//        {
//            try
//            {
//                var historyWindow = new VolunteerClosedCallsWindow(CurrentVolunteer!.Id);
//                historyWindow.ShowDialog();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("שגיאה בטעינת היסטוריית קריאות:\n" + ex.Message);
//            }
//        }

//        private void InitializeMap()
//        {
//            try
//            {
//                if (CurrentVolunteer?.CallInVolunteerHandling?.CallId is not int callId)
//                {
//                    MapView = new Uri("about:blank");
//                    return;
//                }

//                var callDetails = s_bl.Call.GetCallDetails(callId);
//                if (callDetails == null || !CurrentVolunteer.Latitude.HasValue || !CurrentVolunteer.Longitude.HasValue)
//                {
//                    MapView = new Uri("about:blank");
//                    return;
//                }

//                string url = $"https://www.google.com/maps/dir/?api=1" +
//                             $"&origin={CurrentVolunteer.Latitude.Value},{CurrentVolunteer.Longitude.Value}" +
//                             $"&destination={callDetails.Latitude},{callDetails.Longitude}" +
//                             $"&travelmode=driving";

//                MapView = new Uri(url);
//            }
//            catch
//            {
//                MapView = new Uri("about:blank");
//            }
//        }

//    //private volatile DispatcherOperation? _observerOperation = null;

//    //private void volunteerObserver()
//    //{
//    //    if (_observerOperation == null || _observerOperation.Status == DispatcherOperationStatus.Completed)
//    //    {
//    //        _observerOperation = Dispatcher.BeginInvoke(() =>
//    //        {
//    //            try
//    //            {
//    //                queryVolunteer();
//    //            }
//    //            catch (Exception ex)
//    //            {
//    //                MessageBox.Show($"שגיאה בעדכון מידע מהשרת:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
//    //            }
//    //        });
//    //    }
//    //}
//    }
//}
using BO;
using System;
using System.Windows;
using System.Windows.Threading;

namespace PL;

public partial class VolunteerMainWindow : Window
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    private int _volunteerId;
    private volatile DispatcherOperation? _observerOperation = null;

    public VolunteerMainWindow(int volunteerId)
    {
        InitializeComponent();
        _volunteerId = volunteerId;

        try
        {
            LoadVolunteer(volunteerId);
            this.DataContext = this;

            this.Loaded += VolunteerMainWindow_Loaded;
            this.Closed += VolunteerMainWindow_Closed;
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בטעינת חלון מתנדב:\n" + ex.Message);
            this.Close();
        }
    }

    public BO.Volunteer? CurrentVolunteer
    {
        get => (BO.Volunteer?)GetValue(CurrentVolunteerProperty);
        set => SetValue(CurrentVolunteerProperty, value);
    }

    public static readonly DependencyProperty CurrentVolunteerProperty =
        DependencyProperty.Register(nameof(CurrentVolunteer), typeof(BO.Volunteer), typeof(VolunteerMainWindow), new PropertyMetadata(null));

    public Uri? MapView
    {
        get => (Uri?)GetValue(MapViewProperty);
        set => SetValue(MapViewProperty, value);
    }

    public static readonly DependencyProperty MapViewProperty =
        DependencyProperty.Register(nameof(MapView), typeof(Uri), typeof(VolunteerMainWindow), new PropertyMetadata(new Uri("about:blank", UriKind.Absolute)));

    public CallInProgress? CallInVolunteerHandling
    {
        get => (CallInProgress?)GetValue(CallInVolunteerHandlingProperty);
        set => SetValue(CallInVolunteerHandlingProperty, value);
    }

    public static readonly DependencyProperty CallInVolunteerHandlingProperty =
        DependencyProperty.Register(nameof(CallInVolunteerHandling), typeof(CallInProgress), typeof(VolunteerMainWindow),
            new PropertyMetadata(null, OnCallInHandlingChanged));

    public bool IsVolunteerAvailableToSelectCall
    {
        get => (bool)GetValue(IsVolunteerAvailableToSelectCallProperty);
        set => SetValue(IsVolunteerAvailableToSelectCallProperty, value);
    }

    public static readonly DependencyProperty IsVolunteerAvailableToSelectCallProperty =
        DependencyProperty.Register(nameof(IsVolunteerAvailableToSelectCall), typeof(bool), typeof(VolunteerMainWindow), new PropertyMetadata(false));

    public bool IsVolunteerAvailableToDeactivate
    {
        get => (bool)GetValue(IsVolunteerAvailableToDeactivateProperty);
        set => SetValue(IsVolunteerAvailableToDeactivateProperty, value);
    }

    public static readonly DependencyProperty IsVolunteerAvailableToDeactivateProperty =
        DependencyProperty.Register(nameof(IsVolunteerAvailableToDeactivate), typeof(bool), typeof(VolunteerMainWindow), new PropertyMetadata(false));

    private static void OnCallInHandlingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is VolunteerMainWindow vmw)
        {
            var call = e.NewValue as CallInProgress;
            vmw.IsVolunteerAvailableToSelectCall = call == null && vmw.CurrentVolunteer?.Active == true;
            vmw.IsVolunteerAvailableToDeactivate = call == null;

            vmw.MapView = (call == null)
                ? new Uri("about:blank")
                : vmw.GenerateMapUri(call);
        }
    }

    private void LoadVolunteer(int id)
    {
        try
        {
            CurrentVolunteer = s_bl.Volunteer.GetVolunteerDetails(id)!;
            CallInVolunteerHandling = CurrentVolunteer.CallInVolunteerHandling;
            UpdateVolunteerAvailability();
            InitializeMap();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה בטעינת נתוני מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }
    }

    private void volunteerObserver()
    {
        if (_observerOperation == null || _observerOperation.Status == DispatcherOperationStatus.Completed)
        {
            _observerOperation = Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    LoadVolunteer(_volunteerId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה בעדכון מידע מהשרת:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            });
        }
    }

    private void UpdateVolunteerAvailability()
    {
        IsVolunteerAvailableToSelectCall = CallInVolunteerHandling == null && CurrentVolunteer?.Active == true;
        IsVolunteerAvailableToDeactivate = CallInVolunteerHandling == null;
    }

    private void InitializeMap()
    {
        if (CallInVolunteerHandling != null)
        {
            MapView = GenerateMapUri(CallInVolunteerHandling);
        }
        else
        {
            MapView = new Uri("about:blank");
        }
    }

    private Uri GenerateMapUri(CallInProgress call)
    {
        try
        {
            if (!CurrentVolunteer?.Latitude.HasValue ?? true || !CurrentVolunteer.Longitude.HasValue)
                return new Uri("about:blank");

            var callDetails = s_bl.Call.GetCallDetails(call.CallId);
            if (callDetails == null)
                return new Uri("about:blank");

            string url = $"https://www.google.com/maps/dir/?api=1" +
                         $"&origin={CurrentVolunteer.Latitude},{CurrentVolunteer.Longitude}" +
                         $"&destination={callDetails.Latitude},{callDetails.Longitude}" +
                         $"&travelmode=driving";

            return new Uri(url);
        }
        catch
        {
            return new Uri("about:blank");
        }
    }

    private void BtnUpdate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Volunteer.UpdateVolunteerDetails(CurrentVolunteer!.Id, CurrentVolunteer);
            MessageBox.Show("הפרטים עודכנו בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadVolunteer(_volunteerId);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה בעדכון הפרטים: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnSelectCall_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var window = new VolunteerOpenCallsWindow(_volunteerId);
            window.ShowDialog();
            LoadVolunteer(_volunteerId);
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בפתיחת חלון קריאות פתוחות:\n" + ex.Message);
        }
    }

    private void BtnEndCall_Click(object sender, RoutedEventArgs e)
    {
        if (CallInVolunteerHandling == null)
            return;

        try
        {
            s_bl.Call.EndOfTreatmentUpdate(_volunteerId, CallInVolunteerHandling.Id);
            MessageBox.Show("הטיפול בקריאה הסתיים", "סיום טיפול", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadVolunteer(_volunteerId);
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בסיום טיפול:\n" + ex.Message);
        }
    }

    private void BtnCancelCall_Click(object sender, RoutedEventArgs e)
    {
        if (CallInVolunteerHandling == null)
            return;

        try
        {
            s_bl.Call.UndoOfTreatmentUpdate(_volunteerId, CallInVolunteerHandling.Id);
            MessageBox.Show("הטיפול בוטל", "ביטול טיפול", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadVolunteer(_volunteerId);
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בביטול טיפול:\n" + ex.Message);
        }
    }

    private void BtnCallHistory_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var historyWindow = new VolunteerClosedCallsWindow(_volunteerId);
            historyWindow.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show("שגיאה בטעינת היסטוריית קריאות:\n" + ex.Message);
        }
    }

    private void VolunteerMainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Volunteer.AddObserver(_volunteerId, volunteerObserver);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה בהרשמה למשקיף: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void VolunteerMainWindow_Closed(object? sender, EventArgs e)
    {
        try
        {
            s_bl.Volunteer.RemoveObserver(_volunteerId, volunteerObserver);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה בהסרת המשקיף: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}




