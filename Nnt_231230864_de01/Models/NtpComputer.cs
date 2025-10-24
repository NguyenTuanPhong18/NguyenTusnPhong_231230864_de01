using System;
using System.Collections.Generic;

namespace Nnt_231230864_de01.Models;

public partial class NtpComputer
{
    public string NtpComId { get; set; } = null!;

    public string NtpComName { get; set; } = null!;

    public decimal NtpComPrice { get; set; }

    public string? NtpComImage { get; set; }

    public bool? NtpComStatus { get; set; }
}
