using System;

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
        public string? MP { get; set; }

        /// <summary>
        /// NC filter.
        /// </summary>
        public string? NC { get; set; }

        /// <summary>
        /// NAP filter.
        /// </summary>
        public string? NAP { get; set; }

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
}
