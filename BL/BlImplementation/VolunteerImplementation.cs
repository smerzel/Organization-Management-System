using BO;
using DalApi;
using DO;
using Helpers;
using System.Text;

namespace BlImplementation;

internal class VolunteerImplementation : BlApi.IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public void AddObserver(Action listObserver) =>
        VolunteerManager.Observers.AddListObserver(listObserver);
    public void AddObserver(int id, Action observer) =>
        VolunteerManager.Observers.AddObserver(id, observer);
    public void RemoveObserver(Action listObserver) =>
        VolunteerManager.Observers.RemoveListObserver(listObserver);
    public void RemoveObserver(int id, Action observer) =>
        VolunteerManager.Observers.RemoveObserver(id, observer);

    public void CreateVolunteer(BO.Volunteer boVolunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        if (!(
             Helpers.VolunteerManager.IsValidFullName(boVolunteer.FullName) &&
             Helpers.VolunteerManager.IsValidPhone(boVolunteer.Phone) &&
             Helpers.VolunteerManager.IsValidEmail(boVolunteer.Email) &&
             Helpers.VolunteerManager.IsValidRole(boVolunteer.Role) &&
             Helpers.VolunteerManager.IsValidActive(boVolunteer.Active) &&
             Helpers.Tools.IsValidAddress(boVolunteer.Address) &&
             Helpers.VolunteerManager.IsValidMaximumDistance(boVolunteer.MaximumDistance) &&
             Helpers.VolunteerManager.IsValidDistanceType(boVolunteer.DistanceType)
           ))
            throw new BO.BlInvalidValueException($"Volunteer with ID={boVolunteer.Id} has invalid value(s).");

        string? passwordToSave = null;
        if (!string.IsNullOrWhiteSpace(boVolunteer.Password))
            passwordToSave = Helpers.VolunteerManager.EncryptPassword(boVolunteer.Password);

        DO.Volunteer doVolunteer = new DO.Volunteer()
        {
            Id = boVolunteer.Id,
            FullName = boVolunteer.FullName,
            Phone = boVolunteer.Phone,
            Email = boVolunteer.Email,
            Role = (DO.Role)boVolunteer.Role,
            Active = boVolunteer.Active,
            Password = passwordToSave,
            Address = boVolunteer.Address,
            Latitude = null,
            Longitude = null,
            MaximumDistance = boVolunteer.MaximumDistance,
            DistanceType = (DO.DistanceType)boVolunteer.DistanceType,
            TypeOfTransportation = (DO.TypeOfTransportation)boVolunteer.TypeOfTransportation
        };

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Volunteer.Create(doVolunteer);
            }
            VolunteerManager.Observers.NotifyItemUpdated(doVolunteer.Id);
            VolunteerManager.Observers.NotifyListUpdated();
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Volunteer with ID={boVolunteer.Id} already exists", ex);
        }

        _ = UpdateCoordinatesAsync(doVolunteer);
    }

    public void DeleteVolunteer(int id)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        IEnumerable<DO.Assignment> assignments;

        lock (AdminManager.BlMutex)
        {
            assignments = _dal.Assignment.ReadAll(assignment => assignment.VolunteerId == id).ToList();
        }

        if (assignments.Any())
        {
            throw new BO.BlDeletionImpossible(
                $"Volunteer with ID={id} has a history of handling tasks and cannot be deleted");
        }

        try
        {
            lock (AdminManager.BlMutex)
            {
                _dal.Volunteer.Delete(id);
            }

            VolunteerManager.Observers.NotifyItemUpdated(id);
            VolunteerManager.Observers.NotifyListUpdated();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does not exist", ex);
        }
    }

    //public BO.Volunteer GetVolunteerDetails(int id)
    //{
    //    var doVolunteer = _dal.Volunteer.Read(id) ??
    //        throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist");

    //    var doAssignment = _dal.Assignment.ReadAll(a => a.VolunteerId == id && a.ActualCallHandlingCompletionTime == null).FirstOrDefault();
    //    DO.Call? doCall = null;
    //    if (doAssignment != null)
    //    {
    //        doCall = _dal.Call.Read(doAssignment.CallId);
    //    }

    //    try
    //    {
    //        BO.Volunteer volunteer = new()
    //        {
    //            Id = id,
    //            FullName = doVolunteer.FullName,
    //            Phone = doVolunteer.Phone,
    //            Email = doVolunteer.Email,
    //            Role = (BO.Role)doVolunteer.Role,
    //            Active = doVolunteer.Active,
    //            TypeOfTransportation = (BO.TypeOfTransportation)doVolunteer.TypeOfTransportation,
    //            Password = doVolunteer.Password,
    //            Address = doVolunteer.Address,
    //            Latitude = doVolunteer.Latitude,
    //            Longitude = doVolunteer.Longitude,
    //            MaximumDistance = doVolunteer.MaximumDistance,
    //            DistanceType = (BO.DistanceType)doVolunteer.DistanceType
    //        };

    //        if (doCall is not null && doAssignment is not null)
    //        { 
    //            volunteer.CallInVolunteerHandling = new()
    //            {
    //                Id = doAssignment.Id,
    //                CallId = doCall.Id,
    //                CallType = (BO.CallType)doCall.CallType,
    //                VerbalDescription = doCall.VerbalDescription,
    //                CallFullAddress = doCall.CallFullAddress,
    //                OpeningTime = doCall.OpeningTime,
    //                CallFinishMaximumTime = doCall.CallFinishMaximumTime,
    //                CallHandlingEntryTime = doAssignment.CallHandlingEntryTime,
    //                ReadingDistanceFromTheCaringVolunteer = VolunteerManager.CalculateDistance(
    //                    doVolunteer.Latitude ?? 0, doVolunteer.Longitude ?? 0,
    //                    doCall.Latitude, doCall.Longitude),
    //                CallStatus = CallManager.GetCallStatus(doCall)
    //            };
    //        }

    //        return volunteer;
    //    }
    //    catch
    //    {
    //        throw new BO.BlInvalidValueException("Problem in returning volunteer details");
    //    }
    //}

    public BO.Volunteer GetVolunteerDetails(int id)
    {
        var doVolunteer = _dal.Volunteer.Read(id) ??
            throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist");

        // מחפשים משימה (Assignment) פתוחה למתנדב (כלומר טיפול שלא הושלם)
        var doAssignment = _dal.Assignment.ReadAll(a => a.VolunteerId == id && a.ActualCallHandlingCompletionTime == null).FirstOrDefault();

        DO.Call? doCall = null;
        if (doAssignment != null)
        {
            // קוראים את הקריאה שהמשימה מתייחסת אליה
            doCall = _dal.Call.Read(doAssignment.CallId);
        }

        try
        {
            BO.Volunteer volunteer = new()
            {
                Id = id,
                FullName = doVolunteer.FullName,
                Phone = doVolunteer.Phone,
                Email = doVolunteer.Email,
                Role = (BO.Role)doVolunteer.Role,
                Active = doVolunteer.Active,
                TypeOfTransportation = (BO.TypeOfTransportation)doVolunteer.TypeOfTransportation,
                Password = doVolunteer.Password,
                Address = doVolunteer.Address,
                Latitude = doVolunteer.Latitude,
                Longitude = doVolunteer.Longitude,
                MaximumDistance = doVolunteer.MaximumDistance,
                DistanceType = (BO.DistanceType)doVolunteer.DistanceType
            };

            // אם יש משימה פתוחה וקריאה תקינה – מציבים את פרטי הקריאה בטיפול במתנדב
            if (doAssignment != null && doCall != null)
            {
                volunteer.CallInVolunteerHandling = new()
                {
                    Id = doAssignment.Id,
                    CallId = doCall.Id,
                    CallType = (BO.CallType)doCall.CallType,
                    VerbalDescription = doCall.VerbalDescription,
                    CallFullAddress = doCall.CallFullAddress,
                    OpeningTime = doCall.OpeningTime,
                    CallFinishMaximumTime = doCall.CallFinishMaximumTime,
                    CallHandlingEntryTime = doAssignment.CallHandlingEntryTime,
                    ReadingDistanceFromTheCaringVolunteer = VolunteerManager.CalculateDistance(
                        doVolunteer.Latitude ?? 0, doVolunteer.Longitude ?? 0,
                        doCall.Latitude, doCall.Longitude),
                    CallStatus = CallManager.GetCallStatus(doCall)
                };
            }
            else
            {
                volunteer.CallInVolunteerHandling = null;
            }

            return volunteer;
        }
        catch
        {
            throw new BO.BlInvalidValueException("Problem in returning volunteer details");
        }
    }


    public IEnumerable<BO.VolunteerInList> GetVolunteerList(bool? isActive, BO.SortVolunteer? boSortVolunteer)
    {
        IEnumerable<DO.Volunteer> doVolunteers;

        lock (AdminManager.BlMutex)
        {
            doVolunteers = isActive != null ?
                _dal.Volunteer.ReadAll(v => v.Active == isActive).ToList() :
                _dal.Volunteer.ReadAll().ToList();
        }

        doVolunteers = boSortVolunteer switch
        {
            BO.SortVolunteer.Id => doVolunteers.OrderBy(v => v.Id),
            BO.SortVolunteer.FullName => doVolunteers.OrderBy(v => v.FullName),
            BO.SortVolunteer.Distance => doVolunteers.OrderBy(v => v.MaximumDistance ?? double.MaxValue),
            _ => doVolunteers.OrderBy(v => v.Id)
        };

        return doVolunteers.Select(v => VolunteerManager.ConvertFromDoToBo(v, _dal)).ToList();
    }

    public int LogIn(int id, string password)
    {
        try
        {
            var volunteer = GetVolunteerDetails(id);
            if (volunteer != null&& volunteer.Password == EncryptPassword(password))
            {
                try { SessionManager.CreateInstance(); } catch { }
                SessionManager.Instance.AddOrUpdateVolunteer(volunteer);
                return id;
            }
            else
            {

                Console.WriteLine($"Volunteer found: {volunteer.FullName}, Password: {volunteer.Password}");
                Console.WriteLine($"Encrypted input password: {EncryptPassword(password)}");
                throw new BO.BlDoesNotExistException("Invalid username or password");
            }
        }
        catch
        {
            throw new BO.BlDoesNotExistException("Invalid username or password");
        }
    }

    public void UpdateVolunteerDetails(int requesterId, BO.Volunteer boVolunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer? existingVolunteer;
        DO.Volunteer? requester;

        lock (AdminManager.BlMutex)
        {
            existingVolunteer = _dal.Volunteer.Read(boVolunteer.Id)
                ?? throw new BO.BlDoesNotExistException($"Volunteer with ID={boVolunteer.Id} does not exist");

            requester = _dal.Volunteer.Read(requesterId)
                ?? throw new BO.BlNoAccessPermissionException($"Requester with ID={requesterId} does not exist");
        }

        bool isManager = requester.Role == DO.Role.Manager;
        bool isSameVolunteer = requesterId == boVolunteer.Id;
        if (!isManager && !isSameVolunteer)
            throw new BO.BlNoAccessPermissionException("No permission to update this volunteer.");

        if (!(
             Helpers.VolunteerManager.IsValidFullName(boVolunteer.FullName) &&
             Helpers.VolunteerManager.IsValidPhone(boVolunteer.Phone) &&
             Helpers.VolunteerManager.IsValidEmail(boVolunteer.Email) &&
             (isManager ? Helpers.VolunteerManager.IsValidRole(boVolunteer.Role) : true) &&
             Helpers.VolunteerManager.IsValidActive(boVolunteer.Active) &&
             Helpers.Tools.IsValidAddress(boVolunteer.Address) &&
             Helpers.VolunteerManager.IsValidMaximumDistance(boVolunteer.MaximumDistance) &&
             Helpers.VolunteerManager.IsValidDistanceType(boVolunteer.DistanceType)
           ))
            throw new BO.BlInvalidValueException($"Volunteer with ID={boVolunteer.Id} has invalid value(s).");

        double? latitude = existingVolunteer.Latitude;
        double? longitude = existingVolunteer.Longitude;

        bool addressChanged = !string.Equals(
            existingVolunteer.Address?.Trim(),
            boVolunteer.Address?.Trim(),
            StringComparison.OrdinalIgnoreCase);

        string? passwordToSave = existingVolunteer.Password;
        if (!string.IsNullOrWhiteSpace(boVolunteer.Password))
            passwordToSave = Helpers.VolunteerManager.EncryptPassword(boVolunteer.Password);

        DO.Volunteer updatedVolunteer = new DO.Volunteer
        {
            Id = boVolunteer.Id,
            FullName = boVolunteer.FullName,
            Phone = boVolunteer.Phone,
            Email = boVolunteer.Email,
            Role = isManager ? (DO.Role)boVolunteer.Role : existingVolunteer.Role,
            Active = boVolunteer.Active,
            Password = passwordToSave,
            Address = boVolunteer.Address,
            Latitude = latitude,
            Longitude = longitude,
            MaximumDistance = boVolunteer.MaximumDistance,
            DistanceType = (DO.DistanceType)boVolunteer.DistanceType,
            TypeOfTransportation = (DO.TypeOfTransportation)boVolunteer.TypeOfTransportation
        };

        lock (AdminManager.BlMutex)
        {
            _dal.Volunteer.Update(updatedVolunteer);
        }

        if (addressChanged)
        {
            _ = UpdateCoordinatesAsync(updatedVolunteer);
        }

        VolunteerManager.Observers.NotifyItemUpdated(updatedVolunteer.Id);
        VolunteerManager.Observers.NotifyListUpdated();
    }

    private async Task UpdateCoordinatesAsync(DO.Volunteer volunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try
        {
            var (lat, lon) = await Helpers.Tools.GetCoordinatesFromAddressAsync(volunteer.Address!);
            if (!Helpers.Tools.AreCoordinatesValid(lat, lon))
                return;

            DO.Volunteer updated = volunteer with { Latitude = lat, Longitude = lon };

            lock (AdminManager.BlMutex)
            {
                _dal.Volunteer.Update(updated);
            }

            VolunteerManager.Observers.NotifyItemUpdated(updated.Id);
            VolunteerManager.Observers.NotifyListUpdated();
        }
        catch { }
    }

    public List<BO.VolunteerInList> FilterVolunteersInList(BO.VolunteerFilterParams? volunteerFilterParams = null, object? filterValue = null)
    {
        if (filterValue is BO.Role)
            filterValue = (DO.Role)filterValue;
        if (filterValue is BO.TypeOfTransportation)
            filterValue = (DO.TypeOfTransportation)filterValue;
        if (filterValue is BO.CallType)
            filterValue = (DO.CallType)filterValue;

        IEnumerable<DO.Volunteer> doVolunteers;
        lock (AdminManager.BlMutex)
        {
            doVolunteers = _dal.Volunteer.ReadAll();
        }

        var volunteersInList = doVolunteers
            .Select(volunteer => VolunteerManager.ConvertFromDoToBo(volunteer, _dal))
            .ToList();

        if (filterValue == null || volunteerFilterParams == null)
            return volunteersInList;

        return volunteersInList.Where(vol =>
        {
            var propertyInfo = typeof(BO.VolunteerInList).GetProperty(volunteerFilterParams.ToString());
            if (propertyInfo == null)
                return false;

            var value = propertyInfo.GetValue(vol);
            return value != null && value.Equals(filterValue);
        }).ToList();
    }

    public IEnumerable<BO.VolunteerInList> GetVolunteersInList(
        bool? isActive = null,
        BO.VolunteerFilterParams? filterByField = null,
        object? filterValue = null,
        BO.SortVolunteer? sortByField = null)
    {
        IEnumerable<DO.Volunteer> doVolunteers;
        lock (AdminManager.BlMutex)
        {
            doVolunteers = _dal.Volunteer.ReadAll();
        }

        if (isActive != null)
            doVolunteers = doVolunteers.Where(v => v.Active == isActive);

        var volunteersInList = doVolunteers
            .Select(v => VolunteerManager.ConvertFromDoToBo(v, _dal))
            .ToList();

        if (filterValue is BO.Role)
            filterValue = (DO.Role)filterValue;
        else if (filterValue is BO.TypeOfTransportation)
            filterValue = (DO.TypeOfTransportation)filterValue;

        if (filterByField.HasValue && filterValue != null)
        {
            volunteersInList = volunteersInList.Where(vol =>
            {
                var property = typeof(BO.VolunteerInList).GetProperty(filterByField.ToString());
                if (property == null)
                    return false;

                var value = property.GetValue(vol);
                return value != null && value.Equals(filterValue);
            }).ToList();
        }

        volunteersInList = sortByField switch
        {
            BO.SortVolunteer.FullName => volunteersInList.OrderBy(v => v.FullName).ToList(),
            BO.SortVolunteer.Id => volunteersInList.OrderBy(v => v.Id).ToList(),
            _ => volunteersInList.OrderBy(v => v.Id).ToList()
        };

        return volunteersInList;
    }

    private static string EncryptPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
