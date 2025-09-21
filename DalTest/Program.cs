
using Dal;
using DalApi;
using DO;
using System.Data.SqlTypes;



namespace DalTest
{
    internal class Program
    {
        /// <summary>
        /// Static instance of the IDal interface implementation used as the Data Access Layer.
        /// </summary>
      //  static readonly IDal s_dal = new DalList(); //stage 2 לשים לבבבבבבבבבבבבבבבבבבבבבבב!!!!!!!!!!!!!!!!!!!!!!!!!
        //static readonly IDal s_dal = new DalXml(); //stage 3
        static readonly IDal s_dal = Factory.Get; //stage 4
       //private static IVolunteer? s_dalVolunteer = new VolunteerImplementation(); //stage 1
       //private static ICall? s_dalCall = new CallImplementation();
      //private static IAssignment? s_dalAssignment = new AssignmentImplementation();
     //private static IConfig? s_dalConfig = new ConfigImplementation(); //stage 1

        /// <summary>
        /// Enumeration representing options for an entity submenu.
        /// </summary>
        public enum DisplayOfMainMenu
        {
            Exit,
            show_A_submenu_for_an_entity_Volunteer,
            show_A_submenu_for_an_entity_call,
            show_A_submenu_for_an_entity_assignment,
            Performing_an_initialization_of_all_data,
            Display_all_available_data,
            Show_a_submenu_for_a_configuration_entity,
            Database_and_configuration_data_reset

        }

        /// <summary>
        /// Enumeration representing options for an entity submenu.
        /// </summary>
        public enum SubmenuForEntity
        {
            exit,
            create,
            read,
            read_all,
            update,
            delete,
            deleteall
        }

        /// <summary>
        /// Enumeration representing options for the configuration submenu.
        /// </summary>
        public enum ShowASubMenuForConfigurationEntity
        {
            exit,
            Advance_system_clock_per_minute,
            Advance_system_clock_by_an_hour,
            Display_current_value,
            Set_a_new_value,
            Display_Configuration,
            Zero_values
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
                Console.WriteLine("3. show_A_submenu_for_an_entity_assignmentl,");
                Console.WriteLine("4. Performing_an_initialization_of_all_data,");
                Console.WriteLine("5.   Display_all_available_data,");
                Console.WriteLine("6. Show_a_submenu_for_a_configuration_entity,");
                Console.WriteLine("7.   Database_and_configuration_data_reset");
                Console.WriteLine("Select the appropriate number from the options above:");
                DisplayOfMainMenu option = (DisplayOfMainMenu)int.Parse(Console.ReadLine());
                // Handle selected menu option
                switch (option)
                {
                    case DisplayOfMainMenu.Exit:
                        return;
                    case DisplayOfMainMenu.show_A_submenu_for_an_entity_Volunteer:
                        displayEntityMenu("Volunteer");
                        break;
                    case DisplayOfMainMenu.show_A_submenu_for_an_entity_call:
                        displayEntityMenu("Call");
                        break;
                    case DisplayOfMainMenu.show_A_submenu_for_an_entity_assignment:
                        displayEntityMenu("Assignment");
                        break;
                    case DisplayOfMainMenu.Performing_an_initialization_of_all_data://we need to check it
                        //Initialization.Do(s_dal);
                        Initialization.Do();
                        break;
                    case DisplayOfMainMenu.Display_all_available_data:
                        displayAllData();
                        break;
                    case DisplayOfMainMenu.Show_a_submenu_for_a_configuration_entity:
                        displayConfigSubMenu();
                        break;
                    case DisplayOfMainMenu.Database_and_configuration_data_reset:
                        // Reset all entities and configuration data
                        s_dal.Volunteer!.DeleteAll();
                        s_dal.Assignment!.DeleteAll();
                        s_dal.Config!.Reset();
                        s_dal.Call!.DeleteAll();
                        break;

                }
            }
        }
        /// <summary>
        /// Displays a submenu for a specific entity and handles user interaction.
        /// </summary>
        private static void displayEntityMenu(string name_entity)
        {
            Console.WriteLine("Select an action from the entity menu:");
            Console.WriteLine("0 to exit");
            Console.WriteLine("1 to create");
            Console.WriteLine("2 to read ");
            Console.WriteLine("3 to readAll ");
            Console.WriteLine("4 to update");
            Console.WriteLine("5 to delete");
            Console.WriteLine("6 to deleteall");

            SubmenuForEntity option = (SubmenuForEntity)int.Parse(Console.ReadLine());


            // Handle selected submenu option
            switch (option)
            {
                case SubmenuForEntity.exit:
                    return;
                case SubmenuForEntity.create:
                    createEntity(name_entity);
                    break;
                case SubmenuForEntity.read:
                    readEntity(name_entity);
                    break;
                case SubmenuForEntity.read_all:
                    readAllEntity(name_entity);
                    break;
                case SubmenuForEntity.update:
                    updateEntity(name_entity);
                    break;
                case SubmenuForEntity.delete:
                    deleteEntity(name_entity);
                    break;
                case SubmenuForEntity.deleteall:
                    deletAllEntity(name_entity);
                    break;

            }
        }

        /// <summary>
        /// Creates a new entity based on the provided entity name.
        /// </summary>
        private static void createEntity(string name_entity)
        {
            switch (name_entity)
            {
                case "Volunteer":
                    createOrUpdateVolunteer(true);
                    break;
                case "Call":
                    createOrUpdateCall(true);
                    break;
                case "Assignment":
                    createOrUpdatAssignment(true);
                    break;

            }
        }

        /// <summary>
        /// Updates an entity based on the provided entity name.
        /// </summary>
        private static void updateEntity(string name_entity)
        {
            switch (name_entity)
            {
                case "Volunteer":
                    createOrUpdateVolunteer(false);
                    break;
                case "Call":
                    createOrUpdateCall(false);
                    break;
                case "Assignment":
                    createOrUpdatAssignment(false);
                    break;


            }
        }/// <summary>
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

            //int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter FullName:");
            string fullName = Console.ReadLine();
            Console.WriteLine("Enter Phone:");
            string phone = Console.ReadLine();
            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Role:");
            Role role;
            int roleId;
            do
            {
                Console.WriteLine("Please enter a valid integer for the role :");
            }
            while (!int.TryParse(Console.ReadLine(), out roleId));

            role = (Role)roleId;

            //Role role = (Role)int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Active:");
            //bool active = bool.Parse(Console.ReadLine());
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
            //double latitude = double.Parse(Console.ReadLine());
            double latitude;
            while (!double.TryParse(Console.ReadLine(), out latitude))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for latitude.");
            }
            Console.WriteLine("Enter Longitude:");
            // double longitude = double.Parse(Console.ReadLine());
            double longitude;
            while (!double.TryParse(Console.ReadLine(), out longitude))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
            }
            Console.WriteLine("Enter MaximumDistance:");
            // double maximumDistance = double.Parse(Console.ReadLine());
            double maximumDistance;
            while (!double.TryParse(Console.ReadLine(), out maximumDistance))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
            }
            Console.WriteLine("Enter DistanceType:");
            //DistanceType distanceType = (DistanceType)int.Parse(Console.ReadLine());
            DistanceType distanceType;
            int distanceTypeId;
            do
            {
                Console.WriteLine("Please enter a valid integer for the role :");
            }
            while (!int.TryParse(Console.ReadLine(), out distanceTypeId));

            distanceType = (DistanceType) distanceTypeId;

            TypeOfTransportation typeOfTransportation;
            int typeOfTransportationId;
            do
            {
                Console.WriteLine("Please enter a valid integer for the role :");
            }
            while (!int.TryParse(Console.ReadLine(), out typeOfTransportationId));

            typeOfTransportation = (TypeOfTransportation)typeOfTransportationId;
            if (isCreat)
            {
                s_dal.Volunteer!.Create(
                  new Volunteer(id,
                  fullName,
                  phone,
                  email,
                  role, active,
                  password,
                  address,
                 latitude,
                  longitude,
                  maximumDistance,
                 distanceType,
                 typeOfTransportation));
            }
            else
            {
                Volunteer volunteer = s_dal.Volunteer.Read(id);
                Volunteer updatedVolunteer = volunteer with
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
                    MaximumDistance = maximumDistance != 0 ? maximumDistance : volunteer.MaximumDistance,
                    TypeOfTransportation = typeOfTransportation 
                };
                s_dal.Volunteer.Update(updatedVolunteer);
            }
        }
        /// <summary>
        /// Creates or updates a call record based on user input.
        /// </summary>
        private static void createOrUpdateCall(bool isCreate)
        {
            Console.WriteLine("Enter Id:");
            //int id = int.Parse(Console.ReadLine());
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for ID.");
            }
            Console.WriteLine("Enter CallType:");
            // CallType callType = (CallType)int.Parse(Console.ReadLine()); 
            CallType callType;
            int callTypeId;
            do
            {
                Console.WriteLine("Please enter a valid integer for the callType :");
            }
            while (!int.TryParse(Console.ReadLine(), out callTypeId));

            callType = (CallType)callTypeId;
            Console.WriteLine("Enter CallFullAddress:");
            string callFullAddress = Console.ReadLine();
            Console.WriteLine("Enter Latitude:");
            //double latitude = double.Parse(Console.ReadLine());
            double latitude;
            while (!double.TryParse(Console.ReadLine(), out latitude))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for latitude.");
            }
            Console.WriteLine("Enter Longitude:");
            // double longitude = double.Parse(Console.ReadLine());
            double longitude;
            while (!double.TryParse(Console.ReadLine(), out longitude))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for longitude.");
            }
            Console.WriteLine("OpeningTime (format: yyyy-MM-dd HH:mm, or leave empty): ");
            //string openingTime = Console.ReadLine();
            //DateTime openTime = DateTime.Parse(openingTime);
            DateTime openTime;
            string openingTime = Console.ReadLine();

            while (!DateTime.TryParse(openingTime, out openTime))
            {
                Console.WriteLine("Invalid input, please enter a valid date and time.");
                openingTime = Console.ReadLine(); // מבקשים קלט נוסף אם הקלט שגוי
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
                s_dal.Call!.Create(new Call(0, callType, callFullAddress, latitude, longitude, openTime, verbalDescription, CallFinish));
            }
            else
            {
                Call call = s_dal.Call.Read(id);
                Call updateEntity = call with
                {
                    Id= call.Id,
                    CallType = callType == null ? callType : call.CallType,
                    CallFullAddress = callFullAddress ?? call.CallFullAddress,
                    Latitude = latitude != 0 ? latitude : call.Latitude,
                    Longitude = longitude != 0 ? longitude : call.Longitude,
                    OpeningTime = openTime ,
                    VerbalDescription = verbalDescription ?? call.VerbalDescription,
                    CallFinishMaximumTime = CallFinish ?? call.CallFinishMaximumTime,


                };
                s_dal.Call!.Update(updateEntity);
            }
        }

        /// <summary>
        /// Creates or updates an assignment record based on user input.
        /// </summary>
        private static void createOrUpdatAssignment(bool isCreate)
        {
            Console.WriteLine("Enter CallId:");
          //  int callId = int.Parse(Console.ReadLine()); Console.WriteLine("Enter Id:");
            int callId;
            while (!int.TryParse(Console.ReadLine(), out callId))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for callId.");
            }
            Console.WriteLine("Enter VolunteerId:");
            //int volunteerId = int.Parse(Console.ReadLine());
            int volunteerId;
            while (!int.TryParse(Console.ReadLine(), out volunteerId))
            {
                Console.WriteLine("Invalid input, please enter a valid integer for volunteerId.");
            }
            Console.WriteLine("CallHandlingEntryTime (format: yyyy-MM-dd HH:mm, or leave empty): ");
            string callHandlingEntryTime = Console.ReadLine();
            DateTime EntryTime = DateTime.Parse(callHandlingEntryTime);

            Console.WriteLine("ActualCallHandlingCompletionTime (format: yyyy-MM-dd HH:mm, or leave empty): ");
            string actualCallHandlingCompletionTime = Console.ReadLine();
            DateTime? CompletionTime = string.IsNullOrWhiteSpace(actualCallHandlingCompletionTime)
              ? (DateTime?)null
              : DateTime.Parse(actualCallHandlingCompletionTime);
            Console.WriteLine("Enter TypeOfCallHandlingCompletion:");
            TypeOfCallHandlingCompletion typeOfCallHandlingCompletion = (TypeOfCallHandlingCompletion)int.Parse(Console.ReadLine()); ;
            if (isCreate)
            {
                s_dal.Assignment!.Create(
             new Assignment(0, callId, volunteerId, EntryTime, CompletionTime, typeOfCallHandlingCompletion));
            }
            else
            {
                Assignment existingAssignment = s_dal.Assignment.Read(callId);
                Assignment updatedAssignment = existingAssignment with
                {
                    CallId = callId,
                    VolunteerId = volunteerId,
                    CallHandlingEntryTime = EntryTime,
                    ActualCallHandlingCompletionTime = CompletionTime ?? existingAssignment.ActualCallHandlingCompletionTime,
                    TypeOfCallHandlingCompletion = typeOfCallHandlingCompletion
                };
                s_dal.Assignment.Update(updatedAssignment);
            }


        }

        /// <summary>
        /// Reads all entities of a specific type.
        /// </summary>
        private static void readAllEntity(string name_entity)
        {
            List<Assignment> assignments;
            List<Call> calls;
            List<Volunteer> volunteers;
            switch (name_entity)
            {
                case "Volunteer":
                    volunteers = s_dal.Volunteer!.ReadAll().ToList();
                    volunteers.ForEach(volunteer => Console.WriteLine(volunteer));
                    break;
                case "Call":
                    calls = s_dal.Call!.ReadAll().ToList();
                    calls.ForEach(call => Console.WriteLine(call));
                    break;
                case "Assignment":
                    assignments = s_dal.Assignment!.ReadAll().ToList();
                    assignments.ForEach(assignment => Console.WriteLine(assignment));

                    break;
            }
        }


        /// <summary>
        /// Deletes all entities of a specific type.
        /// </summary>
        private static void deletAllEntity(string name_entity)
        {
            switch (name_entity)
            {
                case "Volunteer":
                    s_dal.Volunteer!.DeleteAll();
                    break;
                case "Call":
                    s_dal.Call!.ReadAll().ToList();
                    break;
                case "Assignment":
                    s_dal.Assignment!.ReadAll().ToList();
                    break;
            }


        }

        /// <summary>
        /// Reads an entity based on the provided entity name.
        /// </summary>
        public static void readEntity(string name_entity)
        {
            Assignment assignment;
            Call call;
            Volunteer volunteer;
            Console.WriteLine("please enter id of " + name_entity);
            int id = int.Parse(Console.ReadLine());
            switch (name_entity)
            {
                case "Volunteer":
                    volunteer = s_dal.Volunteer.Read(id);
                    Console.WriteLine(volunteer);
                    break;
                case "Call":
                    call = s_dal.Call.Read(id);
                    Console.WriteLine(call);
                    break;
                case "Assignment":
                    assignment = s_dal.Assignment.Read(id);
                    Console.WriteLine(assignment);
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
                    s_dal.Volunteer!.Delete(id);
                    break;
                case "Call":
                    s_dal.Call!.Delete(id);
                    break;
                case "Assignment":
                    s_dal.Assignment!.Delete(id);
                    break;
            }
        }

        private static void displayAllData()
        {
            readAllEntity("Volunteer");
            readAllEntity("Call");
            readAllEntity("Assignment");
        }
        private static void displayConfigSubMenu()
        {
            while (true)
            {
                Console.WriteLine("Select an action from the entity menu:");
                Console.WriteLine("0 to exit");
                Console.WriteLine("1 to Advance_system_clock_per_minuteAdvance_system_clock_per_minute");
                Console.WriteLine("2 to Advance_system_clock_by_an_hourAdvance_system_clock_by_an_hour ");
                Console.WriteLine("3 to Display_current_value");
                Console.WriteLine("4 to Set_a_new_value ");
                Console.WriteLine("5 to Display_Configuration");
                Console.WriteLine("6 to Zero_values");

                ShowASubMenuForConfigurationEntity option = (ShowASubMenuForConfigurationEntity)int.Parse(Console.ReadLine());



                switch (option)
                {
                    case ShowASubMenuForConfigurationEntity.exit:
                        return;
                    case ShowASubMenuForConfigurationEntity.Advance_system_clock_per_minute:
                        s_dal.Config!.Clock = s_dal.Config.Clock.AddMinutes(1);
                        break;
                    case ShowASubMenuForConfigurationEntity.Advance_system_clock_by_an_hour:
                        s_dal.Config!.Clock = s_dal.Config.Clock.AddHours(1);
                        break;
                    case ShowASubMenuForConfigurationEntity.Display_current_value:
                        Console.WriteLine($"Current time: {s_dal.Config!.Clock}");
                        break;
                    case ShowASubMenuForConfigurationEntity.Set_a_new_value:
                        Console.WriteLine("Setting the time");
                        string newValue = Console.ReadLine();
                        DateTime? value = string.IsNullOrWhiteSpace(newValue)
                          ? (DateTime?)null
                          : DateTime.Parse(newValue);
                        if (value != null)
                            s_dal.Config!.Clock = (DateTime)value;
                        return;
                    case ShowASubMenuForConfigurationEntity.Display_Configuration:
                        Console.WriteLine($"Current configuration value: {s_dal.Config!.Clock}");
                        break;
                    case ShowASubMenuForConfigurationEntity.Zero_values:
                        s_dal.Config!.Reset();
                        break;

                }
            }
        }
        static void Main(string[] args)
        {
            try
            {
                //Initialization.Do();
                //    Initialization.Do(s_dal);
                displayOfMainMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }
    }
}




