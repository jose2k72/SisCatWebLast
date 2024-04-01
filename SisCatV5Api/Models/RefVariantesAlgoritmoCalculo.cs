using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefVariantesAlgoritmoCalculo
{
    public int Id { get; set; }

    public string? Variante { get; set; }

    public string? Descripcion { get; set; }

    public int? AnnoFiscal { get; set; }

    public int? IdAutoriza { get; set; }

    public DateTime? FechaAutorizo { get; set; }
}
