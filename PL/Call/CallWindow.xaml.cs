using PL.Call;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using BO;

namespace PL.Call
{
    public partial class CallWindow : Window, INotifyPropertyChanged
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public CallWindow(int id = 0, int volunteerConnectedId = 0)
        {
            InitializeComponent();

            _volunteerConnectedId = volunteerConnectedId;

            if (id == 0)
            {
                CurrentCall = new BO.Call()
                {
                    Id = 0,
                    OpeningTime = DateTime.Now,
                    CallFinishMaximumTime = DateTime.Now.AddHours(1),
                    Status = Status.Open,
                    ListOfAssignmentsForCalls = new List<BO.CallAssignInList>()
                };
                ButtonText = "Add";
            }
            else
            {
                try
                {
                    CurrentCall = s_bl.Call.GetCallDetails(id) ?? throw new Exception("Call not found");
                    ButtonText = "Update";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading call details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }
            }

            // אתחל את TimePart לפי זמן סיום מקסימלי
            _callFinishMaxTimePart = CurrentCall.CallFinishMaximumTime?.TimeOfDay ?? TimeSpan.Zero;


            UpdatePermissions();

            DataContext = this;
        }

        private int _volunteerConnectedId;

        // כדי לנהל נפרד את השעה מתוך CallFinishMaximumTime
        private TimeSpan _callFinishMaxTimePart;
        public TimeSpan CallFinishMaxTimePart
        {
            get => _callFinishMaxTimePart;
            set
            {
                if (_callFinishMaxTimePart != value)
                {
                    _callFinishMaxTimePart = value;
                    if (CurrentCall != null)
                    {
                        var date = CurrentCall.CallFinishMaximumTime?.Date ?? DateTime.Today;

                        CurrentCall.CallFinishMaximumTime = date + _callFinishMaxTimePart;
                        OnPropertyChanged(nameof(CurrentCall));
                    }
                }
            }
        }

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set
            {
                SetValue(ButtonTextProperty, value);
                UpdatePermissions();
            }
        }
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(nameof(ButtonText), typeof(string), typeof(CallWindow), new PropertyMetadata(""));

        public BO.Call CurrentCall
        {
            get { return (BO.Call)GetValue(CurrentCallProperty); }
            set
            {
                SetValue(CurrentCallProperty, value);
                UpdatePermissions();
            }
        }
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register(nameof(CurrentCall), typeof(BO.Call), typeof(CallWindow), new PropertyMetadata(null));

        public bool CanEditDetails
        {
            get { return (bool)GetValue(CanEditDetailsProperty); }
            set { SetValue(CanEditDetailsProperty, value); }
        }
        public static readonly DependencyProperty CanEditDetailsProperty =
            DependencyProperty.Register(nameof(CanEditDetails), typeof(bool), typeof(CallWindow), new PropertyMetadata(false));

        public bool CanEditCallFinishMaximumTime
        {
            get { return (bool)GetValue(CanEditCallFinishMaximumTimeProperty); }
            set { SetValue(CanEditCallFinishMaximumTimeProperty, value); }
        }
        public static readonly DependencyProperty CanEditCallFinishMaximumTimeProperty =
            DependencyProperty.Register(nameof(CanEditCallFinishMaximumTime), typeof(bool), typeof(CallWindow), new PropertyMetadata(false));

        public bool ShowAssignments
        {
            get { return (bool)GetValue(ShowAssignmentsProperty); }
            set { SetValue(ShowAssignmentsProperty, value); }
        }
        public static readonly DependencyProperty ShowAssignmentsProperty =
            DependencyProperty.Register(nameof(ShowAssignments), typeof(bool), typeof(CallWindow), new PropertyMetadata(false));

        public bool CanUpdate
        {
            get { return (bool)GetValue(CanUpdateProperty); }
            set { SetValue(CanUpdateProperty, value); }
        }
        public static readonly DependencyProperty CanUpdateProperty =
            DependencyProperty.Register(nameof(CanUpdate), typeof(bool), typeof(CallWindow), new PropertyMetadata(false));


        private void UpdatePermissions()
        {
            if (CurrentCall == null)
                return;

            if (ButtonText == "Add")
            {
                // יצירת קריאה חדשה: אפשר לערוך את כל השדות פרט לזמן פתיחה (הוא לצפיה בלבד)
                CanEditDetails = true;
                CanEditCallFinishMaximumTime = true;
            }
            else
            {
                switch (CurrentCall.Status)
                {
                    case Status.Open:
                    case Status.OpenAtRisk:
                        CanEditDetails = true;
                        CanEditCallFinishMaximumTime = true; // מאפשר גם שינוי זמן סיום במצב פתוח וסיכון
                        break;

                    case Status.IsBeingTreated:
                        CanEditDetails = false;
                        CanEditCallFinishMaximumTime = true; // בזמן טיפול ניתן לשנות רק זמן סיום
                        break;

                    case Status.Closed:
                    case Status.Expired:
                    case Status.All: // במידה ומשתמש ב-All לטווח בחירה (רק לקריאה, אין עריכה)
                    default:
                        CanEditDetails = false;
                        CanEditCallFinishMaximumTime = false;
                        break;
                }
            }

            ShowAssignments = ButtonText == "Update"
                              && CurrentCall.ListOfAssignmentsForCalls != null
                              && CurrentCall.ListOfAssignmentsForCalls.Any();

            CanUpdate = (ButtonText == "Add") || (ButtonText == "Update" && (CanEditDetails || CanEditCallFinishMaximumTime));
        }


        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // בדיקות בסיסיות תקינות נתונים
                if (string.IsNullOrWhiteSpace(CurrentCall.VerbalDescription))
                {
                    MessageBox.Show("יש להזין תיאור לקריאה.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CurrentCall.CallFinishMaximumTime <= CurrentCall.OpeningTime)
                {
                    MessageBox.Show("זמן סיום מקסימלי חייב להיות אחרי זמן הפתיחה.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (ButtonText == "Add")
                {
                    s_bl.Call.CreateCall(CurrentCall);
                    MessageBox.Show("הקריאה נוספה בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else if (ButtonText == "Update")
                {
                    s_bl.Call.UpdateCallDetails(CurrentCall);
                    MessageBox.Show("פרטי הקריאה עודכנו בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"אירעה שגיאה:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                // לא סוגרים את החלון, המשתמש יכול לתקן ולנסות שוב
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
