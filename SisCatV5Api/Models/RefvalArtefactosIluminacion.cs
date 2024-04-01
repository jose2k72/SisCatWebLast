using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalArtefactosIluminacion
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Puntaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefArtefactosIluminacion326 IdNavigation { get; set; } = null!;
}
