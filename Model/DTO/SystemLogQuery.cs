using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO
{
    public class SystemLogQuery : PageinationQueryModel
    {
        /// <summary>
        ///TraceId
        /// </summary>
        [Query(GroupName = "TraceId", ModelFieldName = "TraceId", MothodType = QueryType.QueryMothodType.Equal)]
        public string? TraceId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Query(GroupName = "Badge", ModelFieldName = "Badge", MothodType = QueryType.QueryMothodType.Equal)]
        public string? Badge { get; set; }
        /// <summary>
        ///  
        /// </summary>
        public bool? ErrorMessage { get; set; } = false;
    }
}
