using UDiskApi.Model.DTO.Util.DataQuery;

namespace UDiskApi.Model.DTO.UDisk
{
    public class UDiskScanQuery: PageinationQueryModel
    {
        [Query(GroupName = "PlantArea", MothodType = QueryType.QueryMothodType.Equal)]
        public string? PlantArea { get; set; } 
        [Query(GroupName = "UdiskSerialNo", MothodType = QueryType.QueryMothodType.Equal)]
        public string? UdiskSerialNo { get; set; } 
        [Query(GroupName = "ScanResult", MothodType = QueryType.QueryMothodType.Contains)]
        public string? ScanResult { get; set; }
    }
}
