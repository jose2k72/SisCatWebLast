using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class OprDelineadore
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

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<MzManzana> MzManzanas { get; set; } = new List<MzManzana>();

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();
}
