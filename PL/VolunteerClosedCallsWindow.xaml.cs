using BO;
using PL.Call;
using PL.Volunteer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PL
{
    public partial class VolunteerClosedCallsWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private readonly int _volunteerConnectedId;

        public VolunteerClosedCallsWindow(int volunteerId)
        {
            try
            {
                InitializeComponent();
                _volunteerConnectedId = volunteerId;

                AvailableCallTypes = Enum.GetValues(typeof(CallType)).Cast<CallType>().ToList();
                LoadClosedCalls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת חלון קריאות סגורות:\n" + ex.Message);
                this.Close();
            }
        }

        #region Dependency Properties

        public BO.CloseCallSortingField selectedSortingField { get; set; } = BO.CloseCallSortingField.Id;

        public IEnumerable<ClosedCallInList> ClosedCalls
        {
            get => (IEnumerable<ClosedCallInList>)GetValue(ClosedCallsProperty);
            set => SetValue(ClosedCallsProperty, value);
        }

        public static readonly DependencyProperty ClosedCallsProperty =
            DependencyProperty.Register(nameof(ClosedCalls), typeof(IEnumerable<ClosedCallInList>), typeof(VolunteerClosedCallsWindow));

        public List<CallType> AvailableCallTypes
        {
            get => (List<CallType>)GetValue(AvailableCallTypesProperty);
            set => SetValue(AvailableCallTypesProperty, value);
        }

        public static readonly DependencyProperty AvailableCallTypesProperty =
            DependencyProperty.Register(nameof(AvailableCallTypes), typeof(List<CallType>), typeof(VolunteerClosedCallsWindow));

        public List<string> AvailableSortFields
        {
            get => (List<string>)GetValue(AvailableSortFieldsProperty);
            set => SetValue(AvailableSortFieldsProperty, value);
        }

        public static readonly DependencyProperty AvailableSortFieldsProperty =
            DependencyProperty.Register(nameof(AvailableSortFields), typeof(List<string>), typeof(VolunteerClosedCallsWindow));

        public CallType? SelectedCallType
        {
            get => (CallType?)GetValue(SelectedCallTypeProperty);
            set => SetValue(SelectedCallTypeProperty, value);
        }

        public static readonly DependencyProperty SelectedCallTypeProperty =
            DependencyProperty.Register(nameof(SelectedCallType), typeof(CallType?), typeof(VolunteerClosedCallsWindow), new PropertyMetadata(null, OnFilterChanged));

        public string SelectedSortField
        {
            get => (string)GetValue(SelectedSortFieldProperty);
            set => SetValue(SelectedSortFieldProperty, value);
        }

        public static readonly DependencyProperty SelectedSortFieldProperty =
            DependencyProperty.Register(nameof(SelectedSortField), typeof(string), typeof(VolunteerClosedCallsWindow), new PropertyMetadata(null, OnFilterChanged));

        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var window = d as VolunteerClosedCallsWindow;
            try
            {
                window?.LoadClosedCalls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעדכון סינון הקריאות:\n" + ex.Message);
            }
        }

        #endregion

        private void queryClosedCallLList()
        {
            try
            {
                var calls = s_bl.Call.GetClosedCallList(_volunteerConnectedId, SelectedCallType, selectedSortingField);
                ClosedCalls = calls;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בטעינת קריאות סגורות:\n" + ex.Message);
            }
        }

        private volatile DispatcherOperation? _observerOperation = null;

        private void closedCallListObserver()
        {
            try
            {
                if (_observerOperation == null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                {
                    _observerOperation = Dispatcher.BeginInvoke(() =>
                    {
                        queryClosedCallLList();
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעדכון אוטומטי של הקריאות:\n" + ex.Message);
            }
        }

        private void LoadClosedCalls()
        {
            queryClosedCallLList();
        }

        private void LoadClosedCalls(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Call.AddObserver(closedCallListObserver);
                LoadClosedCalls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהרשמה לעדכונים:\n" + ex.Message);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                s_bl.Call.RemoveObserver(closedCallListObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהסרת משקיף הקריאות:\n" + ex.Message);
            }
        }
    }
}
