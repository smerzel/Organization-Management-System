using BO;
using Helpers;
using PL.Helpers;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
namespace PL;
public class ConvertUpdateToTrueKey : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? buttonText = value as string;
        if (buttonText is null)
            return false;
        return buttonText == "Update"; // אם מצב עדכון, אז true, אחרת false
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class ConvertAddToTrueKey : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? buttonText = value as string;
        if (buttonText is null)
            return false;
        return buttonText == "Add"; // במצב הוספה הפקד פעיל, אחרת לא
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ConverterRoleToIsEnabled : IValueConverter
{
    // input: role as string (למשל "Admin" או "Volunteer")
    // output: true אם מנהל, אחרת false (מפעיל את השדה רק למנהלים)
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {

        string? role = value as string;
        return role == "Admin"; // מאופשר רק אם מנהל
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
       => throw new NotImplementedException();
    
}
public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value == null ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? Visibility.Visible : Visibility.Collapsed;

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class VolunteerUpdatePermissionToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var volunteer = value as BO.VolunteerInList;
        if (volunteer == null)
            return Visibility.Collapsed;

        var current = SessionManager.Instance.GetVolunteer(SessionContext.ConnectedVolunteerId);
        

        bool canUpdate =
            current.Role == BO.Role.Manager ||
            current.Id == volunteer.Id;

        return canUpdate ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class ConverterRoleToVisibility : IValueConverter
{
    // מציג את הרכיב רק אם המשתמש מנהל
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string? role = value as string;
        return role == "Admin" ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class NullToIsEnabledConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // מאופשר אם אין ערך (כלומר אין קריאה בטיפול)
        return value == null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class CallEditModeConverter : IValueConverter
{
    // parameter: "All", "OnlyMaxTime", "None"
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not Status status || parameter is not string mode)
            return false;

        return mode switch
        {
            "All" => status == Status.Open || status == Status.OpenAtRisk,
            "OnlyMaxTime" => status == Status.IsBeingTreated,
            "None" => status == Status.Closed || status == Status.Expired,
            _ => false
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class SimulatorStateToContentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isRunning = value is bool b && b;
        return isRunning ? "עצור סימולטור" : "הפעל סימולטור";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => !(bool)value;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => !(bool)value;
}
public class SimulatorButtonTextConverter : IValueConverter
{
    // המרה מ־bool ל־string עבור טקסט הכפתור
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isRunning)
        {
            return isRunning ? "עצור סימולטור" : "הפעל סימולטור";
        }
        return "הפעל סימולטור"; // ברירת מחדל במקרה של ערך לא תקין
    }

    // לא מממשים המרה חזרה
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
    
}
public class CanDeleteCallMultiConverter : IMultiValueConverter
{
    // values[0] = Status, values[1] = TotalAllocations
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2)
            return Visibility.Collapsed;

        if (values[0] is Status status && values[1] is int totalAllocations)
        {
            bool canDelete = (status == Status.Open) && (totalAllocations == 0);
            if (targetType == typeof(Visibility))
                return canDelete ? Visibility.Visible : Visibility.Collapsed;
            if (targetType == typeof(bool))
                return canDelete;
        }
        return Visibility.Collapsed;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
public class CanCancelAssignmentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Status status)
        {
            bool canCancel = status == Status.IsBeingTreated;
            if (targetType == typeof(Visibility))
                return canCancel ? Visibility.Visible : Visibility.Collapsed;
            if (targetType == typeof(bool))
                return canCancel;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
