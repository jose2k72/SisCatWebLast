using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefAcabadosParedes319
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificacioneRefAcabadoExterior318Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefAcabadoInterior318Navigations { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalAcabadosParedes319> RefvalAcabadosParedes319s { get; set; } = new List<RefvalAcabadosParedes319>();
}
