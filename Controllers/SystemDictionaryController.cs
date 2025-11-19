using Microsoft.AspNetCore.Mvc;
using StackExchange.Profiling.Internal;
using UDiskApi.Model.DTO.SystemDictionary;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemDictionaryController : ControllerBase
    {
        private readonly ISystemDictionaryService _systemDictionaryService;

        public SystemDictionaryController(ISystemDictionaryService systemDictionaryService)
        {
            _systemDictionaryService = systemDictionaryService;
        }

        [Route("[action]")]
        [HttpPost]
        public PageResult<SystemDictionaryManage> GetPagedList([FromBody] SystemDictionaryPagedQuery query)
        {
            return _systemDictionaryService.GetPagedList(query);
        }

        [Route("[action]")]
        [HttpGet]
        public Result<List<SystemDictionaryManage>> GetDictList([FromQuery] SystemDictionaryQuery query)
        {
            return _systemDictionaryService.GetDictList(query);
        }

        [Route("[action]")]
        [HttpGet]
        public Result<SystemDictionaryManage> GetDict([FromQuery] DictQuery query)
        {
            return _systemDictionaryService.GetDict(query);
        }

        [Route("[action]")]
        [HttpGet]
        public Result<List<SystemDictionaryManageTree>> GetDictTree([FromQuery] SystemDictionaryQuery query)
        {
            return _systemDictionaryService.GetDictTree(query);
        }

        [Route("[action]")]
        [HttpGet]
        public Result<bool> RemoveDictCache(string rootKey = "")
        { 
            if (rootKey.IsNullOrWhiteSpace() == false)
            {
                _systemDictionaryService.RemoveDictCache("");
            }
            return _systemDictionaryService.RemoveDictCache(rootKey);
        }
    }
}
