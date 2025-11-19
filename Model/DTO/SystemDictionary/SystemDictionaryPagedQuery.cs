using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.SystemDictionary
{
    public class SystemDictionaryPagedQuery : PageinationQueryModel
    {
        /// <summary>
        /// Keyowrd
        /// </summary>
        [Query(GroupName = "keywords", ModelFieldName = "Code,Value", MothodType = QueryType.QueryMothodType.Contains)]
        public string? KeyWord { get; set; }

        /// <summary>
        /// Is Enabled
        /// </summary>
        [Query(GroupName = "IsEnabled", ModelFieldName = "IsEnabled", MothodType = QueryType.QueryMothodType.Equal)]
        public bool? IsEnabled { get; set; }
    }
}
