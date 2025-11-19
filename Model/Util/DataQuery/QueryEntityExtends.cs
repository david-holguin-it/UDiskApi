using System.Linq.Expressions;
using System.Reflection;

namespace UDiskApi.Model.DTO.Util.DataQuery
{
    public static class QueryEntityExtends
    {
        /// <summary>
        /// 查询通用实体
        /// </summary>
        public class QueryUtil : Query
        {
            /// <summary>
            /// 当前属性对应值
            /// </summary>
            public string? Value { get; set; }
        }

        /// <summary>
        /// GetStringOperator
        /// </summary>
        /// <param name="strOperator"></param>
        /// <returns></returns>
        public static string GetStringOperator(QueryType.QueryMothodType type)
        {
            switch (type)
            {
                case QueryType.QueryMothodType.StartWith:
                    return "StartsWith";

                case QueryType.QueryMothodType.EndWith:
                    return "EndsWith";

                case QueryType.QueryMothodType.Contains:
                default:
                    return "Contains";
            }
        }

        public static string GetPropertieValue<T>(this PropertyInfo property, T t)
        {
            List<string> result = new List<string>();
            Type type = t.GetType();
            //数组类型，以英文逗号分隔
            if (property.PropertyType.IsArray)
            {
                var resultArray = (System.Collections.IEnumerable)property.GetValue(t, null);
                if (resultArray != null)
                {
                    foreach (var item in resultArray)
                    {
                        if (property.PropertyType.FullName.Contains("System.DateTime"))
                        {
                            result.Add(((DateTime)item).ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                        else
                        {
                            result.Add(item.ToString());
                        }
                    }
                }
            }
            else
            {
                var value = property.GetValue(t, null);
                if (value != null)
                {
                    if (property.PropertyType.FullName.Contains("System.DateTime"))
                    {
                        result.Add(((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    else
                    {
                        result.Add(value.ToString());
                    }
                }
            }
            return result.Any() ? string.Join(",", result) : null;
        }

        /// <summary>
        /// 根据查询定义的特性，生成条件组
        /// </summary>
        /// <param name="queryAttr"></param>
        /// <returns></returns>
        public static List<QueryUtil> GeneratePageinationQuery(Query queryAttr, string proName, string value)
        {
            List<QueryUtil> listQuery = new List<QueryUtil>();
            if (queryAttr != null)
            {
                var fieldName = String.IsNullOrWhiteSpace(queryAttr.ModelFieldName) ? proName : queryAttr.ModelFieldName;
                var fieldNames = fieldName.Split(',');
                foreach (var field in fieldNames)
                {
                    //根据特性定义值，组建表达式树
                    listQuery.Add(new QueryUtil
                    {
                        GroupName = string.IsNullOrWhiteSpace(queryAttr.GroupName) ? proName : queryAttr.GroupName,
                        //链接查询目前还有点问题，对应属性和逻辑先注释，有时间再来完善
                        //JoinModelName = queryAttr.JoinModelName,
                        //JoinPropName = queryAttr.JoinPropName,
                        //JoinType = queryAttr.JoinType,
                        //logicalType = queryAttr.logicalType,
                        ModelFieldName = field,
                        MothodType = queryAttr.MothodType,
                        Value = value
                    });
                }
            }

            return listQuery;
        }

        /// <summary>
        /// 根据实体和相应参数，生成对应的linq表达式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queryModel"></param>
        /// <returns></returns>
        public static IQueryable<T> GeneratePageinationQueryExpress<T, Q>(this IQueryable<T> queryable, Q queryModel) where T : class
            where Q : QueryModel
        {
            //构建初始逻辑判断项，处理排序字段，查询条件
            string[] _order = queryModel.OrderParameter == null ?
                ["Id,desc"] :
                [$"{queryModel.OrderParameter.OrderName},{(queryModel.OrderParameter.IsAsc ? "asc" : "desc")}"];
            MethodCallExpression resultExp = null;
            List<QueryUtil> conditionItems = new List<QueryUtil>();

            //针对现有规则进行queryModel反射取条件，进行表达式树的构建
            PropertyInfo[] properties = queryModel.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo item in properties)
            {
                object[] objAttrs = item.GetCustomAttributes(typeof(Query), true);
                if (objAttrs.Length > 0)
                {
                    Query queryAttr = objAttrs[0] as Query;
                    if (queryAttr != null)
                    {
                        var value = GetPropertieValue(item, queryModel);
                        var listQuery = GeneratePageinationQuery(queryAttr, item.Name, value);
                        conditionItems.AddRange(listQuery);
                    }
                }
            }

            Expression finalExpression = Expression.Constant(true); //完整表达式，组之间是 And，初始化为 True。
            Expression groupExpression = Expression.Constant(false); //分组表达式，组内是 Or，初始化为 False。
            Expression itemExpression; //条件项
            var parameterExpression = Expression.Parameter(typeof(T), "c"); //c=>

            var groups = conditionItems.GroupBy(g => g.GroupName); //分组
            foreach (var group in groups) //遍历组
            {
                groupExpression = null;// 
                foreach (var item in group) //遍历组内的项
                {
                    var value = item.Value;

                    #region 如果是可空类型，加上c.Field.HasValue==True

                    Expression nullableExp = null;
                    var property = typeof(T).GetProperty(item.ModelFieldName);
                    if (property != null)
                    {
                        //如果是可空类型，加上c.Field.HasValue==True
                        if (property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            Expression left = Expression.Property(parameterExpression, property);
                            //TODO:如果是可空类型
                            var left1 = Expression.Property(left, "HasValue");
                            var right1 = Expression.Constant(true);
                            nullableExp = Expression.Equal(left1, right1);
                        }
                    }

                    itemExpression = null;

                    #endregion 如果是可空类型，加上c.Field.HasValue==True

                    switch (item.MothodType)
                    {
                        case QueryType.QueryMothodType.Equal:
                            if (value != null)
                            {
                                itemExpression = CreateEqualExpression<T>(parameterExpression, item.ModelFieldName, value); // =
                            }
                            break;

                        case QueryType.QueryMothodType.GreaterThan:
                            if (value != null)
                            {
                                itemExpression = CreateGreaterThanExpression<T>(parameterExpression, item.ModelFieldName, value);//>
                            }
                            break;

                        case QueryType.QueryMothodType.GreaterThanAndEqual:
                            if (value != null)
                            {
                                itemExpression = CreateGreaterThanOrEqualExpression<T>(parameterExpression, item.ModelFieldName,
                                value); // >=
                            }
                            break;

                        case QueryType.QueryMothodType.In:
                            if (value != null)
                            {
                                itemExpression = CreateInExpression<T>(parameterExpression, item.ModelFieldName,
                                value.Split(',')); // In
                            }
                            break;

                        case QueryType.QueryMothodType.NotIn:
                            if (value != null)
                            {
                                itemExpression = CreateNotInExpression<T>(parameterExpression, item.ModelFieldName,
                                value.Split(',')); // NotIn
                            }
                            break;

                        case QueryType.QueryMothodType.LessThan:
                            if (value != null)
                            {
                                itemExpression = CreateLessThanExpression<T>(parameterExpression, item.ModelFieldName, value); // <
                            }
                            break;

                        case QueryType.QueryMothodType.LessThanAndEqual:
                            if (value != null)
                            {
                                itemExpression = CreateLessThanOrEqualThanExpression<T>(parameterExpression, item.ModelFieldName,
                                value); //<=
                            }
                            break;

                        case QueryType.QueryMothodType.Contains:
                            if (value != null)
                            {
                                itemExpression = CreateLikeExpression<T>(parameterExpression, item.ModelFieldName,
                                value.Split(',')); // Like
                            }
                            break;

                        case QueryType.QueryMothodType.StartWith:
                            if (value != null)
                            {
                                itemExpression = CreateStartsWithExpression<T>(parameterExpression, item.ModelFieldName,
                                value.Split(',')); // StartsWith
                            }
                            break;

                        case QueryType.QueryMothodType.EndWith:
                            if (value != null)
                            {
                                itemExpression = CreateEndsWithExpression<T>(parameterExpression, item.ModelFieldName,
                                value.Split(',')); // EndsWith
                            }
                            break;

                        case QueryType.QueryMothodType.NotEqual://not equal
                            if (value != null)
                            {
                                itemExpression = CreateNotEqualExpression<T>(parameterExpression, item.ModelFieldName, value);
                            }
                            break;

                        case QueryType.QueryMothodType.Between://between
                            if (value != null)
                            {
                                itemExpression = CreateBetweenExpression<T>(parameterExpression, item.ModelFieldName, value.Split(','));
                            }
                            break;

                        case QueryType.QueryMothodType.IsNull://is null
                            itemExpression = CreateIsNullExpression<T>(parameterExpression, item.ModelFieldName);
                            break;

                        case QueryType.QueryMothodType.IsNotNull://is not null
                            itemExpression = CreateIsNotNullExpression<T>(parameterExpression, item.ModelFieldName);
                            break;

                        default:
                            throw new ArgumentException($"{item.MothodType} is invalid ！");
                    }
                    if (itemExpression != null)
                    {
                        groupExpression = groupExpression == null ? itemExpression : Expression.Or(itemExpression, groupExpression); //组内 Or 拼接
                    }
                }
                if (groupExpression != null)
                    finalExpression = Expression.And(groupExpression, finalExpression); //组间 And 拼接
            }

            var lambda = Expression.Lambda<Func<T, bool>>(finalExpression, parameterExpression);
            queryable = queryable.Where(lambda);

            foreach (string item in _order)
            {
                string[] _orderArry = item.Split(',');
                string _orderField = _orderArry[0];
                bool isAsc = false;
                if (_orderArry.Length == 2)
                {
                    isAsc = _orderArry[1].ToUpper() == "ASC" ? true : false;
                }
                var parameter = Expression.Parameter(typeof(T), "t");
                var property = typeof(T).GetProperty(_orderField);
                var propertyAccess = Expression.MakeMemberAccess(parameter, property);
                var orderByExp = Expression.Lambda(propertyAccess, parameter);
                resultExp = Expression.Call(typeof(Queryable), isAsc ? "OrderBy" : "OrderByDescending", new Type[] { typeof(T), property.PropertyType },
                    queryable.Expression, Expression.Quote(orderByExp));
            }
            queryable = queryable.Provider.CreateQuery<T>(resultExp);
            return queryable;
        }

        /// <summary>
        /// Equal
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateEqualExpression<T>(ParameterExpression param, string fieldName, string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            Expression right;
            Expression filter;
            var value = ConvertValueType<T>(text, fieldName);
            if (value is DateTime) //时间类型
            {
                var dt = (DateTime)value;
                if (dt.Hour == 0 && dt.Minute == 0 && dt.Second == 0) //无时间，修正天数加一天
                {
                    var minfilter = CreateGreaterThanOrEqualExpression<T>(param, fieldName, text); // >= 开始时间

                    value = dt.AddDays(1);
                    right = Expression.Constant(value);
                    filter = Expression.LessThan(left, right);

                    return Expression.And(minfilter, filter); //组内 And 拼接;
                }
            }

            right = Expression.Constant(value);
            filter = Expression.Equal(left, right);

            return filter;
        }

        /// <summary>
        /// GreaterThan
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateGreaterThanExpression<T>(ParameterExpression param, string fieldName, string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            var value = ConvertValueType<T>(text, fieldName);
            Expression right = Expression.Constant(value);
            Expression filter = Expression.GreaterThan(left, right);

            return filter;
        }

        /// <summary>
        /// GreaterThanOrEqual
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateGreaterThanOrEqualExpression<T>(ParameterExpression param, string fieldName,
            string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);

            var value = ConvertValueType<T>(text, fieldName);
            Expression right = Expression.Constant(value);
            Expression filter = Expression.GreaterThanOrEqual(left, right);

            return filter;
        }

        /// <summary>
        /// LessThan
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateLessThanExpression<T>(ParameterExpression param, string fieldName, string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            var value = ConvertValueType<T>(text, fieldName);
            Expression right = Expression.Constant(value);
            Expression filter = Expression.LessThan(left, right);

            return filter;
        }

        /// <summary>
        /// LessThanOrEqual
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateLessThanOrEqualThanExpression<T>(ParameterExpression param, string fieldName,
            string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            Expression right;
            Expression filter;

            var value = ConvertValueType<T>(text, fieldName);
            if (value is DateTime) //时间类型
            {
                var dt = (DateTime)value;
                if (dt.Hour == 0 && dt.Minute == 0 && dt.Second == 0) //无时间，修正天数加一天
                {
                    value = dt.AddDays(1);
                    right = Expression.Constant(value);
                    filter = Expression.LessThan(left, right);

                    return filter;
                }
            }
            right = Expression.Constant(value);
            filter = Expression.LessThanOrEqual(left, right);

            return filter;
        }

        /// <summary>
        /// NotEqual
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Expression CreateNotEqualExpression<T>(ParameterExpression param, string fieldName, string text)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            var value = ConvertValueType<T>(text, fieldName);
            Expression right = Expression.Constant(value);
            Expression filter = Expression.NotEqual(left, right);

            return filter;
        }

        /// <summary>
        /// Between
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateBetweenExpression<T>(ParameterExpression param, string fieldName, string[] options)
        {
            if (options.Length != 2)
            {
                throw new ArgumentException("Between param length error !");
            }
            var left = CreateExpressionLeft<T>(param, fieldName);
            var leftValue = ConvertValueType<T>(options[0], fieldName);
            var rightValue = ConvertValueType<T>(options[1], fieldName);
            Expression rightBetween = Expression.Constant(leftValue);
            Expression rightAnd = Expression.Constant(rightValue);
            Expression filterBetween = Expression.GreaterThanOrEqual(left, rightBetween);
            Expression filterAnd = Expression.LessThanOrEqual(left, rightAnd);
            Expression filter = Expression.And(filterBetween, filterAnd);
            return filter;
        }

        /// <summary>
        /// IsNull
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static Expression CreateIsNullExpression<T>(ParameterExpression param, string fieldName)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            Expression right = Expression.Constant(null);
            Expression filter = Expression.Equal(left, right);

            return filter;
        }

        /// <summary>
        /// IsNotNull
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static Expression CreateIsNotNullExpression<T>(ParameterExpression param, string fieldName)
        {
            var left = CreateExpressionLeft<T>(param, fieldName);
            Expression right = Expression.Constant(null);
            Expression filter = Expression.NotEqual(left, right);

            return filter;
        }

        /// <summary>
        /// 创建 Left Expression 即是： c.Field 或者是 c.Property.Field
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static Expression CreateExpressionLeft<T>(ParameterExpression param, string fieldName)
        {
            var fields = fieldName.Split('.');
            var propertyInfo = typeof(T).GetProperty(fields[0]);
            Expression left = Expression.Property(param, propertyInfo);

            if (fields.Length > 1 && fields[1] != "Value")
                left = CreateNullableTypeExpression(left, propertyInfo);

            for (var i = 1; i < fields.Length; i++)
            {
                propertyInfo = propertyInfo.PropertyType.GetProperty(fields[i]);
                left = Expression.Property(left, propertyInfo);

                if (i < fields.Length - 1 && fields[i + 1] != "Value")
                    left = CreateNullableTypeExpression(left, propertyInfo);
            }

            left = CreateNullableTypeExpression(left, propertyInfo);

            return left;
        }

        /// <summary>
        /// 创建 System.Nullable 类型的取值表达式(System.Nullable.Value)。
        /// </summary>
        /// <param name="left"></param>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static Expression CreateNullableTypeExpression(Expression left, PropertyInfo propertyInfo)
        {
            var propertyType = propertyInfo.PropertyType; //取属性类型
            var isNullable = 0 == propertyType.FullName.IndexOf("System.Nullable");
            if (isNullable)
            {
                left = Expression.Property(left, "Value");
            }

            return left;
        }

        /// <summary>
        /// Like
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateLikeExpression<T>(ParameterExpression param, string fieldName, string[] options)
        {
            return CreateInExpression<T>(param, fieldName, options);
        }

        /// <summary>
        /// In
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateInExpression<T>(ParameterExpression param, string fieldName, string[] options)
        {
            return CreateStringOperatorExpression<T>(param, QueryType.QueryMothodType.Contains, fieldName, options);
        }

        /// <summary>
        /// NotIn
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateNotInExpression<T>(ParameterExpression param, string fieldName, string[] options)
        {
            return CreateStringOperatorExpression<T>(param, QueryType.QueryMothodType.NotIn, fieldName, options);
        }

        /// <summary>
        /// 确定此字符串实例的开始是否与指定的字符串匹配。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateStartsWithExpression<T>(ParameterExpression param, string fieldName,
            string[] options)
        {
            return CreateStringOperatorExpression<T>(param, QueryType.QueryMothodType.StartWith, fieldName, options);
        }

        /// <summary>
        /// 确定此字符串实例的结尾是否与指定的字符串匹配。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateEndsWithExpression<T>(ParameterExpression param, string fieldName,
            string[] options)
        {
            return CreateStringOperatorExpression<T>(param, QueryType.QueryMothodType.EndWith, fieldName, options);
        }

        /// <summary>
        /// 构建字符串查询操作
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="strOperator"></param>
        /// <param name="fieldName"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static Expression CreateStringOperatorExpression<T>(ParameterExpression param, QueryType.QueryMothodType strOperator,
            string fieldName, string[] options)
        {
            var type = GetPropertyType<T>(fieldName);
            Expression expression = Expression.Constant(false); //Or 拼接，初始化为 false
            foreach (var optionName in options)
            {
                Expression right = null;
                if (strOperator == QueryType.QueryMothodType.NotIn)
                {
                    right = CreateNotEqualExpression<T>(param, fieldName, optionName);
                }
                else
                {
                    if (type.FullName == "System.String") //字符串类型
                    {
                        right = Expression.Call
                            (
                                CreateExpressionLeft<T>(param, fieldName),
                                typeof(string).GetMethod(GetStringOperator(strOperator), new[] { typeof(string) }),
                                // 反射使用Contains()，StartsWith()，EndsWith() 方法
                                Expression.Constant(optionName)
                            );
                    }
                    else //非字符串类型
                    {
                        right = CreateEqualExpression<T>(param, fieldName, optionName);
                    }
                }
                expression = Expression.Or(right, expression);
            }
            return expression;
        }

        /// <summary>
        /// 创建左侧表达式
        /// </summary>
        /// <param name="param"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static Expression CreateExpressionLeft(ParameterExpression param, string fieldName)
        {
            var fields = fieldName.Split('.');
            Expression left = Expression.Property(param, fields[0]);
            for (var i = 1; i < fields.Length; i++)
                left = Expression.Property(left, fields[i]);

            return left;
        }

        /// <summary>
        /// 转换到指定对象属性的类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static object ConvertValueType<T>(string text, string fieldName)
        {
            if (text == "ValueIsNull") return null;
            var type = GetPropertyType<T>(fieldName);
            return ConvertValueType(text, type);
        }

        /// <summary>
        /// 转换值类型
        /// </summary>
        /// <param name="text"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public static object ConvertValueType(string text, Type targetType)
        {
            if (false == targetType.IsGenericType) //非泛型
            {
                return Convert.ChangeType(text, targetType);
            }
            var genericTypeDefinition = targetType.GetGenericTypeDefinition();
            if (genericTypeDefinition == typeof(Nullable<>))
            {
                return Convert.ChangeType(text, Nullable.GetUnderlyingType(targetType));
            }
            return null;
        }

        /// <summary>
        /// 取属性类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static Type GetPropertyType<T>(string fieldName)
        {
            var fields = fieldName.Split('.');
            var propertyInfo = typeof(T).GetProperty(fields[0]);
            var type = propertyInfo.PropertyType;

            if (0 == type.FullName.IndexOf("System.Nullable") && fields.Length > 1 && fields[1] != "Value")
            {
                propertyInfo = type.GetProperty("Value");
                type = propertyInfo.PropertyType;
            }

            for (var i = 1; i < fields.Length; i++)
            {
                propertyInfo = type.GetProperty(fields[i]);
                type = propertyInfo.PropertyType;

                if (0 == type.FullName.IndexOf("System.Nullable") && i < fields.Length - 1 && fields[i + 1] != "Value")
                {
                    propertyInfo = type.GetProperty("Value");
                    type = propertyInfo.PropertyType;
                }
            }

            if (0 == type.FullName.IndexOf("System.Nullable"))
            {
                propertyInfo = type.GetProperty("Value");
                type = propertyInfo.PropertyType;
            }

            return type;
        }

    }
}
