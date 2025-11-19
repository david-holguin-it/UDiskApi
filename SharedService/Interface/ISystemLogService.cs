using UDiskApi.Model.DTO;
using UDiskApi.Model.Entity;
using UDiskApi.Util;

namespace UDiskApi.SharedService.Interface
{
    /// <summary>
    ///  
    /// </summary>
    public interface ISystemLogService
    {
        /// <summary>
        /// 新增日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public Result Create(SystemLog log);

        /// <summary>
        /// 新增日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        Task<Result> CreateAsync(SystemLog log);
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Result GetSystemLogPageList(SystemLogQuery query);
    }
}
