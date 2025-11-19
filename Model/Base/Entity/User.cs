using System;
using System.Collections.Generic;

namespace UDiskApi.Model.Base.Entity;

public partial class User
{
    public string Badge { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? ReportTo { get; set; }

    public string? Extension { get; set; }

    public string? Status1 { get; set; }

    public string? Gender { get; set; }

    public int? Tw { get; set; }

    public string? DepName { get; set; }

    public string? JobName { get; set; }

    public string? JobGrade { get; set; }

    public string? DepId { get; set; }

    public string? Identification { get; set; }

    public string? CompArba { get; set; }
}
