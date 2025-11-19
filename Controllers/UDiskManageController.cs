using Microsoft.AspNetCore.Mvc;
using UDiskApi.Model.DTO.UDisk;
using UDiskApi.Service.Interface;
using UDiskApi.Util;

namespace UDiskApi.Controllers
{
    /// <summary>
    ///  U Disk Management
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UDiskManageController : ControllerBase
    {
        private readonly IUDiskService _udiskService; 
        public UDiskManageController(IUDiskService udiskService)
        {
            _udiskService = udiskService;
        }

        /// <summary>
        /// Get U Disk list with pagination
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result GetUDiskPageList([FromBody] UDiskQuery query)
        {
            return _udiskService.GetUDiskPageList(query);
        }
        /// <summary>
        /// Get U Disk information by UDiskSerialNo
        /// </summary>
        /// <param name="uDiskSerialNo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result GetUDiskInfoByUDiskSerialNo(string PlantArea,string uDiskSerialNo)
        {
            return _udiskService.GetUDiskInfoByUDiskSerialNo(PlantArea,uDiskSerialNo);
        }
        /// <summary>
        /// Register U Disk
        /// </summary>
        /// <param name="uDiskInfo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result RegisterUDiskInfo([FromBody] UDiskInfoDTO uDiskInfo)
        {
            return _udiskService.RegisterUDiskInfo(uDiskInfo);
        }
        /// <summary>
        /// U Disk Outbound
        /// </summary>
        /// <param name="uDiskOutDTO"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result UDiskOut([FromBody] UDiskOutDTO uDiskOutDTO)
        {
            return _udiskService.UDiskOut(uDiskOutDTO);
        }
        /// <summary>
        /// U Disk Return to Warehouse
        /// </summary>
        /// <param name="uDiskReturnDTO"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result UDiskReturn([FromBody] UDiskReturnDTO uDiskReturnDTO)
        {
            return _udiskService.UDiskReturn(uDiskReturnDTO);
        }
        /// <summary>
        /// U Disk Scan Record
        /// </summary>
        /// <param name="uDiskScanDTO"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result ScanUDiskRecord([FromBody] UDiskScanDTO uDiskScanDTO)
        {
            return _udiskService.ScanUDiskRecord(uDiskScanDTO);
        }
        /// <summary>
        /// Query U Disk In/Out Records
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result GetUDiskOutRecord([FromBody] UDiskInOutQuery query)
        {
            return _udiskService.GetUDiskOutRecord(query);
        }
        /// <summary>
        ///   Query U Disk Scan Records
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result GetUDiskScanRecord([FromBody] UDiskScanQuery query)
        {
            return _udiskService.GetUDiskScanRecord(query);
        }
        /// <summary>
        /// Get user information by badge number
        /// </summary>
        /// <param name="Badge"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result GetUserInfo(string Badge)
        {
            return _udiskService.GetUserInfo(Badge);
        }

        /// <summary>
        /// U Disk Scan Record
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result UDiskScanRecord([FromBody] UDiskScanDTO query)
        {
            return _udiskService.ScanUDiskRecord(query);
        }

        /// <summary>
        /// U Disk Scan Record
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public Result DeleteUDisk([FromBody] UDiskScanDTO query)
        {
            return _udiskService.DeleteUDisk(query.PlantArea, query.UdiskSerialNo);
        }
    }
}
