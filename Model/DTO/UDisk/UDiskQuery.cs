using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.UDisk
{
    public class UDiskQuery: PageinationQueryModel
    {
        /// <summary>
        /// PlantArea
        /// </summary>
        [Query(GroupName = "PlantArea", MothodType = QueryType.QueryMothodType.Equal)]
        public string? PlantArea { get; set; }  
        /// <summary>
        /// 
        /// </summary>
        [Query(GroupName = "UdiskSerialNo", MothodType = QueryType.QueryMothodType.Equal)]
        public string? UdiskSerialNo { get; set; }
        /// <summary>
        /// Keeper
        /// </summary>
        [Query(GroupName = "KeepBadge", MothodType = QueryType.QueryMothodType.Equal)]
        public string? KeepBadge { get; set; }
        /// <summary>
        ///  
        /// </summary>

        [Query(GroupName = "KeepName", MothodType = QueryType.QueryMothodType.Contains)]
        public string? KeepName { get; set; }
        /// <summary>
        /// Status
        /// </summary>

        [Query(GroupName = "Status", MothodType = QueryType.QueryMothodType.Equal)]
        public string? Status { get; set; }
    }
}
