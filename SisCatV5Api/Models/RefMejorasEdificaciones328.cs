using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefMejorasEdificaciones328
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalMejorasEdificacione> RefvalMejorasEdificaciones { get; set; } = new List<RefvalMejorasEdificacione>();
}
