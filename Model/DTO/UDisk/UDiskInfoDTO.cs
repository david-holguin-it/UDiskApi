namespace UDiskApi.Model.DTO.UDisk
{
    public class UDiskInfoDTO
    {
        /// <summary>
        /// PlantArea
        /// </summary>
        public string? PlantArea { get; set; }

        /// <summary>
        /// U disk hardware ID
        /// </summary>
        public string? UdiskSerialNo { get; set; }

        /// <summary>
        /// U disk type
        /// </summary>
        public string? Utype { get; set; }

        /// <summary>
        /// U disk tag
        /// </summary>
        public string UTag { get; set; }

        /// <summary>
        /// Registration PC
        /// </summary>
        public string? CreateMachine { get; set; }
    }
}
