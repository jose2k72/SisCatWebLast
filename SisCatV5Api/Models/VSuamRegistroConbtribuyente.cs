using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VSuamRegistroConbtribuyente
{
    public Guid? Idpropietario { get; set; }

    public string? CodigoScn4 { get; set; }

    public string? Propietario { get; set; }

    public string? Cedula { get; set; }

    public string? Ruc { get; set; }

    public string? Identificacion { get; set; }

    public string? NombreApoderado { get; set; }

    public string? CedulaApoderado { get; set; }

    public string? DomicilioFiscal { get; set; }

    public string? Telefonos { get; set; }

    public string? Email { get; set; }

    public int? RefPersoneria { get; set; }

    public string? Sigpersoneria { get; set; }

    public string? Personeria { get; set; }
}
