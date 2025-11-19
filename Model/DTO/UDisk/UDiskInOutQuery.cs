using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.UDisk
{
    public class UDiskInOutQuery : PageinationQueryModel
    {
        /// <summary>
        ///
        /// </summary>
        [Query(GroupName = "PlantArea", MothodType = QueryType.QueryMothodType.Equal)]
        public string? PlantArea { get; set; }
        /// <summary>
        ///
        /// </summary>
        [Query(GroupName = "UdiskSerialNo", MothodType = QueryType.QueryMothodType.Equal)]
        public string? UdiskSerialNo { get; set; }
        /// <summary>
        /// Operateion Type
        /// </summary>

        [Query(GroupName = "OpType", MothodType = QueryType.QueryMothodType.Equal)]
        public string? OpType { get; set; }
    }
}
