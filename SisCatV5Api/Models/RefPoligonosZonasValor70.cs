using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefPoligonosZonasValor70
{
    public int Id { get; set; }

    public string PoligonoValor { get; set; } = null!;

    public int? IdZvpavimento { get; set; }

    public int? IdZvsuelo { get; set; }

    public int? LtnId { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }
}
