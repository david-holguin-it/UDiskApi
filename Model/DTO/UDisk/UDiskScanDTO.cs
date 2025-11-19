namespace UDiskApi.Model.DTO.UDisk
{
    public class UDiskScanDTO
    {
        /// <summary>
        /// PlantArea
        /// </summary>
        public string? PlantArea { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? UdiskSerialNo { get; set; }

        public DateTime? ScanSTime { get; set; }
        public DateTime? ScanEtime { get; set; }

        public string? ScanResult { get; set; }

        public string? ScanDetail { get; set; } 
        /// <summary>
        /// 
        /// </summary>
        public string? CreateMachine { get; set; }
    }
}
