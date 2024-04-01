using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class LnkPhBcc
{
    public int Id { get; set; }

    public int? IdPh { get; set; }

    public int? IdBcc { get; set; }

    public double? PorCiento { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual PdBienesComune? IdBccNavigation { get; set; }

    public virtual PdPropiedade? IdPhNavigation { get; set; }
}
