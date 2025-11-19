using UDiskApi.Model.DTO.UDisk;
using UDiskApi.Util;

namespace UDiskApi.Service.Interface
{
    /// <summary>
    /// U Disk management interface
    /// </summary>
    public interface IUDiskService
    {
        /// <summary>
        /// Get U Disk list with pagination
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskPageList(UDiskQuery query);
        /// <summary>
        /// Get U Disk information by UDiskSerialNo
        /// </summary>
        /// <param name="PlantArea"></param>
        /// <param name="uDiskSerialNo"></param>
        /// <returns></returns>
        public Result GetUDiskInfoByUDiskSerialNo(string PlantArea,string uDiskSerialNo);
        /// <summary>
        /// Register U Disk
        /// </summary>
        /// <param name="uDiskInfo"></param>
        /// <returns></returns>
        public Result RegisterUDiskInfo(UDiskInfoDTO uDiskInfo);

        /// <summary>
        /// U Disk outbound
        /// </summary>
        /// <param name="uDiskOutDTO"></param>
        /// <returns></returns>
        public Result UDiskOut(UDiskOutDTO uDiskOutDTO);

        /// <summary>
        /// U Disk return to warehouse
        /// </summary>
        /// <param name="uDiskReturnDTO"></param>
        /// <returns></returns>
        public Result UDiskReturn(UDiskReturnDTO uDiskReturnDTO);

        /// <summary>
        /// U Disk scan record
        /// </summary>
        /// <param name="uDiskScanDTO"></param>
        /// <returns></returns>
        public Result ScanUDiskRecord(UDiskScanDTO uDiskScanDTO);

        /// <summary>
        /// Query U Disk in/out records
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskOutRecord(UDiskInOutQuery query);

        /// <summary>
        /// Query U Disk scan records
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskScanRecord(UDiskScanQuery query);
        /// <summary>
        /// Get user information by emp no. 
        /// </summary>
        /// <param name="Badge"></param>
        /// <returns></returns>
        public Result GetUserInfo(string Badge);

        /// <summary>
        /// U Disk lost
        /// </summary>
        /// <param name="uDiskSerialNo"></param>
        /// <returns></returns>
        public Result DismissuDisk(string PlantArea,string uDiskSerialNo);

        public Result DeleteUDisk(string PlantArea, string uDiskSerialNo);
    }
}
