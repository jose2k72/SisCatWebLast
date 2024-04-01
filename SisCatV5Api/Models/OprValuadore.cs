using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class OprValuadore
{
    public int Id { get; set; }

    public string? Siglas { get; set; }

    public string? Nombre { get; set; }

    public string? Cargo { get; set; }

    public byte? Activo { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? Idrole { get; set; }

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();

    public virtual ICollection<PdMaquinaria> PdMaquinaria { get; set; } = new List<PdMaquinaria>();

    public virtual ICollection<PdMejora> PdMejoras { get; set; } = new List<PdMejora>();
}
