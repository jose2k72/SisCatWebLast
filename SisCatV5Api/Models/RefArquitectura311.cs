using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefArquitectura311
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificaciones { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalArquitectura311> RefvalArquitectura311s { get; set; } = new List<RefvalArquitectura311>();
}
