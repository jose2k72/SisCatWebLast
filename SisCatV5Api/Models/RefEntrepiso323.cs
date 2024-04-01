using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefEntrepiso323
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificaciones { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalEntrepiso323> RefvalEntrepiso323s { get; set; } = new List<RefvalEntrepiso323>();
}
