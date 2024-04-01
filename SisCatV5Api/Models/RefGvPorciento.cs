using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefGvPorciento
{
    public int IdGv { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? UmbralIbiNormal { get; set; }

    public double? UmbralIbiEspecial { get; set; }

    public double? UmbralIbiEXcepcional { get; set; }

    public double? PcNormalMenor { get; set; }

    public double? PcNormalMayor { get; set; }

    public double? PcEspecialMenor { get; set; }

    public double? PcEspecialMayor { get; set; }

    public double? PcEXepcionalMenor { get; set; }

    public double? PcEXepcionalMayor { get; set; }

    public double? ValorEXepcionalPavMenor { get; set; }

    public double? ValorEXepcionalPavMayor { get; set; }

    public double? ValorEXepcionalSueMenor { get; set; }

    public double? ValorEXepcionalSueMayor { get; set; }
}
