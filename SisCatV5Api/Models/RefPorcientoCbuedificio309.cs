using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefPorcientoCbuedificio309
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? Rubro { get; set; }

    public int? Porcentaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalPorcientoCbuedificio> RefvalPorcientoCbuedificios { get; set; } = new List<RefvalPorcientoCbuedificio>();
}
