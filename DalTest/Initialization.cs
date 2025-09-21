namespace DalTest;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;

public static class Initialization
{
    private static IDal? s_dal;
    private static readonly Random s_rand = new();
    private const int MaxDaysBackForCallOpen = 30;

    private static readonly string[] ValidIDs = {
        "123456782", "234567890", "345678901", "456789012", "567890123",
        "678901234", "789012345", "890123456", "901234567", "012345678",
        "135792468", "246813579", "357924680", "468135791", "579246802",
        "680357913"
    };

    private static string EncryptPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    private static void CreateVolunteers()
    {
        string[] names = {
            "Eyal Cohen", "Yonatan Levy", "Omri Bar", "David Ben-David", "Alon Shapira",
            "Amit Kaplan", "Ori Regev", "Adam Gold", "Guy Dahan", "Nir Shamir",
            "Omer Peretz", "Itai Golan", "Yuval Mor", "Shai Even", "Tomer Almog"
        };

        string[] phones = {
            "050-1234567","052-9876543","054-4567890","053-3214567","058-7891234",
            "050-9871234","052-6549871","054-3219870","053-7896541","058-4563217",
            "050-6541237","052-7893214","054-1237890","053-9874561","058-3216549"
        };

        string[] emails = names.Select(n => n.Split()[0].ToLower() + "@example.com").ToArray();

        string[] addresses = {
            "25 HARAV KOOK ST, JERUSALEM, ISRAEL",
            "50 KING GEORGE ST, JERUSALEM, ISRAEL",
            "10 AGRIPAS ST, JERUSALEM, ISRAEL",
            "5 JABOTINSKY ST, JERUSALEM, ISRAEL",
            "20 PALMA ST, JERUSALEM, ISRAEL",
            "15 HILLEL ST, JERUSALEM, ISRAEL",
            "12 SHMUEL HANAVI ST, JERUSALEM, ISRAEL",
            "8 BAR ILAN ST, JERUSALEM, ISRAEL",
            "45 SHIVTEI ISRAEL ST, JERUSALEM, ISRAEL",
            "30 YERUSHALMI ST, JERUSALEM, ISRAEL",
            "10 ROTHSCHILD BLVD, TEL AVIV, ISRAEL",
            "1 ALLENBY ST, TEL AVIV, ISRAEL",
            "12 DIZENGOFF ST, TEL AVIV, ISRAEL",
            "5 IBN GABIROL ST, TEL AVIV, ISRAEL",
            "7 HERTZL ST, TEL AVIV, ISRAEL"
        };

        double[] latitudes = {
            31.7813333, 31.7815395, 31.7836001, 31.7761063, 31.7717163,
            31.7811613, 31.7996204, 31.7902002, 31.7865442, 31.7778112,
            32.0649322, 32.0637393, 32.0749873, 32.0804301, 32.0583312
        };

        double[] longitudes = {
            35.2212914, 35.2162832, 35.2173005, 35.2051041, 35.2209395,
            35.2197551, 35.2234351, 35.2199003, 35.2229132, 35.2241022,
            34.7742168, 34.7708963, 34.7754723, 34.7819947, 34.7666211
        };

        for (int i = 0; i < names.Length; i++)
        {
            string id = ValidIDs[i];
            Role role = i == 0 ? Role.Manager : Role.Volunteer;
            bool active = i == 0 || s_rand.NextDouble() < 0.75;

            string rawPassword = names[i].Split()[0].ToLower() + "1234";
            string encryptedPassword = EncryptPassword(rawPassword);
            s_dal!.Volunteer.Create(new Volunteer(
                Id: int.Parse(id),
                FullName: names[i],
                Phone: phones[i],
                Email: emails[i],
                Role: role,
                Active: active,
                Password: encryptedPassword,
                Address: addresses[i],
                Latitude: latitudes[i],
                Longitude: longitudes[i],
                DistanceType: DistanceType.AerialDistance,
                MaximumDistance: s_rand.Next(5, 20),
                TypeOfTransportation: (TypeOfTransportation)s_rand.Next(0, 3)
            ));
        }
    }

    private static void CreateCalls()
    {
        string[] descriptions = {
            "FIRE IN RESIDENTIAL BUILDING",
            "PERSON TRAPPED IN ELEVATOR",
            "ROAD TRAFFIC ACCIDENT",
            "MEDICAL EMERGENCY",
            "COLLAPSED WALL"
        };

        string[] addresses = {
            "25 YEHUDA HALEVI ST, TEL AVIV, ISRAEL",
            "50 ARLOZOROV ST, TEL AVIV, ISRAEL",
            "13 SDEROT BEN GURION, TEL AVIV-YAFO, ISRAEL",
            "30 JABOTINSKY ST, PETAH TIKVA, ISRAEL",
            "17 ROTHSCHILD BLVD, TEL AVIV, ISRAEL",
            "21 HERZL ST, HAIFA, ISRAEL",
            "5 HANEVIIM ST, BEERSHEBA, ISRAEL"
        };

        double[] lats = {
            32.0638923, 32.0867933, 32.0809022, 32.0907291,
            32.0659196, 32.8166653, 31.250200
        };

        double[] lons = {
            34.7723123, 34.7895122, 34.7742549, 34.8782047,
            34.7751233, 34.9969731, 34.792610
        };

        DateTime now = s_dal!.Config.Clock;

        for (int i = 0; i < 50; i++)
        {
            DateTime open = now.AddMinutes(-s_rand.Next(1, MaxDaysBackForCallOpen * 24 * 60));
            DateTime? finish = s_rand.NextDouble() > 0.3
                ? open.AddMinutes(s_rand.Next(30, 600))
                : null;

            s_dal.Call.Create(new Call(
                Id: 0,
                CallType: (CallType)s_rand.Next(0, 3),
                CallFullAddress: addresses[i % addresses.Length],
                Latitude: lats[i % lats.Length],
                Longitude: lons[i % lons.Length],
                OpeningTime: open,
                CallFinishMaximumTime: finish,
                VerbalDescription: descriptions[s_rand.Next(descriptions.Length)]
            ));
        }
    }
    private static void CreateAssignments()
    {
        var calls = s_dal!.Call.ReadAll().ToList();
        var volunteers = s_dal.Volunteer.ReadAll()
            .Where(v => v.Active && v.Role == Role.Volunteer)
            .ToList();

        var existingAssignments = s_dal.Assignment.ReadAll().ToList();
        var callIdsSet = calls.Select(c => c.Id).ToHashSet();

        // מחיקת הקצאות עם קריאות לא קיימות
        foreach (var assignment in existingAssignments)
        {
            if (!callIdsSet.Contains(assignment.CallId))
            {
                Console.WriteLine($"Removing invalid assignment Id {assignment.Id} with non-existing CallId {assignment.CallId}");
                s_dal.Assignment.Delete(assignment.Id);
            }
        }

        var unassignedCalls = calls
            .Where(c => !existingAssignments.Any(a => a.CallId == c.Id))
            .ToList();

        int nextId = existingAssignments.Any() ? existingAssignments.Max(a => a.Id) + 1 : 1;

        // רשימת הקצאות בטיפול בזמן אמת
        var assignmentsInProgress = s_dal.Assignment.ReadAll()
            .Where(a => a.ActualCallHandlingCompletionTime == null && a.TypeOfCallHandlingCompletion == null)
            .ToList();

        // יצירת 5 הקצאות בטיפול - אחת לכל מתנדב
        for (int i = 0; i < 5 && i < unassignedCalls.Count && i < volunteers.Count; i++)
        {
            var call = unassignedCalls[i];
            var vol = volunteers[i];

            bool volunteerHasInProgress = assignmentsInProgress.Any(a => a.VolunteerId == vol.Id);
            bool callAlreadyAssigned = assignmentsInProgress.Any(a => a.CallId == call.Id);

            if (volunteerHasInProgress || callAlreadyAssigned)
                continue;

            DateTime entry = call.OpeningTime.AddMinutes(10);

            s_dal.Assignment.Create(new Assignment(
                Id: 0,
                CallId: call.Id,
                VolunteerId: vol.Id,
                CallHandlingEntryTime: entry,
                ActualCallHandlingCompletionTime: null,
                TypeOfCallHandlingCompletion: null
            ));

            assignmentsInProgress.Add(new Assignment
            {
                CallId = call.Id,
                VolunteerId = vol.Id,
                ActualCallHandlingCompletionTime = null,
                TypeOfCallHandlingCompletion = null
            });
        }

        // יצירת 50 הקצאות אקראיות
        for (int i = 0; i < 50; i++)
        {
            var call = calls[s_rand.Next(calls.Count)];
            var vol = volunteers[s_rand.Next(volunteers.Count)];
            DateTime entry = call.OpeningTime.AddMinutes(5 + s_rand.Next(5, 20));

            bool shouldEnd = s_rand.NextDouble() < 0.6;
            DateTime? end = shouldEnd ? entry.AddMinutes(s_rand.Next(15, 90)) : null;

            // בדיקה אם מותר להוסיף הקצאה ללא סיום
            if (!shouldEnd)
            {
                bool volunteerHasInProgress = assignmentsInProgress.Any(a => a.VolunteerId == vol.Id);
                bool callAlreadyAssigned = assignmentsInProgress.Any(a => a.CallId == call.Id);

                if (volunteerHasInProgress || callAlreadyAssigned)
                    continue;
            }

            TypeOfCallHandlingCompletion? completion = null;
            if (end != null)
            {
                // בחר רנדומלית בין WasTreated (0) ל־SelfCancellation (1) בלבד
                int randomCompletion = s_rand.Next(0, 2); // 0 or 1
                completion = (TypeOfCallHandlingCompletion)randomCompletion;
            }


            if (!callIdsSet.Contains(call.Id))
            {
                Console.WriteLine($"Skipping assignment to non-existing CallId {call.Id}");
                continue;
            }

            s_dal.Assignment.Create(new Assignment(
                Id: 0,
                CallId: call.Id,
                VolunteerId: vol.Id,
                CallHandlingEntryTime: entry,
                ActualCallHandlingCompletionTime: end,
                TypeOfCallHandlingCompletion: completion
            ));

            // אם ללא סיום – לעדכן ברשימת בטיפול
            if (!shouldEnd)
            {
                assignmentsInProgress.Add(new Assignment
                {
                    CallId = call.Id,
                    VolunteerId = vol.Id,
                    ActualCallHandlingCompletionTime = null,
                    TypeOfCallHandlingCompletion = null
                });
            }
        }
    }



    public static void Do()
    {
        s_dal = DalApi.Factory.Get;

        Console.WriteLine("Clearing all data...");
        s_dal.Volunteer.DeleteAll();
        s_dal.Call.DeleteAll();
        s_dal.Assignment.DeleteAll();

        Console.WriteLine("Creating volunteers...");
        CreateVolunteers();

        Console.WriteLine("Creating calls...");
        CreateCalls();

        Console.WriteLine("Creating assignments...");
        CreateAssignments();

        Console.WriteLine("Initialization complete ✅");
    }
}
