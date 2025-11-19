using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UDiskApi.Model.DTO;
using UDiskApi.Model.DTO.Util.DataQuery;
using UDiskApi.Model.Entity;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.SharedService.Implementation
{
    /// <summary>
    /// 系统日志服务
    /// </summary>
    public class SystemLogService : ISystemLogService
    {
        private readonly UDiskManageContext _dbContext;
        private readonly IMapper _mapper;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public SystemLogService(UDiskManageContext context, IMapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }
        /// <summary>
        /// 新增日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public Result Create(SystemLog log)
        {
            _dbContext.SystemLogs.Add(log);
            _dbContext.SaveChanges();
            return Result.Ok();
        }
        /// <summary>
        /// 新增日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public async Task<Result> CreateAsync(SystemLog log)
        {
            await _dbContext.SystemLogs.AddAsync(log);
            await _dbContext.SaveChangesAsync();
            return Result.Ok();
        }
        private IQueryable<SystemLog> GetListQueryable(SystemLogQuery query)
        {
            var dataQuery = _dbContext.SystemLogs.Where(m => true).GeneratePageinationQueryExpress(query);
            return dataQuery;
        }
        public Result GetSystemLogPageList(SystemLogQuery query)
        {
            var queryable = GetListQueryable(query);
            if (query.ErrorMessage == true)
            {
                queryable = queryable.Where(x => !string.IsNullOrEmpty(x.Message));
            }
            var count = queryable.Count();
            var data = queryable
                .Skip((query.PageNo - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => m)
                .ToList();
            var result = _mapper.Map<List<SystemLog>>(data);
            return new PageResult<SystemLog>()
            {
                PageNo = query.PageNo,
                PageSize = query.PageSize,
                Total = count,
                Data = result,
                Status = Result.STATUS_OK
            };
        }
    }
}
