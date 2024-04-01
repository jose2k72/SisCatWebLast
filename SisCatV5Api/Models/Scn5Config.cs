using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class Scn5Config
{
    public int Id { get; set; }

    public string? WebVersion { get; set; }

    public string? DesktopVersion { get; set; }

    public DateTime? FechaCorteFiscal { get; set; }

    public int? AnnoFiscal { get; set; }

    public int? CantidadAños { get; set; }

    public string? DbVersion { get; set; }
}
