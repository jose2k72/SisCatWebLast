using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Entities.Parameters
{
    // Base class for endpoints that filter by fiscal years.
    public abstract class FiscalYearParameters
    {
        /// <summary>
        /// The initial fiscal year filter.
        /// </summary>
        public int? InitialFiscalYear { get; set; }

        /// <summary>
        /// The final fiscal year filter.
        /// </summary>
        public int? FinalFiscalYear { get; set; }
    }

    /// <summary>
    /// Parameters for the 'LikeSearchPropiedad' endpoint.
    /// </summary>
    public class ExactSearchPropertiesParameters : FiscalYearParameters
    {
        /// <summary>
        /// SisCat code filter.
        /// </summary>
        public string? SisCat { get; set; }

        /// <summary>
        /// SisCat4 code filter.
        /// </summary>
        public string? Siscat4 { get; set; }

        /// <summary>
        /// MP filter.
        /// </summary>
        public string? Ineter { get; set; }

        /// <summary>
        /// Address filter.
        /// </summary>
        public string? Address { get; set; }


        /// <summary>
        /// Optional State Id filter.
        /// </summary>
        public int? StateId { get; set; }

        /// <summary>
        /// Neighborhood filter.
        /// </summary>
        public int? NeighborhoodId { get; set; }
    }

    /// <summary>
    /// Parameters for searching properties by contributor.
    /// </summary>
    public class SearchByContributorParameters : FiscalYearParameters
    {
        /// <summary>
        /// Name filter (either contributor or owner).
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Identification filter (e.g. cedula, RUC).
        /// </summary>
        public string? Identification { get; set; }

        /// <summary>
        /// Optional state filter.
        /// </summary>
        public int? StateId { get; set; }
    }

    /// <summary>
    /// Parameters for searching properties by owner.
    /// </summary>
    public class SearchByOwnerParameters : FiscalYearParameters
    {
        /// <summary>
        /// Name filter (either contributor or owner).
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Identification filter (e.g. cedula, RUC).
        /// </summary>
        public string? Identification { get; set; }

        /// <summary>
        /// Optional State Id filter.
        /// </summary>
        public int? StateId { get; set; }
    }

    /// <summary>
    /// Parameters for searching properties by contributor or owner.
    /// </summary>
    public class SearchByContributorOrOwnerParameters : FiscalYearParameters
    {
        /// <summary>
        /// Name filter (either contributor or owner).
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Identification filter (e.g. cedula, RUC).
        /// </summary>
        public string? Identification { get; set; }

        /// <summary>
        /// Optional state filter.
        /// </summary>
        public int? StateId { get; set; }
    }

    /// <summary>
    /// Parameters for searching properties by district
    /// </summary>
    public class SearchByBarrioParameters : FiscalYearParameters
    {
        /// <summary>
        /// Disrict Id
        /// </summary>
        public int NeighborhoodId { get; set; }

        /// <summary>
        /// Optional state filter.
        /// </summary>
        public int? StateId { get; set; }

    }

    /// <summary>
    /// Parameters for the map search.
    /// </summary>
    public class MapParams
    {
        /// <summary>
        /// Comma-separated list of LtnIds.
        /// </summary>
        public string ids { get; set; }
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FilterOperator
    {
        [EnumMember(Value = "Equal")]
        [Description("Igual a")]
        Equal,

        [EnumMember(Value = "GreaterThan")]
        [Description("Mayor que")]
        GreaterThan,

        [EnumMember(Value = "LessThan")]
        [Description("Menor que")]
        LessThan,

        [EnumMember(Value = "Between")]
        [Description("Entre")]
        Between,

        [EnumMember(Value = "Like")]
        [Description("Similar a")]
        Like
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LogicalOperator
    {
        [EnumMember(Value = "AND")]
        [Description("Se deben cumplir ambos criterios")]
        AND,

        [EnumMember(Value = "OR")]
        [Description("Se debe cumplir al menos un criterio")]
        OR
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SearchField
    {
        [EnumMember(Value = "None")]
        [Description("<No filtro>")]
        None,

        [EnumMember(Value = "Codes")]
        [Description("Códigos")]
        Codes,

        [EnumMember(Value = "Address")]
        [Description("Dirección")]
        Address,

        [EnumMember(Value = "Contributor")]
        [Description("Contribuyente")]
        Contributor,

        [EnumMember(Value = "Owner")]
        [Description("Propietarios")]
        Owner,

        [EnumMember(Value = "LandArea")]
        [Description("Superficie Terreno")]
        LandArea,

        [EnumMember(Value = "BuiltArea")]
        [Description("Superficie Construida")]
        BuiltArea,

        [EnumMember(Value = "IBIValue")]
        [Description("Valor del I.B.I.")]
        IBIValue
    }

    public class AdvancedFilterCriteria
    {
        /// <summary>
        /// Campo por el que se filtra
        /// </summary>
        public SearchField Field { get; set; }

        /// <summary>
        /// Operador del filtro
        /// </summary>
        public FilterOperator Operator { get; set; }

        /// <summary>
        /// Primer valor o valor único
        /// </summary>
        public string Value1 { get; set; }

        /// <summary>
        /// Segundo valor (solo para operador Between)
        /// </summary>
        public string? Value2 { get; set; }
    }

    public class AdvancedSearchParameters : FiscalYearParameters
    {
        /// <summary>
        /// Primer criterio de filtrado
        /// </summary>
        public AdvancedFilterCriteria Criteria1 { get; set; }

        /// <summary>
        /// Segundo criterio de filtrado (opcional)
        /// </summary>
        public AdvancedFilterCriteria? Criteria2 { get; set; }

        /// <summary>
        /// Operador lógico entre criterios (AND/OR)
        /// </summary>
        public LogicalOperator? LogicalOperator { get; set; }

        /// <summary>
        /// Barrio (opcional)
        /// </summary>
        public int? NeighborhoodId { get; set; }

        /// <summary>
        /// Estado de la propiedad (opcional)
        /// </summary>
        public int? StateId { get; set; }
    }
}
