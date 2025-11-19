using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using StackExchange.Profiling.Internal;
using UDiskApi.Model.DTO.SystemDictionary;
using UDiskApi.Model.DTO.Util.DataQuery;
using UDiskApi.Model.Entity;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.SharedService.Implementation
{
    public class SystemDictionaryService : ISystemDictionaryService
    {
        private readonly UDiskManageContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public SystemDictionaryService(UDiskManageContext dbContext, IMapper mapper, IMemoryCache memoryCache,
            IHttpContextAccessor httpContextAccessor)
        //: base(httpContextAccessor, memoryCache)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _cache = memoryCache;
        }


        /// <summary>
        /// 获取字典详细数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public virtual Result<SystemDictionaryManage> GetDict(DictQuery query)
        {
            var dict = GetListByChached(new SystemDictionaryQuery
            {
                RootCode = ""
            }, false).FirstOrDefault(m => m.Code == query.Code);
            return Result.Ok(dict);
        }

        /// <summary>
        /// 获取字典对应子节点数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public virtual Result<List<SystemDictionaryManage>> GetDictList(SystemDictionaryQuery query)
        {
            var list = GetListByChached(query, false)
                .Where(m => (query.RootCode.IsNullOrWhiteSpace() ? true : m.Code?.Length > query.RootCode?.Length))
                .Where(m => (query.Extend == null || query.Extend.Any() == false
                ? true : m.Extend.Split(',').Contains(query.Extend)))
                .OrderBy(m => m.Sq).ToList();
            return Result.Ok(list);
        }

        /// <summary>
        /// 获取字典对应子节点数据并组装为Tree结构
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result<List<SystemDictionaryManageTree>> GetDictTree(SystemDictionaryQuery query)
        {
            var list = GetListByChached(query, false)
               .Where(m => (query.RootCode.IsNullOrWhiteSpace() ? true : m.Code?.Length > query.RootCode?.Length))
               .Where(m => (query.Extend == null || query.Extend.Any() == false
               ? true : m.Extend.Split(',').Contains(query.Extend)))
               .Select(m => _mapper.Map<SystemDictionaryManageTree>(m)).ToList();
            List<SystemDictionaryManageTree> result = new List<SystemDictionaryManageTree>();
            if (list != null && list.Any())
            {
                result.AddRange(list.Where(m => m.Code.Length == query.RootCode?.Length + 3).
                    Select(m => _mapper.Map<SystemDictionaryManageTree>(m)).ToList());
                if (result != null && result.Any())
                {
                    foreach (var item in result)
                    {
                        item.Children = GenerateDictTree(item, list);
                    }
                }
            }
            return Result.Ok(result);
        }

        /// <summary>
        /// 生成字典树
        /// </summary>
        /// <param name="allData"></param>
        /// <returns></returns>
        private List<SystemDictionaryManageTree> GenerateDictTree(SystemDictionaryManageTree parent, List<SystemDictionaryManageTree> allData)
        {
            parent.Children = allData.Where(m => m.Code.StartsWith(parent.Code) && (m.Code.Length == parent.Code.Length + 3)).ToList();
            if (parent.Children != null && parent.Children.Any())
            {
                foreach (var citem in parent.Children)
                {
                    GenerateDictTree(citem, allData);
                }
            }
            return parent.Children;
        }

        /// <summary>
        /// 查询字典列表数据,这儿一般是给后端管理使用的方法，直接读库，其余情况一般优先读取缓存，数据热度较高
        /// </summary>
        ///<param name="query">查询实体</param>
        /// <returns></returns>
        public virtual PageResult<SystemDictionaryManage> GetPagedList(SystemDictionaryPagedQuery query)
        {
            var dataQuery = _dbContext.SystemDictionaries.Where(m => true).GeneratePageinationQueryExpress(query);
            var count = dataQuery.Count();
            var data = dataQuery
                .Skip((query.PageNo - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => m)
                .ToList();

            return new PageResult<SystemDictionaryManage>()
            {
                PageNo = query.PageNo,
                PageSize = query.PageSize,
                Total = count,
                Data = _mapper.Map<List<SystemDictionaryManage>>(data),
                Status = Result.STATUS_OK
            };
        }

        /// <summary>
        /// 从缓存中获取指定的字典及相关子节点的所有相关数据
        /// </summary>
        /// <param name="query"></param>
        /// <param name="IsReload">是否重新刷新，为真则从数据库直接获取</param>
        /// <returns></returns>
        private List<SystemDictionaryManage> GetListByChached(SystemDictionaryQuery query, bool IsReload = false)
        {
            var cacheKey = GetCacheKey(query.RootCode);
            if (IsReload)
            {
                _cache.Remove(cacheKey);
            }

            List<SystemDictionaryManage>? list = _cache.GetOrCreate(cacheKey, m =>
            {
                var queryable = _dbContext.SystemDictionaries.Where(m => true);
                var queryList = queryable.GeneratePageinationQueryExpress(query).ToList();
                var result = _mapper.Map<List<SystemDictionaryManage>>(queryList);
                m.SetAbsoluteExpiration(TimeSpan.FromMinutes(120)); // 设置缓存过期时间
                return result; // 模拟异步获取数据
            });

            return list;
        }

        /// <summary>
        /// 生成缓存键
        /// </summary>
        /// <param name="rootCode"></param>
        /// <returns></returns>
        private string GetCacheKey(string rootCode)
        {
            string? key = rootCode.IsNullOrWhiteSpace() ? "all" : rootCode;
            string cacheKey = $"SYSTEMDICT_{key}";
            return cacheKey;
        }

        /// <summary>
        ///  移除指定父节点下的字典缓存，不指定参数则移除默认的集合字典
        /// </summary>
        /// <param name="rootCode"></param>
        /// <returns></returns>
        public Result<bool> RemoveDictCache(string rootCode)
        {
            string cacheKey = GetCacheKey(rootCode);
            _cache.Remove(cacheKey);
            return Result.Ok(true);
        }
    }
}
