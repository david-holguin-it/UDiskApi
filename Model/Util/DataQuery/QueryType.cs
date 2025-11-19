namespace UDiskApi.Model.DTO.Util.DataQuery
{
    /// <summary>
    /// 查询类型属性实体类，包含所有查询类型的相关定义
    /// </summary>
    public class QueryType
    {
        /// <summary>
        /// 查询方法类型
        /// </summary>
        public enum QueryMothodType
        {
            /// <summary>
            /// 等于
            /// </summary>
            Equal = 0,
            /// <summary>
            /// 不等于
            /// </summary>
            NotEqual = 1,
            /// <summary>
            /// 开始匹配
            /// </summary>
            StartWith = 2,
            /// <summary>
            /// 结束匹配
            /// </summary>
            EndWith = 3,
            /// <summary>
            /// 字符匹配
            /// </summary>
            Contains = 4,
            /// <summary>
            /// 区间
            /// </summary>
            Between = 5,
            /// <summary>
            /// 包含
            /// </summary>
            In = 6,
            /// <summary>
            /// 不包含
            /// </summary>
            NotIn = 7,
            /// <summary>
            /// 大于
            /// </summary>
            GreaterThan = 8,
            /// <summary>
            /// 小于
            /// </summary>
            LessThan = 9,
            /// <summary>
            /// 大于等于
            /// </summary>
            GreaterThanAndEqual = 10,
            /// <summary>
            /// 小于等于
            /// </summary>
            LessThanAndEqual = 11,
            /// <summary>
            /// 为null
            /// </summary>
            IsNull = 12,
            /// <summary>
            /// 不为null
            /// </summary>
            IsNotNull = 13,
        }

        /// <summary>
        /// 查询逻辑类型
        /// </summary>
        public enum QueryLogicalType
        {
            /// <summary>
            /// and 逻辑连接
            /// </summary>
            And = 0,
            /// <summary>
            /// or 逻辑连接
            /// </summary>
            Or = 1,
        }

        /// <summary>
        /// 连接查询类型
        /// </summary>
        public enum QueryJoinType
        {
            /// <summary>
            /// 左连接查询
            /// </summary>
            LeftJoin = 0,
            /// <summary>
            /// 右连接查询
            /// </summary>
            RightJoin = 1,
            /// <summary>
            /// 内联查询
            /// </summary>
            InnerJoin = 2,
        }
    }
}
