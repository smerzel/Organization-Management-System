using BlApi;
using System;
using System.Windows;

namespace PL
{
    /// <summary>
    /// Interaction logic for VolunteerUpdateVolunteerAddressWindow.xaml
    /// </summary>
    public partial class VolunteerUpdateVolunteerAddressWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _volunteerId;

        public string NewAddress
        {
            get => (string)GetValue(NewAddressProperty);
            set => SetValue(NewAddressProperty, value);
        }

        public static readonly DependencyProperty NewAddressProperty =
            DependencyProperty.Register(nameof(NewAddress), typeof(string), typeof(VolunteerUpdateVolunteerAddressWindow));

        public VolunteerUpdateVolunteerAddressWindow(int volunteerId)
        {
            InitializeComponent();
            _volunteerId = volunteerId;

            try
            {
                var volunteer = s_bl.Volunteer.GetVolunteerDetails(volunteerId);
                NewAddress = volunteer.Address ?? string.Empty; // כתובת נוכחית כערך התחלתי
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת נתוני מתנדב: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void UpdateAddressButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var volunteer = s_bl.Volunteer.GetVolunteerDetails(_volunteerId);
                if (volunteer == null)
                {
                    MessageBox.Show("מתנדב לא נמצא.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                volunteer.Address = NewAddress;

                s_bl.Volunteer.UpdateVolunteerDetails(_volunteerId, volunteer);

                MessageBox.Show("הכתובת עודכנה בהצלחה", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעדכון הכתובת: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
