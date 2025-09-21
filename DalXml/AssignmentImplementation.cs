

namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class AssignmentImplementation : IAssignment
{

    /// <summary>
    /// Creates a new assignment, assigns it a new ID, and saves it to XML.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        int id = Config.NextAssignmentId;
        Assignment assignment = item with { Id = id };
        Assignments.Add(assignment);
        XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
    }


    /// <summary>
    /// Deletes an assignment by ID. Throws an exception if the assignment doesn't exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        if (Assignments.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Assignment with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
    }


    /// <summary>
    /// Deletes all assignments by saving an empty list to XML.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Assignment>(), Config.s_assignments_xml);
    }

    /// <summary>
    /// Reads an assignment by ID. Returns null if the assignment doesn't exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
            return Assignments.FirstOrDefault(assignment => assignment.Id == id);
        }


    /// <summary>
    /// Reads an assignment using a custom filter. Returns null if no match is found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        return Assignments.FirstOrDefault(filter);
    }


    /// <summary>
    /// Reads all assignments, optionally applying a filter.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        return filter == null
            ? Assignments
            : Assignments.Where(filter);
    }


    /// <summary>
    /// Updates an existing assignment by ID. Throws an exception if the assignment is not found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        int index = Assignments.FindIndex(assignment => assignment.Id == item.Id);
        if (index != -1)
        {
           Assignments[index] = item;
            XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
        }
        else
        {
            throw new DalDoesNotExistException($"Assignment with ID={item.Id} DoesNotExist");
        }
    }
}
