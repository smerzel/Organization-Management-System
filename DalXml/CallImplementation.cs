
namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

internal class CallImplementation : ICall
{


    /// <summary>
    /// Converts an XElement to a Call object.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    static Call getCall(XElement c)
    {
        return new DO.Call(
            Id: c.ToIntNullable("Id") ?? throw new FormatException("Can't convert Id."),
            CallType: Enum.TryParse<CallType>((string?)c.Element("CallType"), out var callType)
                        ? callType
                        : throw new FormatException("Invalid CallType."),
            CallFullAddress: (string?)c.Element("CallFullAddress") ?? string.Empty,
            Latitude: (double?)c.Element("Latitude") ?? throw new FormatException("Invalid Latitude."),
            Longitude: (double?)c.Element("Longitude") ?? throw new FormatException("Invalid Longitude."),
            OpeningTime: c.ToDateTimeNullable("OpeningTime")
                         ?? throw new FormatException("Invalid OpeningTime."),
            CallFinishMaximumTime: c.ToDateTimeNullable("CallFinishMaximumTime"),
            VerbalDescription: (string?)c.Element("VerbalDescription")
        );
    }


    /// <summary>
    /// Creates a new call, assigns it a new ID, and saves it to XML.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        XElement callsRootElem = XMLTools.LoadListFromXMLElement(Config.s_calls_xml);
        int id = Config.NextCallId;
        Call call = item with { Id = id };
        callsRootElem.Add(createCallElement(call));
        XMLTools.SaveListToXMLElement(callsRootElem, Config.s_calls_xml);

    }
    /// <summary>
    /// Deletes a call by ID. Throws an exception if the call doesn't exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {

        XElement callsRootElem = XMLTools.LoadListFromXMLElement(Config.s_calls_xml);
        XElement? callElem = callsRootElem.Elements("Call").FirstOrDefault(call => (int?)call.Element("Id") == id);
        if (callElem != null)
        {
            callElem.Remove();
            XMLTools.SaveListToXMLElement(callsRootElem, Config.s_calls_xml);
        }         
        else
        {
            throw new DalDoesNotExistException($"Assignment with ID={id} DoesNotExist");
        }
    }

    /// <summary>
    /// Deletes all calls by removing all elements from the XML.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
   
        {
        XElement callsRootElem = XMLTools.LoadListFromXMLElement(Config.s_calls_xml);
            callsRootElem.RemoveAll();
            XMLTools.SaveListToXMLElement(callsRootElem, Config.s_calls_xml);
        }


    /// <summary>
    /// Reads a call by ID. Returns null if the call doesn't exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {

        XElement? callElem =
    XMLTools.LoadListFromXMLElement(Config.s_calls_xml).Elements().FirstOrDefault(call => (int?)call.Element("Id") == id);
        return callElem is null ? null : getCall(callElem);
    }
    /// <summary>
    /// Reads a call using a custom filter. Returns null if no match is found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_calls_xml).Elements().
            Select(s => getCall(s)).FirstOrDefault(filter); throw new NotImplementedException();
    }


    /// <summary>
    /// Reads all calls, optionally applying a filter.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
    {
        var calls = XMLTools.LoadListFromXMLElement(Config.s_calls_xml)
                            .Elements()
                            .Select(getCall); // ממיר כל XElement לאובייקט מסוג Call

        return filter == null ? calls : calls.Where(filter); // מפעיל את הפילטר על האובייקטים שהומרו
    }


    /// <summary>
    /// Updates an existing call by ID. Throws an exception if the call doesn't exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        XElement callsRootElem = XMLTools.LoadListFromXMLElement(Config.s_calls_xml);

        (callsRootElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == item.Id)
        ?? throw new DO.DalDoesNotExistException($"calls with ID={item.Id} does Not exist"))
                .Remove();

        callsRootElem.Add(createCallElement(item));

        XMLTools.SaveListToXMLElement(callsRootElem, Config.s_calls_xml);
    }
    /// <summary>
    /// Creates an XElement for the given call.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public XElement createCallElement(Call item)
    {
        XElement newCallElem = new XElement("Call",
    new XElement("Id", item.Id),
    new XElement("CallType", item.CallType.ToString()),
    new XElement("CallFullAddress", item.CallFullAddress),
    new XElement("Latitude", item.Latitude),
    new XElement("Longitude", item.Longitude),
    new XElement("OpeningTime", item.OpeningTime),
    new XElement("CallFinishMaximumTime", item.CallFinishMaximumTime),
    new XElement("VerbalDescription", item.VerbalDescription)
);

        return newCallElem;
    }

}
