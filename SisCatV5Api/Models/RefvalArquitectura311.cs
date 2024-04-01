using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalArquitectura311
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Factor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefArquitectura311 IdNavigation { get; set; } = null!;
}
