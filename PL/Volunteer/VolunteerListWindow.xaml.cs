using BO;
using DO;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Volunteer
{
    public partial class VolunteerListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        int _idVolunteerConnected;

        public BO.VolunteerInList? SelectedVolunteer { get; set; }
        public BO.SortVolunteer selectedSort { get; set; } = BO.SortVolunteer.Id;
        public VolunteerListWindow(int id)
        {
            _idVolunteerConnected = id;
            InitializeComponent();
            queryVolunteerList();
        }

        public IEnumerable<BO.VolunteerInList> VolunteerList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteerList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow), new PropertyMetadata(null));

        public BO.CallType callType { get; set; } = BO.CallType.None;
        public bool IsManager => SessionManager.Instance.GetVolunteer(_idVolunteerConnected).Role == BO.Role.Manager;

        private void queryVolunteerList()
        {
            try
            {
                VolunteerList = s_bl?.Volunteer.GetVolunteersInList(
                    isActive: null,
                    filterByField: (callType == BO.CallType.None) ? null : BO.VolunteerFilterParams.CallType,
                    filterValue: (callType == BO.CallType.None) ? null : callType,
                    sortByField: selectedSort
                )!;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת רשימת המתנדבים: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private volatile DispatcherOperation? _observerOperation = null;

        private void volunteerListObserver()
        {
            if (_observerOperation == null || _observerOperation.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        queryVolunteerList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"שגיאה בעדכון רשימת מתנדבים: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                });
            }
        }

        private void ComboBoxCallType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            queryVolunteerList();
        }

        private void VolunteerListWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Volunteer.AddObserver(volunteerListObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעת התחברות לעדכון אוטומטי: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void VolunteerListWindow_Closed(object sender, EventArgs e)
        {
            try
            {
                s_bl.Volunteer.RemoveObserver(volunteerListObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעת ניתוק תצפית: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new VolunteerWindow().Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בפתיחת חלון הוספת מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void updateVolunteer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedVolunteer != null)
            {
                try
                {
                    new VolunteerWindow(SelectedVolunteer.Id).Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה בפתיחת חלון עדכון מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnDeleteVolunteer_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedVolunteer == null)
            {
                MessageBox.Show("לא נבחר מתנדב למחיקה.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"האם אתה בטוח שברצונך למחוק את המתנדב {SelectedVolunteer.FullName}?",
                "אישור מחיקה",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Volunteer.DeleteVolunteer(SelectedVolunteer.Id);
                    MessageBox.Show("המתנדב נמחק בהצלחה.", "אישור", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (BO.BlDeletionImpossible ex)
                {
                    MessageBox.Show($"המחיקה לא אפשרית:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"אירעה שגיאה במהלך המחיקה: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnUpdateVolunteer_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedVolunteer != null)
            {
                try
                {
                    new VolunteerWindow(SelectedVolunteer.Id).Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה בפתיחת חלון עדכון מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ComboBox_SortVolunteer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            queryVolunteerList();
        }
    }
}
