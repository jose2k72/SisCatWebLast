using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefTablaServicio
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? FormularioId { get; set; }

    public string? ServicioId { get; set; }

    public byte? Disponibilidad { get; set; }

    public string? Descripcion { get; set; }

    public double? Puntos { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }
}
