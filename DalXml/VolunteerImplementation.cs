

namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class VolunteerImplementation : IVolunteer
{

    /// <summary>
    /// Creates a new volunteer record and saves it to the XML file.
    /// Throws a DalAlreadyExistsException if a volunteer with the same ID already exists.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer item)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        if (Read(item.Id) != null)
        {
            throw new DalAlreadyExistsException($"Volunteer with ID={item.Id} already exists");
        }
        else
        {
             Volunteers.Add(item);
            XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);
        }

    }
    /// <summary>
    /// Deletes a volunteer record by ID.
    /// Throws a DalDoesNotExistException if the volunteer does not exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        if (Volunteers.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Volunteer with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);

    }
    /// <summary>
    /// Deletes all volunteer records and clears the XML file.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Volunteer>(), Config.s_volunteers_xml);

    }
    /// <summary>
    /// Reads a volunteer record by ID.
    /// Returns null if the volunteer does not exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        Volunteer volunteer = Volunteers.FirstOrDefault(volunteer => volunteer.Id == id);
        if (volunteer != null)
            return volunteer;
        return null;
    }

    /// <summary>
    /// Reads a volunteer record matching a specific condition.
    /// Returns null if no volunteer matches the filter.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        return Volunteers.FirstOrDefault(filter);
    }

    /// <summary>
    /// Reads all volunteer records, optionally filtered by a condition.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        return filter == null
           ?Volunteers.Select(item => item)
            : Volunteers.Where(filter);
    }
    /// <summary>
    /// Updates an existing volunteer record.
    /// Throws a DalDoesNotExistException if the volunteer does not exist.
    /// </summary>

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)
    {
        List<Volunteer> Volunteers = XMLTools.LoadListFromXMLSerializer<Volunteer>(Config.s_volunteers_xml);
        int index = Volunteers.FindIndex(volunteer => volunteer.Id == item.Id);
        if (index != -1)
        {
           Volunteers[index] = item;
            XMLTools.SaveListToXMLSerializer(Volunteers, Config.s_volunteers_xml);

        }
        else
        {
            throw new DalDoesNotExistException($"Volunteer with ID={item.Id} DoesNotExist");
        }
    }

}


