namespace UDiskApi.Model.DTO.Util.DataQuery
{
    /// <summary>
    /// 分页查询实体
    /// </summary>
    public class PageinationQueryModel : QueryModel
    {
        /// <summary>
        /// 当前页，以1开始计算
        /// </summary>
        public int PageNo { get; set; }

        /// <summary>
        /// 每页总条数
        /// </summary>
        public int PageSize { get; set; }
    }
}
