namespace UDiskApi.Model.DTO.SystemDictionary
{
    public class SystemDictionaryManageTree : SystemDictionaryManage
    {
        public List<SystemDictionaryManageTree>? Children { get; set; }
    }
}
