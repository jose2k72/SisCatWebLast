using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class MzUsosPermitido
{
    public int Id { get; set; }

    public int IdManzana { get; set; }

    public int RefUsoPermitido { get; set; }

    public int Porciento { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
