using DalApi;
using DalTest;
using BO;
using DO;
using BlApi;
using static Program;

internal class Program
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    /// <summary>
    /// Represents the options available in the main menu for displaying various submenus.
    /// </summary>
    public enum DisplayOfMainMenu
    {
        Exit,
        show_A_submenu_for_an_entity_IVolunteer,
        show_A_submenu_for_an_entity_Icall,
        show_A_submenu_for_an_entity_Iadmin,


    }

    /// <summary>
    /// Enumeration representing options for an entity submenu.
    /// </summary>
    public enum SubmenuForVolunteer
    {
        exit,
        create,
        read,
        read_all,
        update,
        delete,
        logIn
    }

    /// <summary>
    /// Represents the options available in the submenu related to calls.
    /// </summary>
    public enum SubmenuForCall
    {
        exit,
        create,
        read,
        read_all,
        update,
        delete,
        AmountCalls,
        ClosedCallList,
        OpenCallList,
        EndOfTreatmentUpdate,
        UndoOfTreatmentUpdate,
        ChoosingCallForTreatment
    }

    /// <summary>
    /// Represents the units of time available for use in the system.
    /// </summary>
    public enum TimeUnit
    {
        Minute,
        Hour,
        Day,
        Month
    }
    /// <summary>
    /// Enumeration representing options for the configuration submenu.
    /// </summary>
    public enum ShowASubMenuForAdminEntity
    {
        Exit,
        GetClock,
        ForwardClock,
        GetMaxRange,
        SetMaxRange,
        ResetDB,
        InitializeDB
    }
    /// <summary>
    /// Represents the criteria by which volunteers can be filtered or sorted.
    /// </summary>
    public enum FilterOrSortVolunteersByValue
    {
        Id,
        FullName,
        Distance,
        carryingWeapon
    }
    /// <summary>
    /// Represents the criteria by which calls can be filtered or sorted.
    /// </summary>
    public enum FilterOrSortCallsByValue
    {
        Id,
        address,
        Latitude,
        Longitude,
        CallType
    }
    /// <summary>
    /// Represents the possible statuses of a call.
    /// </summary>
    public enum Status
    {
        Open,
        IsBeingTreated,
        Closed,
        Expired,
        OpenAtRisk

    }
    /// <summary>
    /// Displays the main menu and handles user interaction for selecting an option.
    /// </summary>
    private static void displayOfMainMenu()
    {
        while (true)
        {
            Console.WriteLine("Select an action from the main menu:");
            Console.WriteLine("0. Exit the main menu");
            Console.WriteLine("1. show A submenu for an entity Volunteer,");
            Console.WriteLine("2. show_A_submenu_for_an_entity_call,");
            Console.WriteLine("3. show_A_submenu_for_an_entity_Admin,");
            Console.WriteLine("Select the appropriate number from the options above:");
            DisplayOfMainMenu option = (DisplayOfMainMenu)int.Parse(Console.ReadLine());
            switch (option)
            {
                case DisplayOfMainMenu.Exit:
                    return;
                case DisplayOfMainMenu.show_A_submenu_for_an_entity_IVolunteer:
                    displayVolunteerMenu("Volunteer");
                    break;
                case DisplayOfMainMenu.show_A_submenu_for_an_entity_Icall:
                    displayCallMenu("Call");
                    break;
                case DisplayOfMainMenu.show_A_submenu_for_an_entity_Iadmin:
                    displayAdminMenu();
                    break;
            }
        }
    }
    /// <summary>
    /// Displays a submenu for a specific entity and handles user interaction.
    /// </summary>
    private static void displayCallMenu(string name_entity)
    {
        Console.WriteLine("Select an action from the entity menu:");
        Console.WriteLine("0 to exit");
        Console.WriteLine("1 to create");
        Console.WriteLine("2 to read ");
        Console.WriteLine("3 to readAll ");
        Console.WriteLine("4 to update");
        Console.WriteLine("5 to delete");
        Console.WriteLine("6 to AmountCalls");
        Console.WriteLine("7 to ClosedCallList");
        Console.WriteLine("8 to OpenCallList");
        Console.WriteLine("9 to EndOfTreatmentUpdate");
        Console.WriteLine("10 to UndoOfTreatmentUpdate");
        Console.WriteLine("11 to ChoosingCallForTreatment");

        SubmenuForCall option = (SubmenuForCall)int.Parse(Console.ReadLine());


        // Handle selected submenu option
        switch (option)
        {
            case SubmenuForCall.exit:
                return;
            case SubmenuForCall.create:
                createOrUpdateCall(true);
                break;
            case SubmenuForCall.read:
                readEntity(name_entity);
                break;
            case SubmenuForCall.read_all:
                readAllEntity(name_entity);
                break;
            case SubmenuForCall.update:
                createOrUpdateCall(false);
                break;
            case SubmenuForCall.delete:
                deleteEntity(name_entity);
                break;
            case SubmenuForCall.AmountCalls:
              int[] CallsAmount=s_bl.Call.GetAmountCalls();
                foreach (var (item, index) in CallsAmount.Select((value, index) => (value, index)))
                {
                    var statusCall = (BO.Status)Enum.ToObject(typeof(BO.Status), index);
                    Console.WriteLine($"Status: {statusCall}, Count: {item}");
                }
                break;
            case SubmenuForCall.ClosedCallList:
                GetClosedOrOpenedCallList(false);
                break;
            case SubmenuForCall.OpenCallList:
                GetClosedOrOpenedCallList(true);
                break;
            case SubmenuForCall.EndOfTreatmentUpdate:
                UndoOrEndOfTreatmentUpdate(true);
                break;
            case SubmenuForCall.UndoOfTreatmentUpdate:
                UndoOrEndOfTreatmentUpdate(false);
                break;
            case SubmenuForCall.ChoosingCallForTreatment:
                Console.WriteLine("enter volunteer Id and call Id");
                int volunteerId = int.Parse(Console.ReadLine());
                int calltId = int.Parse(Console.ReadLine());
                s_bl.Call.ChoosingCallForTreatment(volunteerId, calltId);
                break;

        }
    }
    /// <summary>
    /// Handles the update of a volunteer's treatment status, either marking it as ended or undoing the update.
    /// </summary>
    private static void UndoOrEndOfTreatmentUpdate(bool isEnd)
    {
        Console.WriteLine("enter volunteer Id and assigment Id");
        int volunteerId = int.Parse(Console.ReadLine());
        int assigmentId = int.Parse(Console.ReadLine());
        if (isEnd)
        {
            s_bl.Call.EndOfTreatmentUpdate(volunteerId, assigmentId);
        }
        else 
        {
            s_bl.Call.UndoOfTreatmentUpdate(volunteerId,assigmentId);
        }
    }

    /// <summary>
    /// Displays the volunteer menu and allows the user to select an action for a specific entity.
    /// </summary>
    private static void displayVolunteerMenu(string name_entity)
    {
        Console.WriteLine("Select an action from the entity menu:");
        Console.WriteLine("0 to exit");
        Console.WriteLine("1 to create");
        Console.WriteLine("2 to read ");
        Console.WriteLine("3 to readAll ");
        Console.WriteLine("4 to update");
        Console.WriteLine("5 to delete");
        Console.WriteLine("6 to logIn");

        SubmenuForVolunteer option = (SubmenuForVolunteer)int.Parse(Console.ReadLine());


        // Handle selected submenu option
        switch (option)
        {
            case SubmenuForVolunteer.exit:
                return;
            case SubmenuForVolunteer.create:
                createOrUpdateVolunteer(true);
                break;
            case SubmenuForVolunteer.read:
                readEntity(name_entity);
                break;
            case SubmenuForVolunteer.read_all:
                readAllEntity(name_entity);
                break;
            case SubmenuForVolunteer.update:
                createOrUpdateVolunteer(false);
                break;
            case SubmenuForVolunteer.delete:
                deleteEntity(name_entity);
                break;
            case SubmenuForVolunteer.logIn:
                logIn();
                break;

        }
    }


    /// <summary>
    /// Creates a new entity based on the provided entity name.
    /// </summary>
    public static void displayAdminMenu() {
        while (true)
        {
            Console.WriteLine("Select an action from the admin menu:");
            Console.WriteLine("0 - Exit");
            Console.WriteLine("1 - GetClock");
            Console.WriteLine("2 - ForwardClock");
            Console.WriteLine("3 - GetMaxRange");
            Console.WriteLine("4 - SetMaxRange");
            Console.WriteLine("5 - ResetDB");
            Console.WriteLine("6 - InitializeDB");

            if (!int.TryParse(Console.ReadLine(), out int menuSelection) ||
                !Enum.IsDefined(typeof(ShowASubMenuForAdminEntity), menuSelection))
            {
                Console.WriteLine("Invalid selection. Please try again.");
                return;
            }

            ShowASubMenuForAdminEntity option = (ShowASubMenuForAdminEntity)menuSelection;

            switch (option)
            {
                case ShowASubMenuForAdminEntity.Exit:
                    return;

                case ShowASubMenuForAdminEntity.GetClock:
                    Console.WriteLine(s_bl.Admin.GetClock());
                    break;

                case ShowASubMenuForAdminEntity.ForwardClock:
                    Console.WriteLine("Select a time unit:");
                    Console.WriteLine("0 - Minute");
                    Console.WriteLine("1 - Hour");
                    Console.WriteLine("2 - Day");
                    Console.WriteLine("3 - Month");

                    if (!int.TryParse(Console.ReadLine(), out int timeUnitSelection) ||
                        !Enum.IsDefined(typeof(TimeUnit), timeUnitSelection))
                    {
                        Console.WriteLine("Invalid time unit. Please try again.");
                        return;
                    }

                    TimeUnit selectedTimeUnit = (TimeUnit)timeUnitSelection;
                    s_bl.Admin.ForwardClock((BO.TimeUnit)selectedTimeUnit);
                    break;

                case ShowASubMenuForAdminEntity.GetMaxRange:
                    Console.WriteLine(s_bl.Admin.GetMaxRange());
                    break;

                case ShowASubMenuForAdminEntity.SetMaxRange:
                    Console.Write("Enter new max range: ");
                    if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan maxRange))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                        return;
                    }
                    s_bl.Admin.SetMaxRange(maxRange);
                    break;

                case ShowASubMenuForAdminEntity.ResetDB:
                    s_bl.Admin.ResetDB();
                    break;

                case ShowASubMenuForAdminEntity.InitializeDB:
                    s_bl.Admin.InitializeDB();
                    break;
            }
        }
}
    /// <summary>
    /// Displays a list of either closed or open calls for a specific volunteer, filtered and sorted according to user inputs.
    /// </summary>
    public static void GetClosedOrOpenedCallList(bool isOpened)
    {
        Console.WriteLine("Please enter the volunteer ID:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        // קבלת ערך סינון לפי סוג הקריאה
        Console.WriteLine("Choose a call type to filter closed calls:");
        Console.WriteLine("0 - None (no filtering)");
        Console.WriteLine("1 - Thefts");
        Console.WriteLine("2 - Licentiousness");
        Console.WriteLine("3 - None");

        BO.CallType? callType = GetEnumInput<BO.CallType>();

        // קבלת שדה מיון
        Console.WriteLine("Choose a field to sort the closed calls list:");
        Console.WriteLine("0 - ID");
        Console.WriteLine("1 - Address");
        Console.WriteLine("2 - Latitude");
        Console.WriteLine("3 - Longitude");
        Console.WriteLine("4 - CallType");

        BO.CallInListField? sortField = GetEnumInput<BO.CallInListField>();

        // קריאה לפונקציה ב-BL
        IEnumerable<BO.ClosedCallInList> closedCalls;
        IEnumerable<BO.OpenCallInList> openCalls;
        if (isOpened)
        {
            // אם סוג הקריאה לא שווה ל-None, נסנן לפי סוג הקריאה
            if (callType.HasValue && callType.Value != BO.CallType.None)
            {
               // closedCalls = s_bl.Call.GetClosedCallList(volunteerId, sortField, callType);
                closedCalls = s_bl.Call.GetClosedCallList(214856916, null, null);
            }
            else
            {
                closedCalls = s_bl.Call.GetClosedCallList(214856916, null, null);
                // closedCalls = s_bl.Call.GetClosedCallList(volunteerId, sortField, null); // אם לא נבחר סוג קריאה, לא עושים סינון לפי סוג
            }

            // הדפסת התוצאות
            Console.WriteLine("Closed calls for volunteer:");
            foreach (var call in closedCalls)
            {
                Console.WriteLine(call);
            }
        }
        else
        {
            if (callType.HasValue && callType.Value != BO.CallType.None)
            {
                //openCalls = s_bl.Call.GetOpenCallList(volunteerId, sortField, callType);
                openCalls = s_bl.Call.GetOpenCallList(volunteerId, null, null);
            }
            else
            {
              //  openCalls = s_bl.Call.GetOpenCallList(volunteerId, sortField, null); // אם לא נבחר סוג קריאה, לא עושים סינון לפי סוג
                openCalls = s_bl.Call.GetOpenCallList(volunteerId, null, null); // אם לא נבחר סוג קריאה, לא עושים סינון לפי סוג
            }

            // הדפסת התוצאות
            Console.WriteLine("Closed calls for volunteer:");
            foreach (var call in openCalls)
            {
                Console.WriteLine(call);
            }
        }
    }
    /// <summary>
    /// Logs in a volunteer by validating their name and password, then displays their role.
    /// </summary>
    public static void logIn()
    {
        Console.WriteLine("please enter name and password");
       // string name = Console.ReadLine();
        int name = int.Parse(Console.ReadLine());
        string password = Console.ReadLine();
        Console.WriteLine("your role: " + s_bl.Volunteer.LogIn(name, password));

    }

    /// <summary>
    /// מקבלת קלט מהמשתמש וממירה אותו לערך Enum, מחזירה null אם הקלט אינו חוקי.
    /// </summary>
    private static T? GetEnumInput<T>() where T : struct, Enum
    {
        string? input = Console.ReadLine();
        return Enum.TryParse(input, out T result) && Enum.IsDefined(typeof(T), result) ? result : (T?)null;
    }


    /// <summary>
    /// Creates or updates a volunteer record based on user input.
    /// </summary>
    private static void createOrUpdateVolunteer(bool isCreat)
    {
        Console.WriteLine("Enter Id:");
        int id;
        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for ID.");
        }

        Console.WriteLine("Enter FullName:");
        string fullName = Console.ReadLine();
        Console.WriteLine("Enter Phone:");
        string phone = Console.ReadLine();
        Console.WriteLine("Enter Email:");
        string email = Console.ReadLine();
        Console.WriteLine("Enter Role:");
        BO.Role role;
        int roleId;
        do
        {
            Console.WriteLine("Please enter a valid integer for the role :");
        }
        while (!int.TryParse(Console.ReadLine(), out roleId));

        role = (BO.Role)roleId;
        Console.WriteLine("Enter Active:");
        bool active;
        while (!bool.TryParse(Console.ReadLine(), out active))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for active.");
        }
        Console.WriteLine("Enter Password:");
        string password = Console.ReadLine();
        Console.WriteLine("Enter Address:");
        string address = Console.ReadLine();
        Console.WriteLine("Enter Latitude:");
        double latitude;
        while (!double.TryParse(Console.ReadLine(), out latitude))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for latitude.");
        }
        Console.WriteLine("Enter Longitude:");
        double longitude;
        while (!double.TryParse(Console.ReadLine(), out longitude))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
        }
        Console.WriteLine("Enter MaximumDistance:");
        double maximumDistance;
        while (!double.TryParse(Console.ReadLine(), out maximumDistance))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
        }
        Console.WriteLine("Enter DistanceType:");
        BO.DistanceType distanceType;
        int distanceTypeId;
        do
        {
            Console.WriteLine("Please enter a valid integer for the role :");
        }
        while (!int.TryParse(Console.ReadLine(), out distanceTypeId));

        distanceType = (BO.DistanceType)distanceTypeId;
        if (isCreat)
        {
            // יצירת אובייקט Volunteer דרך הקונסטרוקטור ברירת מחדל
            var volunteer = new BO.Volunteer
            {
                Id = id,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Role = role,
                Active = active,
                Password = password,
                Address = address,
                Latitude = latitude,
                Longitude = longitude,
                MaximumDistance = maximumDistance,
                DistanceType = distanceType
            };

            // יצירת המתנדב דרך ה-Create
            s_bl.Volunteer!.CreateVolunteer(volunteer);
        }
        else
        {
            BO.Volunteer volunteer = s_bl.Volunteer.GetVolunteerDetails(id);
            BO.Volunteer updatedVolunteer = new BO.Volunteer
            {
                FullName = fullName ?? volunteer.FullName,
                Phone = phone ?? volunteer.Phone,
                Email = email ?? volunteer.Email,
                Active = active,
                DistanceType = distanceType,
                Password = password ?? volunteer.Password,
                Address = address ?? volunteer.Address,
                Latitude = latitude != 0 ? latitude : volunteer.Latitude,
                Longitude = longitude != 0 ? longitude : volunteer.Longitude,
                MaximumDistance = maximumDistance != 0 ? maximumDistance : volunteer.MaximumDistance
            };
            s_bl.Volunteer.UpdateVolunteerDetails(id, updatedVolunteer);
        }

    }
    /// <summary>
    /// Creates or updates a call record based on user input.
    /// </summary>
    private static void createOrUpdateCall(bool isCreate)
    {
        Console.WriteLine("Enter Id:");
       
        int id;
        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for ID.");
        }
        Console.WriteLine("Enter CallType:");
           BO.CallType callType;
        int callTypeId;
        do
        {
            Console.WriteLine("Please enter a valid integer for the callType :");
        }
        while (!int.TryParse(Console.ReadLine(), out callTypeId));

        callType = (BO.CallType)callTypeId;
        Console.WriteLine("Enter CallFullAddress:");
        string callFullAddress = Console.ReadLine();
        Console.WriteLine("Enter Latitude:");
        double latitude;
        while (!double.TryParse(Console.ReadLine(), out latitude))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for latitude.");
        }
        Console.WriteLine("Enter Longitude:");
        double longitude;
        while (!double.TryParse(Console.ReadLine(), out longitude))
        {
            Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
        }
        Console.WriteLine("OpeningTime (format: yyyy-MM-dd HH:mm, or leave empty): ");
        DateTime openTime;
        string openingTime = Console.ReadLine();

        while (!DateTime.TryParse(openingTime, out openTime))
        {
            Console.WriteLine("Invalid input, please enter a valid date and time.");
            openingTime = Console.ReadLine();
        }
        Console.WriteLine("Enter VerbalDescription:");
        string verbalDescription = Console.ReadLine();
        Console.WriteLine("CallFinishMaximumTime (format: yyyy-MM-dd HH:mm, or leave empty): ");
        string callFinishMaximumTime = Console.ReadLine();
        DateTime? CallFinish = string.IsNullOrWhiteSpace(callFinishMaximumTime)
          ? (DateTime?)null
          : DateTime.Parse(callFinishMaximumTime);

        if (isCreate)
        {
            s_bl.Call!.CreateCall(new BO.Call()
            {
                Id = 0,
                CallType = callType,
                CallFullAddress = callFullAddress,
                Latitude = latitude,
                Longitude = longitude,
                OpeningTime = openTime,
                VerbalDescription = verbalDescription,
                CallFinishMaximumTime = CallFinish,
            });
        }
        else
        {
            BO.Call call = s_bl.Call.GetCallDetails(id);
            BO.Call updateEntity = new BO.Call()
            {
                Id = call.Id,
                CallType = callType == null ? callType : call.CallType,
                CallFullAddress = callFullAddress ?? call.CallFullAddress,
                Latitude = latitude != 0 ? latitude : call.Latitude,
                Longitude = longitude != 0 ? longitude : call.Longitude,
                OpeningTime = openTime,
                VerbalDescription = verbalDescription ?? call.VerbalDescription,
                CallFinishMaximumTime = CallFinish ?? call.CallFinishMaximumTime,


            };
            s_bl.Call!.UpdateCallDetails(updateEntity);
        }
    }

    /// <summary>
    /// Creates or updates an assignment record based on user input.
    /// </summary>


    /// <summary>
    /// Reads all entities of a specific type.
    /// </summary>
    private static void readAllEntity(string name_entity)
    {
        List<BO.CallInList> calls;
        List<BO.VolunteerInList> volunteers;

        switch (name_entity)
        {
            case "Volunteer":
                Console.WriteLine("Choose whether you are an active employee or not. ");
                bool isActive=bool.Parse(Console.ReadLine());
                Console.WriteLine("Select a filter or sorting option for Volunteers:");
                Console.WriteLine("0 - Id");
                Console.WriteLine("1 - FullName");
                Console.WriteLine("2 - Distance");
                Console.WriteLine("3 - CarryingWeapon");

                if (!int.TryParse(Console.ReadLine(), out int volunteerFilterSelection) ||
                    !Enum.IsDefined(typeof(FilterOrSortVolunteersByValue), volunteerFilterSelection))
                {
                    Console.WriteLine("Invalid selection. Using default: Id");
                    volunteerFilterSelection = (int)FilterOrSortVolunteersByValue.Id;
                }

                FilterOrSortVolunteersByValue selectedVolunteerFilter = (FilterOrSortVolunteersByValue)volunteerFilterSelection;
                volunteers = s_bl.Volunteer!.GetVolunteerList(isActive, (BO.SortVolunteer)selectedVolunteerFilter).ToList();
                volunteers.ForEach(volunteer => Console.WriteLine(volunteer));
                break;

            case "Call":
                Console.WriteLine("Select a filter or sorting option for Calls:");
                Console.WriteLine("0 - Id");
                Console.WriteLine("1 - Address");
                Console.WriteLine("2 - Latitude");
                Console.WriteLine("3 - Longitude");
                Console.WriteLine("4 - CallType");

                if (!int.TryParse(Console.ReadLine(), out int callFilterSelection) ||
                    !Enum.IsDefined(typeof(FilterOrSortCallsByValue), callFilterSelection))
                {
                    Console.WriteLine("Invalid selection. Using default: Id");
                    callFilterSelection = (int)FilterOrSortCallsByValue.Id;
                }

                FilterOrSortCallsByValue selectedCallFilter = (FilterOrSortCallsByValue)callFilterSelection;
               // calls = s_bl.Call!.GetCallInList((BO.CallSortParams)selectedCallFilter,null, (BO.CallFilterParams)selectedCallFilter).ToList();
                calls = s_bl.Call!.GetCallInList(null,null, null).ToList();
                calls.ForEach(call => Console.WriteLine(call));
                break;
        }
    }



    /// <summary>
    /// Reads an entity based on the provided entity name.
    /// </summary>
    public static void readEntity(string name_entity)
    {
        
        BO.Call call;
        BO.Volunteer volunteer;
        Console.WriteLine("please enter id of " + name_entity);
        int id = int.Parse(Console.ReadLine());
        switch (name_entity)
        {
            case "Volunteer":
                volunteer = s_bl.Volunteer.GetVolunteerDetails(id);
                Console.WriteLine(volunteer);
                break;
            case "Call":
                call = s_bl.Call.GetCallDetails(id);
                Console.WriteLine(call);
                break;
           
        }
    }

    /// <summary>
    /// Deletes an entity based on the provided entity name.
    /// </summary>
    public static void deleteEntity(string name_entity)
    {

        Console.WriteLine("please enter id of " + name_entity);
        int id = int.Parse(Console.ReadLine());
        switch (name_entity)
        {
            case "Volunteer":
                s_bl.Volunteer!.DeleteVolunteer(id);
                break;
            case "Call":
                s_bl.Call!.DeleteCall(id);
                break;
                //case "Assignment":
                //    s_dal.Assignment!.Delete(id);
                //    break;
        }
    }
    /// <summary>
    /// Displays all data by reading and printing all entities: Volunteer, Call, and Assignment.
    /// </summary>
    private static void displayAllData()
    {
        readAllEntity("Volunteer");
        readAllEntity("Call");
        readAllEntity("Assignment");
    }
    /// <summary>
    /// The entry point of the application. Initializes and displays the main menu.
    /// </summary>
    static void Main(string[] args)
    {
        try
        {

            //    Initialization.Do(s_dal);
            displayOfMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

    }
}
