namespace UDiskApi.Model.DTO.SystemDictionary
{
    public class SystemDictionaryManage
    {
        /// <summary>
        /// Id; primary key, auto-increment
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Dictionary code; unique key, three digits for first level
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// Dictionary value
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Extended value; reserved
        /// </summary>
        public string? Extend { get; set; }

        /// <summary>
        /// Internationalization info
        /// </summary>
        public string? International { get; set; }

        /// <summary>
        /// Is enabled; enabled by default
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Sequence number; sorting sequence, default is the same
        /// </summary>
        public int Sq { get; set; }
    }
}
