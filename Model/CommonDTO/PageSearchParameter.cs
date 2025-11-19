using System.ComponentModel.DataAnnotations;

namespace UDiskApi.Model.CommonDTO
{
    /// <summary>
    ///  Paging search parameters (custom sorting is not supported currently)
    /// </summary>
    public class PageSearchParameter
    {
        /// <summary>
        /// Page number (starts from 1)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page number must start from 1")]
        public int PageNo { get; set; }

        /// <summary>
        /// Page size
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Page size must be at least 1")]
        public int PageSize { get; set; }

        /// <summary>
        /// Sorting configuration
        /// </summary>
        public OrderParameter? OrderConfig { get; set; }
    }

    public class OrderParameter
    {
        /// <summary>
        /// Sorting field
        /// </summary>
        public string OrderName { get; set; } = "Id"!;

        /// <summary>
        /// Sorting direction
        /// </summary>
        public bool IsAsc { get; set; } = false;
    }
}
