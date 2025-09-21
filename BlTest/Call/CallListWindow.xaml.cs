using BO;
using PL.Volunteer;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Configuration;
using System.Resources;

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for CallListWindow.xaml
    /// </summary>
    public partial class CallListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        private int _volunteerConnectedId;
        public BO.Status? selectedStatus { get; set; } = Status.All; // i change there
        public BO.SortCall selectedSort { get; set; } = BO.SortCall.Id;

        public BO.CallInList? SelectedCall
        {
            get => (BO.CallInList?)GetValue(SelectedCallProperty);
            set => SetValue(SelectedCallProperty, value);
        }

        public static readonly DependencyProperty SelectedCallProperty =
            DependencyProperty.Register(nameof(SelectedCall), typeof(BO.CallInList), typeof(CallListWindow), new PropertyMetadata(null));

        public IEnumerable<BO.CallInList> CallList
        {
            get => (IEnumerable<BO.CallInList>)GetValue(CallListProperty);
            set => SetValue(CallListProperty, value);
        }

        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register(nameof(CallList), typeof(IEnumerable<BO.CallInList>), typeof(CallListWindow), new PropertyMetadata(null));

        // --- Constructors ---

        public CallListWindow(int volunteerConnectedId)
        {
            _volunteerConnectedId = volunteerConnectedId;
            InitializeComponent();
            queryCallList();
        }

        public CallListWindow(int volunteerConnectedId, BO.Status status)
        {
            _volunteerConnectedId = volunteerConnectedId;
            selectedStatus = status;
            InitializeComponent();
            queryCallList();
        }

        // --- Load & Unload ---

        private void CallListWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Call.AddObserver(CallListObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בהרשמה למשקיף: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CallListWindow_Closed(object sender, EventArgs e)
        {
            try
            {
                s_bl.Call.RemoveObserver(CallListObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בהסרת משקיף: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CallListObserver() => queryCallList();

        // --- Query Data ---

        private void queryCallList()
        {
            try
            {
                CallList = s_bl?.Call.GetCallInList(
                    selectedStatus.HasValue ? BO.CallFilterParams.Status : null,
                    selectedStatus,
                    selectedSort
                ) ?? new List<BO.CallInList>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת רשימת הקריאות: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- UI Events ---

        private void updateCall_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCall != null)
            {
                try
                {
                    new CallWindow(SelectedCall.CallId, _volunteerConnectedId).Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה בפתיחת החלון: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnDeleteCall_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCall == null)
            {
                MessageBox.Show("לא נבחרה קריאה למחיקה", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show(
                $"האם אתה בטוח שברצונך למחוק את הקריאה {SelectedCall.CallId}?",
                "אישור מחיקה",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Call.DeleteCall(SelectedCall.CallId);
                    MessageBox.Show("הקריאה נמחקה בהצלחה.", "אישור", MessageBoxButton.OK, MessageBoxImage.Information);
                    queryCallList();
                }
                catch (BO.BlDeletionImpossible ex)
                {
                    // הודעה ממוקדת למקרה שמחיקה לא אפשרית בגלל קשרים או סטטוס
                    MessageBox.Show(ex.Message, "מחיקה לא אפשרית", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    // כל שגיאה אחרת
                    MessageBox.Show($"אירעה שגיאה במהלך המחיקה: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new CallWindow(0, _volunteerConnectedId).Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בפתיחת חלון הוספה: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ComboBox_Status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            queryCallList();
        }

        private void ComboBox_Sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            queryCallList();
        }

        private void btnDelete_Assigment(object sender, RoutedEventArgs e)
        {
            if (SelectedCall == null)
            {
                MessageBox.Show("לא נבחרה קריאה לביטול הקצאה", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show(
                "האם אתה בטוח שברצונך לבטל את ההקצאה לקריאה זו?",
                "אישור ביטול הקצאה",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    int volunteerId = s_bl.Call.GetVolunteerIdByCallId(SelectedCall.Id ?? 0) ?? 0;
                    if (volunteerId == 0)
                    {
                        MessageBox.Show("לא נמצא מתנדב להקצאה זו.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    int volnteerId = s_bl.Call.GetVolunteerIdByCallId(SelectedCall.Id ?? 0)??0;
                    s_bl.Call.CancelAssignment(SelectedCall.CallId);
                    MessageBox.Show($"המתנדב עם מזהה {volnteerId} יישלח לו מייל על הביטול.", "אישור", MessageBoxButton.OK, MessageBoxImage.Information);
                    //// אפשר לשלוח מייל למתנדב - כאן hardcoded לדוגמה, מומלץ לשפר לפי היגיון המערכת שלך
                    SendEmail(volnteerId);

                    MessageBox.Show("ההקצאה בוטלה והמייל נשלח בהצלחה.", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                    queryCallList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"אירעה שגיאה במהלך הביטול או שליחת המייל: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("הפעולה בוטלה.", "הודעה", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private static void SendEmail(int volunteerId)
        {
            try
            {
                BO.Volunteer volunteer = s_bl.Volunteer.GetVolunteerDetails(volunteerId);

                if (volunteer == null || string.IsNullOrWhiteSpace(volunteer.Email))
                {
                    MessageBox.Show("לא נמצא מתנדב או שאין לו כתובת מייל", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string emailUser = ConfigurationManager.AppSettings["EmailUser"];
                string emailPassword = ConfigurationManager.AppSettings["EmailPassword"];

                var message = new System.Net.Mail.MailMessage();
                message.From = new System.Net.Mail.MailAddress(emailUser, "Guardians Organization", Encoding.UTF8);
                message.To.Add(new System.Net.Mail.MailAddress(volunteer.Email));
                message.Subject = "עדכון ביטול הקצאה";

                string imageContentId = "logoImage";

                string htmlBody = $@"
                    <html>
                    <body>
                        <h2>שלום {volunteer.FullName},</h2>
                        <p>ההקצאה שלך בוטלה על ידי מנהל המערכת.</p>
                        <img src=""cid:{imageContentId}"" alt=""Logo"" width=""200""/>
                    </body>
                    </html>";

                var htmlView = System.Net.Mail.AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");

                //string logoPath = @"C:\Users\משתמש\source\repos\dotnet5785_6783_6916\PL\Resources\logo.png";
                //var linkedLogo = new System.Net.Mail.LinkedResource(logoPath, "image/png")
                //{
                //    ContentId = "logoImage",
                //    TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                //};

                //htmlView.LinkedResources.Add(linkedLogo);

                message.AlternateViews.Add(htmlView);
                message.IsBodyHtml = true;

                var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(emailUser, emailPassword),
                    EnableSsl = true
                };

                client.Send(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("אירעה שגיאה בשליחת המייל: " + ex.Message, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
