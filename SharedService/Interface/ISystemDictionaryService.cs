using UDiskApi.Model.DTO.SystemDictionary;
using UDiskApi.Util;

namespace UDiskApi.SharedService.Interface
{
    public interface ISystemDictionaryService
    {
        /// <summary>
        /// 获取字典对应子节点数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Result<List<SystemDictionaryManage>> GetDictList(SystemDictionaryQuery query);

        /// <summary>
        /// 获取字典详细数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Result<SystemDictionaryManage> GetDict(DictQuery query);

        /// <summary>
        /// 查询字典列表数据
        /// </summary>
        ///<param name="query">查询实体</param>
        /// <returns></returns>
        PageResult<SystemDictionaryManage> GetPagedList(SystemDictionaryPagedQuery query);

        /// <summary>
        /// 移除指定父节点下的字典缓存，不指定参数则移除默认的集合字典
        /// </summary>
        /// <param name="rootCode"></param>
        /// <returns></returns>
        Result<bool> RemoveDictCache(string rootCode);

        /// <summary>
        /// 获取字典对应子节点数据并组装为Tree结构
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Result<List<SystemDictionaryManageTree>> GetDictTree(SystemDictionaryQuery query);
    }
}
