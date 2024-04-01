using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefMunicipio
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public byte? Activa { get; set; }
}
