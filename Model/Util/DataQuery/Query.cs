namespace UDiskApi.Model.DTO.Util.DataQuery
{ 
    /// <summary>
    /// 查询属性,注释部分后续再扩展，先用基础功能完成此项目并验证
    /// </summary>
    public class Query : System.Attribute
    {
        /// <summary>
        /// 组名称，默认为空字符串，所有条件在同一组,同一组内使用 or 连接，不同组用 and 连接
        /// </summary>
        public string GroupName { get; set; } = "";
        /// <summary>
        /// 对应的模型字段名称，不指定则和属性名相同
        /// </summary>
        public string? ModelFieldName { get; set; }
        /// <summary>
        /// 逻辑连接符，默认为 and 连接
        /// </summary>
        //public QueryType.QueryLogicalType logicalType = QueryType.QueryLogicalType.And;
        /// <summary>
        /// 查询方法，默认全等查询
        /// </summary>
        public QueryType.QueryMothodType MothodType { get; set; } = QueryType.QueryMothodType.Equal;
        /// <summary>
        /// 连接的实体名称
        /// </summary>
        //public string JoinModelName { get; set; } = "";
        /// <summary>
        /// 查询的连接类型
        /// </summary>
        //public QueryType.QueryJoinType? JoinType { get; set; } = null;
        /// <summary>
        /// 连接查询对应属性名称
        /// </summary>
        //public string JoinPropName { get; set; } = "";
    }
}
