using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.SystemDictionary
{
    public class SystemDictionaryQuery : QueryModel
    {
        /// <summary>
        /// Query child nodes by parent node
        /// </summary>
        [Query(GroupName = "RootCode", ModelFieldName = "Code", MothodType = QueryType.QueryMothodType.StartWith)]
        public string? RootCode { get; set; }

        /// <summary>
        /// Query by code
        /// </summary>
        public string? Extend { get; set; }

        /// <summary>
        /// Is enabled; enabled by default
        /// </summary>
        [Query(GroupName = "IsEnabled", ModelFieldName = "IsEnabled", MothodType = QueryType.QueryMothodType.Equal)]
        public bool? IsEnabled { get; set; } = true;
    }
}
