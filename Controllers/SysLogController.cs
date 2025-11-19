using Microsoft.AspNetCore.Mvc;
using UDiskApi.Model.DTO;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.Controllers
{
    /// <summary>
    /// Log Management
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class SysLogController : ControllerBase
    {
        private readonly ISystemLogService _systemLogService;
        public SysLogController(ISystemLogService systemLogService)
        {
            _systemLogService = systemLogService;
        }

        [Route("[action]")]
        [HttpPost]
        public Result GetSystemLogPageList([FromBody] SystemLogQuery query)
        {
            return _systemLogService.GetSystemLogPageList(query);
        }

    }
}
