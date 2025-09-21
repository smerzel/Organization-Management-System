using BO;
using Helpers;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PL.Volunteer
{
    public partial class VolunteerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public string ButtonText { get; set; }

        private string? _originalPassword;

        public VolunteerWindow(int id = 0)
        {
            try
            {
                if (id != 0)
                {
                    CurrentVolunteer = s_bl.Volunteer.GetVolunteerDetails(id)!;
                    _originalPassword = CurrentVolunteer.Password;
                    ButtonText = "Update";
                }
                else
                {
                    CurrentVolunteer = new BO.Volunteer() { Id = 0, Role = BO.Role.Volunteer };
                    ButtonText = "Add";
                }

                InitializeComponent();
                this.DataContext = this;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת חלון מתנדב:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        public BO.Volunteer? CurrentVolunteer
        {
            get => (BO.Volunteer?)GetValue(CurrentVolunteerProperty);
            set => SetValue(CurrentVolunteerProperty, value);
        }

        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));

        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentVolunteer!.Password))
                    CurrentVolunteer.Password = _originalPassword;

                if (ButtonText == "Add")
                {
                    s_bl.Volunteer.CreateVolunteer(CurrentVolunteer!);
                    MessageBox.Show("המתנדב נוסף בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (ButtonText == "Update")
                {
                    s_bl.Volunteer.UpdateVolunteerDetails(CurrentVolunteer!.Id, CurrentVolunteer);
                    MessageBox.Show("המתנדב עודכן בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.Close();
            }
            catch (BO.BlInvalidValueException ex)
            {
                MessageBox.Show($"שדות לא תקינים:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.InnerException != null)
                    MessageBox.Show("שגיאה פנימית:\n" + ex.InnerException.Message);
                else
                    MessageBox.Show("שגיאה:\n" + ex.Message);
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentVolunteer!.Id != 0)
                    s_bl.Volunteer.AddObserver(CurrentVolunteer.Id, volunteerObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בהרשמה לעדכון מתנדב:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                if (CurrentVolunteer!.Id != 0)
                    s_bl.Volunteer.RemoveObserver(volunteerObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בהסרת תצפית על מתנדב:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void queryVolunteer()
        {
            try
            {
                CurrentVolunteer = s_bl.Volunteer.GetVolunteerDetails(CurrentVolunteer!.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה ברענון נתוני מתנדב:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private volatile DispatcherOperation? _observerOperation = null;

        private void volunteerObserver()
        {
            if (_observerOperation == null || _observerOperation.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        queryVolunteer();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"שגיאה בעדכון מידע מהשרת:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                });
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is PasswordBox box)
                    CurrentVolunteer!.Password = box.Password;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעדכון סיסמה:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
