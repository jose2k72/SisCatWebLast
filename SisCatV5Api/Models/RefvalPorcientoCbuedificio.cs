using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalPorcientoCbuedificio
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? Rubro { get; set; }

    public int? Porcentaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefPorcientoCbuedificio309 IdNavigation { get; set; } = null!;
}
