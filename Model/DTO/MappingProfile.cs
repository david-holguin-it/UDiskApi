using AutoMapper;
using UDiskApi.Model.DTO.SystemDictionary;
using UDiskApi.Model.DTO.UDisk;

namespace UDiskApi.Model.DTO
{
    /// <summary>
    /// mapper
    /// </summary>
    public class MappingProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        public MappingProfile()
        {
            CreateMap<Entity.SystemDictionary, SystemDictionaryManage>();
            CreateMap<SystemDictionaryManage, SystemDictionaryManageTree>()
               .ForMember(m => m.Children, option => option.Ignore());

            CreateMap<UDiskInfoDTO, Entity.Udisk>();
            CreateMap<UDiskScanDTO, Entity.UdiskScanRecord>();

            CreateMap<UDiskOutDTO, Entity.UdiskInoutRecord>();
            CreateMap<UDiskReturnDTO, Entity.UdiskInoutRecord>();
        }
    }
}
