using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskApi.Model.Base.DTO
{
    /// <summary>
    /// User base information
    /// </summary>
    public class BaseUser
    {
        /// <summary>
        /// Emp No.
        /// </summary>
        public string? Badge { get; set; }

        /// <summary>
        /// Name
        /// </summary>
        public string? Name { get; set; }
    }
}
