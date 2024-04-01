using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHMzViasLugare
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? Nombre { get; set; }

    public int? LtnId { get; set; }

    public int? RefTipoVia { get; set; }

    public int? RefEstadoVia { get; set; }

    public int? RefZonaValor12 { get; set; }

    public string? Orientacion { get; set; }

    public string? Sentido { get; set; }

    public byte? RedAgua { get; set; }

    public byte? RedAlcantarillado { get; set; }

    public byte? RedPluvial { get; set; }

    public byte? RedElectrica { get; set; }

    public byte? RedTelefonica { get; set; }

    public byte? ServicioRecogidaBasura { get; set; }

    public byte? ServicioAlumbradoPublico { get; set; }

    public byte? ServicioTransporteMasivo { get; set; }

    public byte? ServicioLimpiezaCalles { get; set; }

    public byte? ServicioContraIncendios { get; set; }

    public double? RetiroFachada { get; set; }

    public double? AlturaFachada { get; set; }

    public double? FrenteMinimo { get; set; }

    public double? Ancho { get; set; }

    public double? Area { get; set; }

    public double? Longitud { get; set; }

    public double? Pendiente { get; set; }

    public int? RefAccesibilidad { get; set; }

    public int? RefAcabadoCalle { get; set; }

    public int? RefAcabadoAcera { get; set; }

    public string? Observaciones { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineado { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
