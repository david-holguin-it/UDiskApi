using AutoMapper;
using StackExchange.Profiling.Internal;
using UDiskApi.Model.Base.Entity;
using UDiskApi.Model.DTO.SystemDictionary;
using UDiskApi.Model.DTO.UDisk;
using UDiskApi.Model.DTO.Util.DataQuery;
using UDiskApi.Model.Entity;
using UDiskApi.Service.Interface;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;

namespace UDiskApi.Service.Implementation
{
    public class UDiskService : IUDiskService
    {
        private readonly UDiskManageContext _context;
        private readonly BaseDataDbContext _baseContext;
        private readonly IMapper _mapper;
        private readonly ISystemDictionaryService _systemDictionaryService;

        public struct UDiskStatusDictCode
        {
            /// <summary>
            /// Ya registrado
            /// </summary>
            public const string STATUS_REGISTER = "111001001";
            /// <summary>
            /// Ha salido del inventario
            /// </summary>
            public const string STATUS_OUT = "111001002";
            /// <summary>
            /// Ya devuelto al almacén
            /// </summary>
            public const string STATUS_IN = "111001003";
            /// <summary>
            /// Ha sido desechado
            /// </summary>
            public const string STATUS_BAD = "111001004";
            /// <summary>
            /// Ha sido formateado
            /// </summary>
            public const string STATUS_FORMATTED = "111001005";
            /// <summary>
            /// Ha sido perdido
            /// </summary>
            public const string STATUS_DISMISS = "111001006";
        }
        public UDiskService(IHttpContextAccessor httpContextAccessor, UDiskManageContext context, IMapper mapper, ISystemDictionaryService systemDictionaryService, BaseDataDbContext baseDataDbContext)
        {
            _context = context;
            _mapper = mapper;
            _systemDictionaryService = systemDictionaryService;
            _baseContext = baseDataDbContext;
        }

        private IQueryable<UdiskInoutRecord> GetUdiskInoutRecord(UDiskInOutQuery query)
        {
            var dataQuery = _context.UdiskInoutRecords.GeneratePageinationQueryExpress(query);
            return dataQuery;
        }

        public Result GetUDiskInfoByUDiskSerialNo(string PlantArea,string uDiskSerialNo)
        {
            var udiskInfo = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskSerialNo&& x.PlantArea== PlantArea);
            return Result.Ok(udiskInfo);
        }
        /// <summary>
        /// Obtener los registros de entrada y salida de los USB
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskOutRecord(UDiskInOutQuery query)
        {
            var queryable = GetUdiskInoutRecord(query);
            var count = queryable.Count();
            var data = queryable
                .Skip((query.PageNo - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => m)
                .ToList();
            return Result.Ok(new PageResult<UdiskInoutRecord>()
            {
                PageNo = query.PageNo,
                PageSize = query.PageSize,
                Total = count,
                Data = data,
                Status = Result.STATUS_OK
            });
        }
        /// <summary>
        /// Obtener la lista de USB
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskPageList(UDiskQuery query)
        {
            var dataQuery = _context.Udisks.GeneratePageinationQueryExpress(query).Where(x => x.DataStatus == 1);
            var count = dataQuery.Count();
            var data = dataQuery
                .Skip((query.PageNo - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => m)
                .ToList();
            return Result.Ok(new PageResult<Udisk>()
            {
                PageNo = query.PageNo,
                PageSize = query.PageSize,
                Total = count,
                Data = data,
                Status = Result.STATUS_OK
            });
        }
        /// <summary>
        /// Obtener los registros de escaneo del USB
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public Result GetUDiskScanRecord(UDiskScanQuery query)
        {
            var dataQuery = _context.UdiskScanRecords.GeneratePageinationQueryExpress(query);
            var count = dataQuery.Count();
            var data = dataQuery
                .Skip((query.PageNo - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => m)
                .ToList();
            return Result.Ok(new PageResult<UdiskScanRecord>()
            {
                PageNo = query.PageNo,
                PageSize = query.PageSize,
                Total = count,
                Data = data,
                Status = Result.STATUS_OK
            });
        }
        /// <summary>
        /// Registro del USB
        /// </summary>
        /// <param name="uDiskInfo"></param>
        /// <returns></returns>
        public Result RegisterUDiskInfo(UDiskInfoDTO uDiskInfo)
        {
            //1.首先检验uDiskInfo 的各个参数 不能为null 
            if(string.IsNullOrEmpty(uDiskInfo.UdiskSerialNo))
            {
                return Result.Error("USB Disk ID Error");
            }
            if (string.IsNullOrEmpty(uDiskInfo.Utype))
            {
                return Result.Error("Driver Type Error");
            }
            if (string.IsNullOrEmpty(uDiskInfo.UTag))
            {
                return Result.Error("UTag Required");
            }
            if (string.IsNullOrEmpty(uDiskInfo.CreateMachine))
            {
                return Result.Error("Register PC Required");
            }
            //2.判断U盘是否已经注册
            var uDisk = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskInfo.UdiskSerialNo && x.DataStatus == 1);

            if (uDisk != null)
            {
                return Result.Error("USB Disk Has Been Register");
            }

            //3.判断UTag 是否已经存在
            var uTag = _context.Udisks.FirstOrDefault(x => x.Utag == uDiskInfo.UTag && x.DataStatus == 1);
            if (uTag != null)
            {
                return Result.Error("UTag Has Been Register");
            } 

            var model = _mapper.Map<Udisk>(uDiskInfo);
            model.Cdt = DateTime.Now;
            model.DataStatus = 1;
            model.RegisterDate = DateTime.Now;
            model.Status = UDiskStatusDictCode.STATUS_REGISTER;
            model.StatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_REGISTER
            })?.Data.Value;
            model.PlantArea = uDiskInfo.PlantArea;

            _context.Udisks.Add(model);
            _context.SaveChanges();

            return Result.Ok("success");
        }
        /// <summary>
        /// Guardar el registro de escaneo antivirus
        /// </summary>
        /// <param name="uDiskScanDTO"></param>
        /// <returns></returns>
        public Result ScanUDiskRecord(UDiskScanDTO uDiskScanDTO)
        {
            var model = _mapper.Map<UdiskScanRecord>(uDiskScanDTO);
            model.Cdt = DateTime.Now;
            _context.UdiskScanRecords.Add(model);
            _context.SaveChanges();
            return Result.Ok("success");
        }
        /// <summary>
        /// Operación de salida del USB del almacén
        /// </summary>
        /// <param name="uDiskOutDTO"></param>
        /// <returns></returns>
        public Result UDiskOut(UDiskOutDTO uDiskOutDTO)
        {
            //首先判断U盘是否存在
            var uDisk = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskOutDTO.UdiskSerialNo&& x.PlantArea==uDiskOutDTO.PlantArea && x.DataStatus == 1);
            if (uDisk == null)
            {
                return Result.Error("USB Disk Not Exists");
            }
            //判断U盘状态是否为已注册 或 已返仓
            if (uDisk.Status != UDiskStatusDictCode.STATUS_REGISTER && uDisk.Status != UDiskStatusDictCode.STATUS_IN&& uDisk.Status != UDiskStatusDictCode.STATUS_DISMISS)
            {
                return Result.Error($"USB Disk Status Error,Current Status:{uDisk.StatusName}");
            }
            //判断保管人是否存在
            var user = _baseContext.Users.FirstOrDefault(x => x.Badge == uDiskOutDTO.NewKeepBadge);
            if (user == null)
            {
                return Result.Error("Emp No. Not Exists");
            } 
            uDiskOutDTO.NewKeepBadge = user.Badge.Trim().ToUpper();
            var outRecord = _mapper.Map<UdiskInoutRecord>(uDiskOutDTO);
            outRecord.OpType = "1";
            outRecord.Cdt = DateTime.Now;
            outRecord.NewKeepName = user.Name;
            outRecord.NewStatus = UDiskStatusDictCode.STATUS_OUT;
            outRecord.NewStatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_OUT
            })?.Data.Value;
            //赋值record 的Old信息
            outRecord.OldKeepBadge = uDisk.KeepBadge.IsNullOrWhiteSpace()?"":uDisk.KeepBadge.Trim().ToUpper();
            outRecord.OldKeepName = uDisk.KeepName;
            outRecord.OldKeepDep = uDisk.KeepDep;
            outRecord.OldKeepTel = uDisk.KeepTel;
            outRecord.OldStatus = uDisk.Status;
            outRecord.OldStatusName = uDisk.StatusName;


            //赋值新的保管人信息
            uDisk.KeepBadge = uDiskOutDTO.NewKeepBadge.Trim().ToUpper();
            uDisk.KeepName = user.Name;
            uDisk.KeepDep = user.DepName;
            uDisk.KeepTel = uDiskOutDTO.NewKeepTel;
            uDisk.GetDate = DateTime.Now;
            uDisk.Status = UDiskStatusDictCode.STATUS_OUT;
            uDisk.StatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_OUT
            })?.Data.Value;

            _context.UdiskInoutRecords.Add(outRecord);
            _context.Udisks.Update(uDisk);
            _context.SaveChanges();

            return Result.Ok("success");
        }
        /// <summary>
        /// Operación de devolución del USB al almacén
        /// </summary>
        /// <param name="uDiskReturnDTO"></param>
        /// <returns></returns>
        public Result UDiskReturn(UDiskReturnDTO uDiskReturnDTO)
        {
            //首先判断U盘是否存在
            var uDisk = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskReturnDTO.UdiskSerialNo&& x.PlantArea==uDiskReturnDTO.PlantArea && x.DataStatus == 1);
            if (uDisk == null)
            {
                return Result.Error("USB Disk Not Exists");
            }
            //判断U盘状态是否为已出库
            if (uDisk.Status != UDiskStatusDictCode.STATUS_OUT)
            {
                return Result.Error($"USB Disk Status Error,Current Status:{uDisk.StatusName}");
            }
            //添加记录 其中新保管人为空 新状态为已返仓
            var returnRecord = _mapper.Map<UdiskInoutRecord>(uDiskReturnDTO);
            returnRecord.OpType = "0";
            returnRecord.Cdt = DateTime.Now;
            returnRecord.NewStatus = UDiskStatusDictCode.STATUS_IN;
            returnRecord.NewStatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_IN
            })?.Data.Value;
            //赋值record 的Old信息
            returnRecord.OldKeepBadge = uDisk.KeepBadge.IsNullOrWhiteSpace() ? "" : uDisk.KeepBadge.Trim().ToUpper();
            returnRecord.OldKeepName = uDisk.KeepName;
            returnRecord.OldKeepDep = uDisk.KeepDep;
            returnRecord.OldKeepTel = uDisk.KeepTel;
            returnRecord.OldStatus = uDisk.Status;
            returnRecord.OldStatusName = uDisk.StatusName;

            returnRecord.NewKeepName = "";
            returnRecord.NewKeepDep = "";
            returnRecord.NewKeepTel = "";
            returnRecord.NewKeepBadge = "";

            //赋值新的保管人信息
            uDisk.KeepBadge = "";
            uDisk.KeepName = "";
            uDisk.KeepDep = "";
            uDisk.KeepTel = "";
            uDisk.GetDate = null;
            uDisk.Status = UDiskStatusDictCode.STATUS_IN;
            uDisk.StatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_IN
            })?.Data.Value;

            _context.UdiskInoutRecords.Add(returnRecord);
            _context.Udisks.Update(uDisk);
            _context.SaveChanges();

            return Result.Ok("success");
        }
        /// <summary>
        /// Obtener la información del usuario
        /// </summary>
        /// <param name="Badge"></param>
        /// <returns></returns>
        public Result GetUserInfo(string Badge)
        {
            var user = _baseContext.Users.Where(x => x.Badge == Badge).FirstOrDefault();
            if (user == null)
            {
                return Result.Error("Emp No. Not Exists");
            }
            return Result.Ok(user);
        }

        /// <summary>
        /// Marcar USB como perdido
        /// </summary>
        /// <param name="uDiskSerialNo"></param>
        /// <returns></returns>
        public Result DismissuDisk(string PlantArea,string uDiskSerialNo)
        {
            var uDisk = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskSerialNo&&x.PlantArea== PlantArea && x.DataStatus == 1);
            if (uDisk == null)
            {
                return Result.Error("USB Disk Not Exists");
            }
            //判断U盘状态是否为已遗失
            if (uDisk.Status != UDiskStatusDictCode.STATUS_DISMISS )
            {
                return Result.Error($"USB Disk Status Error,Current Status:{uDisk.StatusName}");
            }
            uDisk.Status = UDiskStatusDictCode.STATUS_DISMISS;
            uDisk.StatusName = _systemDictionaryService.GetDict(new DictQuery
            {
                Code = UDiskStatusDictCode.STATUS_DISMISS
            })?.Data.Value;
            _context.Udisks.Update(uDisk);
            _context.SaveChanges();
            return Result.Ok("success");
        }

        /// <summary>
        /// Eliminar USB del sistema
        /// </summary>
        /// <param name="uDiskSerialNo"></param>
        /// <returns></returns>
        public Result DeleteUDisk(string PlantArea, string uDiskSerialNo)
        {
            var uDisk = _context.Udisks.FirstOrDefault(x => x.UdiskSerialNo == uDiskSerialNo && x.PlantArea == PlantArea && x.DataStatus == 1);
            if (uDisk == null)
            {
                return Result.Error("USB Disk Not Exists");
            }
            // Find USB and mark it as deleted 
            if (uDisk.Status != UDiskStatusDictCode.STATUS_DISMISS)
            {
                return Result.Error($"USB Disk Status Error,Current Status:{uDisk.StatusName}");
            }
            uDisk.DataStatus = 0; 
          //  _context.Udisks.Update(uDisk);
            _context.Remove(uDisk);
            _context.SaveChanges();
            return Result.Ok("success");
        }
    }
}
