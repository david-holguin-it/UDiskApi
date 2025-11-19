using Microsoft.VisualBasic;
using System.Text.RegularExpressions;

namespace UDiskApi.Util
{
    /// <summary>
    /// 一些常量定义
    /// </summary>
    public class Constants
    {
        /// <summary>
        /// 一些配置文件（appsettings.json）中的key定义
        /// </summary>
        public class ConfigurationKeys
        {
            /// <summary>
            /// 系统sqlserver的连接字符串
            /// </summary>
            public const string CONNECT_DEFAULT_PATH = "ConnectionStrings:Default";
            /// <summary>
            /// BaseData服务的连接字符串
            /// </summary>
            public const string CONNECT_BASEDATA = "ConnectionStrings:BaseData";
            /// <summary>
            /// 指定跨域站点
            /// </summary>
            public const string ENV = "Env"; 
        }
        /// <summary>
        /// 环境类型
        /// </summary>
        public enum EnvType
        {
            /// <summary>
            /// 开发环境
            /// </summary>
            development,
            /// <summary>
            /// 测试环境
            /// </summary>
            staging,
            /// <summary>
            /// 正式环境
            /// </summary>
            production, 
        }
        /// <summary>
        /// 获取配置文件中的key对应的值
        /// </summary>
        /// <param name="connectionPath"></param>
        /// <returns></returns>
        public static string GetAppsettingByKey(string connectionPath)
        {
            ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
            configurationBuilder.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            var configuration = configurationBuilder.Build();
            return configuration[connectionPath]??"";
        } 
    }
}
