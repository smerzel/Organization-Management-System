using BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BlApi;

namespace PL
{
    public partial class VolunteerOpenCallsWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();
        int _volunteerId;

        private double _volunteerLat = 0;
        private double _volunteerLng = 0;

        public VolunteerOpenCallsWindow(int volunteerId)
        {
            InitializeComponent();
            _volunteerId = volunteerId;

            try
            {
                LoadVolunteerLocation();

                DependencyPropertyDescriptor
                    .FromProperty(SelectedOpenCallProperty, typeof(VolunteerOpenCallsWindow))
                    .AddValueChanged(this, (s, e) => UpdateMapAndDescription());

                QueryOpenCalls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת חלון קריאות פתוחות:\n" + ex.Message, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        #region Dependency Properties

        public Uri? MapView
        {
            get => (Uri?)GetValue(MapViewProperty);
            set => SetValue(MapViewProperty, value);
        }

        public static readonly DependencyProperty MapViewProperty =
            DependencyProperty.Register(nameof(MapView), typeof(Uri), typeof(VolunteerOpenCallsWindow), new PropertyMetadata(null));

        public IEnumerable<OpenCallInList> OpenCalls
        {
            get => (IEnumerable<OpenCallInList>)GetValue(OpenCallsProperty);
            set => SetValue(OpenCallsProperty, value);
        }

        public static readonly DependencyProperty OpenCallsProperty =
            DependencyProperty.Register(nameof(OpenCalls), typeof(IEnumerable<OpenCallInList>), typeof(VolunteerOpenCallsWindow), new PropertyMetadata(null));

        public OpenCallInList? SelectedOpenCall
        {
            get => (OpenCallInList?)GetValue(SelectedOpenCallProperty);
            set => SetValue(SelectedOpenCallProperty, value);
        }

        public static readonly DependencyProperty SelectedOpenCallProperty =
            DependencyProperty.Register(nameof(SelectedOpenCall), typeof(OpenCallInList), typeof(VolunteerOpenCallsWindow), new PropertyMetadata(null));

        public CallType SelectedCallType
        {
            get => (CallType)GetValue(SelectedCallTypeProperty);
            set => SetValue(SelectedCallTypeProperty, value);
        }

        public static readonly DependencyProperty SelectedCallTypeProperty =
            DependencyProperty.Register(nameof(SelectedCallType), typeof(CallType), typeof(VolunteerOpenCallsWindow),
                new PropertyMetadata(CallType.None, OnFilterChanged));

        public CallInListField SelectedSortField
        {
            get => (CallInListField)GetValue(SelectedSortFieldProperty);
            set => SetValue(SelectedSortFieldProperty, value);
        }

        public static readonly DependencyProperty SelectedSortFieldProperty =
            DependencyProperty.Register(nameof(SelectedSortField), typeof(CallInListField), typeof(VolunteerOpenCallsWindow),
                new PropertyMetadata(CallInListField.Id, OnFilterChanged));

        #endregion

        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VolunteerOpenCallsWindow window)
            {
                try
                {
                    window.QueryOpenCalls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("שגיאה בסינון קריאות:\n" + ex.Message);
                }
            }
        }

        private void LoadVolunteerLocation()
        {
            try
            {
                var volunteer = s_bl.Volunteer.GetVolunteerDetails(_volunteerId);
                _volunteerLat = volunteer.Latitude ?? 0;
                _volunteerLng = volunteer.Longitude ?? 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת מיקום מתנדב:\n" + ex.Message);
            }
        }

        private void QueryOpenCalls()
        {
            try
            {
                var calls = s_bl.Call.GetOpenCallList(
                    _volunteerId,
                    SelectedCallType == CallType.None ? null : SelectedCallType,
                    SelectedSortField);

                OpenCalls = calls.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת קריאות פתוחות:\n" + ex.Message);
            }
        }

        private void UpdateMapAndDescription()
        {
            try
            {
                if (SelectedOpenCall == null)
                {
                    MapView = new Uri($"https://www.google.com/maps/search/?api=1&query={_volunteerLat},{_volunteerLng}");
                    return;
                }

                var call = s_bl.Call.GetCallDetails(SelectedOpenCall.Id);
                if (call == null)
                {
                    MapView = null;
                    return;
                }

                string url = $"https://www.google.com/maps/dir/?api=1" +
                             $"&origin={_volunteerLat},{_volunteerLng}" +
                             $"&destination={call.Latitude},{call.Longitude}" +
                             $"&travelmode=driving";

                MapView = new Uri(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה ביצירת מפה:\n{ex.Message}");
                MapView = null;
            }
        }

        private void SelectCallButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOpenCall == null)
            {
                MessageBox.Show("לא נבחרה קריאה", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                s_bl.Call.ChoosingCallForTreatment(_volunteerId, SelectedOpenCall.Id);
                MessageBox.Show("הקריאה הועברה לטיפולך", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                QueryOpenCalls();
                SelectedOpenCall = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בבחירת קריאה:\n" + ex.Message);
            }
        }

        private void AddressUpdateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var updateWindow = new VolunteerUpdateVolunteerAddressWindow(_volunteerId);
                if (updateWindow.ShowDialog() == true)
                {
                    LoadVolunteerLocation();
                    QueryOpenCalls();
                    UpdateMapAndDescription();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעדכון כתובת:\n" + ex.Message);
            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid dg)
                SelectedOpenCall = dg.SelectedItem as OpenCallInList;
        }
    }
}
