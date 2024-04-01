using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefVidaUtilMejoras68
{
    public int Id { get; set; }

    public int? VidaUtil { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }
}
