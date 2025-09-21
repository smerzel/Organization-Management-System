using Helpers;
using PL.Helpers;
using PL.Volunteer;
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

namespace PL
{
    /// <summary>
    /// Interaction logic for LogIn.xaml
    /// </summary>
    public partial class LogIn : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        //public BO.Volunteer? Volunteer { get { return (BO.Volunteer?)GetValue(VolunteerProperty); } set { SetValue(VolunteerProperty, value); } }
        //public static readonly DependencyProperty VolunteerProperty = DependencyProperty.Register("Volunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));
        public int IdInput
        {
            get => (int)GetValue(IdInputProperty);
            set => SetValue(IdInputProperty, value);
        }

        public static readonly DependencyProperty IdInputProperty =
            DependencyProperty.Register(nameof(IdInput), typeof(int), typeof(LogIn), new PropertyMetadata(null));

        public string PasswordInput
        {
            get => (string)GetValue(PasswordInputProperty);
            set => SetValue(PasswordInputProperty, value);
        }

        public static readonly DependencyProperty PasswordInputProperty =
            DependencyProperty.Register(nameof(PasswordInput), typeof(string), typeof(LogIn), new PropertyMetadata(string.Empty));

        public LogIn()
        {
            InitializeComponent();
        }
        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    //if (int.TryParse(IdInput, out int id))
        //    //{
        //    try
        //    {
        //        int ans = s_bl.Volunteer.LogIn(IdInput, PasswordInput);
        //        //Volunteer.Role =s_bl.Volunteer.LogIn(id,PasswordInput) ;

        //        if (ans != 0)
        //        {
        //            var volunteer = SessionManager.Instance.GetVolunteer(ans);
        //            //SessionContext.ConnectedVolunteerId = ans;
        //            MessageBox.Show("התחברות בוצעה בהצלחה!", volunteer.FullName);


        //            if (volunteer.Role == BO.Role.Manager)
        //            {
        //                bool managerExists = SessionManager.Instance
        //                  .GetAllVolunteers()
        //                 .Any(v => v.Role == BO.Role.Manager && v.Id != ans);

        //                if (managerExists)
        //                {
        //                    MessageBox.Show("כבר יש מנהל אחר מחובר. לא ניתן להיכנס כמנהל נוסף.");
        //                    SessionManager.Instance.RemoveVolunteer (ans);
        //                    return;
        //                }
        //                PasswordInput = string.Empty;
        //                //this.Close();
        //                //new LogIn().ShowDialog();
        //                new MainWindow(ans).ShowDialog();

        //            }
        //            else if (SessionManager.Instance.GetVolunteer(ans).Role == BO.Role.Volunteer)
        //            {
        //                PasswordInput = string.Empty;
        //                //this.Close();
        //                //new LogIn().ShowDialog();
        //                //new VolunteerMainWindow(ans).ShowDialog();
        //                new VolunteerMainWindow(ans).Show();
        //                //new VolunteerWindow(0,ans).ShowDialog();
        //            }

        //            // נקה את הסיסמה ותסגור את החלון
        //            //PasswordInput = string.Empty;
        //            //this.Close();
        //            //new LogIn().ShowDialog();

        //        }
        //        //{
        //        //    string encryptedInput = EncryptPassword(PasswordInput); // הצפנת הסיסמה שהמשתמש הקליד

        //        //if (encryptedInput == Volunteer.Password)
        //        //{

        //        //}
        //        //else
        //        //{
        //        //    MessageBox.Show("סיסמה שגויה.");
        //        //    PasswordInput = string.Empty;
        //        //}
        //    }

        //    catch (Exception)
        //    {
        //        MessageBox.Show("לא נמצא מתנדב עם ת.ז זו.");
        //        PasswordInput = string.Empty;
        //    }
        //    //}
        //    //else
        //    //{
        //    //    MessageBox.Show("אנא הזן מספר ת.ז תקני.");
        //    //}
        //}
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int ans = s_bl.Volunteer.LogIn(IdInput, PasswordInput);

                if (ans != 0)
                {
                    var volunteer = SessionManager.Instance.GetVolunteer(ans);
                    MessageBox.Show("התחברות בוצעה בהצלחה!", volunteer.FullName);

                    PasswordInput = string.Empty;

                    if (volunteer.Role == BO.Role.Manager)
                    {
                        bool managerExists = SessionManager.Instance
                            .GetAllVolunteers()
                            .Any(v => v.Role == BO.Role.Manager && v.Id != ans);

                        if (managerExists)
                        {
                            MessageBox.Show("כבר יש מנהל אחר מחובר. לא ניתן להיכנס כמנהל נוסף.");
                            SessionManager.Instance.RemoveVolunteer(ans);
                            return;
                        }

                        var mainWindow = new MainWindow(ans);
                        mainWindow.Closed += (s, args) =>
                        {
                            SessionManager.Instance.RemoveVolunteer(ans);
                        };
                        mainWindow.Show();
                    }
                    else if (volunteer.Role == BO.Role.Volunteer)
                    {
                        var volunteerWindow = new VolunteerMainWindow(ans);
                        volunteerWindow.Closed += (s, args) =>
                        {
                            SessionManager.Instance.RemoveVolunteer(ans);
                        };
                        volunteerWindow.Show();
                    }
                    // כאן לא סוגרים ולא מסתירים את חלון ההתחברות!
                }
            }
            catch (Exception)
            {
                MessageBox.Show("לא נמצא מתנדב אחד מהשדות אינם תקניים/ אנו פנו למנהל המערכת.");
                PasswordInput = string.Empty;
            }
        }



        private void LogWindow_Closed(object sender, EventArgs e)
        {
        }
        //private void queryVolunteer()
        //{

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
                PasswordInput = passwordBox.Password;
        }



       
    }
}
