using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text.Json.Serialization;

namespace UDiskApi.Filter
{
    /// <summary>
    /// 
    /// </summary>
    public class SwaggerOperationFilter : IOperationFilter
    {
        /// <summary>
        /// Filter
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        { 
            var type = context.ApiDescription.ActionDescriptor.Parameters.FirstOrDefault()?.ParameterType;

            var proty = type?.GetProperties() ?? new PropertyInfo[] { };

            foreach (var item in proty)
            { 
                var attr = item.GetCustomAttribute<JsonIgnoreAttribute>();
                if (attr == null)
                    continue; 
                var param = operation.Parameters.FirstOrDefault(p => p.Name == item.Name);
                if (param != null)
                    operation.Parameters.Remove(param);

            }
        }
    }
}
