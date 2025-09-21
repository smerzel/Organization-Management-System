using BO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL;

internal class CallTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.CallType> s_enums =
(Enum.GetValues(typeof(BO.CallType)) as IEnumerable<BO.CallType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class RoleCollection : IEnumerable
{
    static readonly IEnumerable<BO.Role> s_enums =
(Enum.GetValues(typeof(BO.Role)) as IEnumerable<BO.Role>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class DistanceTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.DistanceType> s_enums =
(Enum.GetValues(typeof(BO.DistanceType)) as IEnumerable<BO.DistanceType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class TypeOfTransportationCollection : IEnumerable
{
    static readonly IEnumerable<BO.TypeOfTransportation> s_enums =
(Enum.GetValues(typeof(BO.TypeOfTransportation)) as IEnumerable<BO.TypeOfTransportation>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class  StatusCollection : IEnumerable
{
    static readonly IEnumerable<BO.Status> s_enums =
(Enum.GetValues(typeof(BO.Status)) as IEnumerable<BO.Status>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class TypeOfCallHandlingCompletionCollection : IEnumerable
{
    static readonly IEnumerable<BO.TypeOfCallHandlingCompletion> s_enums =
(Enum.GetValues(typeof(BO.TypeOfCallHandlingCompletion)) as IEnumerable<BO.TypeOfCallHandlingCompletion>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class SortCallCollection : IEnumerable
{
    static readonly IEnumerable<BO.SortCall> s_enums =
        (Enum.GetValues(typeof(BO.SortCall)) as IEnumerable<BO.SortCall>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class SortCloseCallCollection : IEnumerable
{
    static readonly IEnumerable<BO.CloseCallSortingField> s_enums =
        (Enum.GetValues(typeof(BO.CloseCallSortingField)) as IEnumerable<BO.CloseCallSortingField>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class SortVolunteerCollection : IEnumerable
{
    static readonly IEnumerable<BO.SortVolunteer> s_enums =
        (Enum.GetValues(typeof(BO.SortVolunteer)) as IEnumerable<BO.SortVolunteer>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}