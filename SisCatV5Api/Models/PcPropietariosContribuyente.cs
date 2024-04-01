using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PcPropietariosContribuyente
{
    public int Id { get; set; }

    public string? CodigoPropietario { get; set; }

    public string? RazonSocial { get; set; }

    public string? PrimerNombre { get; set; }

    public string? SegundoNombre { get; set; }

    public string? PrimerApellido { get; set; }

    public string? SegundoApellido { get; set; }

    public string? ApellidoCasada { get; set; }

    public string? Cedula { get; set; }

    public string? Ruc { get; set; }

    public string? NumeroInss { get; set; }

    public string? NombreApoderado { get; set; }

    public string? CedulaApoderado { get; set; }

    public string? DocumentoPoder { get; set; }

    public string? DomicilioFiscal { get; set; }

    public int? RefMunicipio { get; set; }

    public int? RefCiudad { get; set; }

    public string? Telefonos { get; set; }

    public string? Fax { get; set; }

    public string? ApartadoPostal { get; set; }

    public string? Email { get; set; }

    public int? RefPersoneria { get; set; }

    public string? CodigoRecaudacion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public string? Contribuyente { get; set; }
}
