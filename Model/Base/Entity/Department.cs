 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDiskApi.Model.Base.Entity
{
    public class Department
    {

        public string DepID { get; set; }
        public string? DepName { get; set; }
        public string? DepCName { get; set; }
        public string? ABBR { get; set; }
        public string DepGrade { get; set; }
        public string? AdminID { get; set; }
        public string? Director { get; set; }
        public string? Director1 { get; set; }
        public string? Director2 { get; set; }
        public string? Director3 { get; set; }
        public string? OldDirector { get; set; }
        public string? Agent1 { get; set; }
        public string? Agent2 { get; set; }
        public bool? Assistant { get; set; }
        public string? Description { get; set; }
        public string? PoDirector { get; set; }
        public string? CostID { get; set; }
        public string? CompID { get; set; }
        public Int16? JobNum { get; set; }
        public bool? OnNum { get; set; }
        public bool? Disabled { get; set; }
        public string? Remark { get; set; }
        public string? InfoPath { get; set; }
        public string? InfoPath2 { get; set; }
        public bool? CouStandard { get; set; }
        public bool? isNightpay { get; set; }

    }
}
