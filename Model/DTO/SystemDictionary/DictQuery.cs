using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.SystemDictionary
{
    public class DictQuery : QueryModel
    { 
        [Query(GroupName = "Code", ModelFieldName = "Code", MothodType = QueryType.QueryMothodType.Equal)]
        public string? Code { get; set; }
    }
}
