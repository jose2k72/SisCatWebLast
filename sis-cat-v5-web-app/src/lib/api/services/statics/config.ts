
/**
 * A collection of endpoint functions for the Statics service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const StaticsEndpoints = {
    // Statics group endpoints
    getStaticsGroupIBI: () => "/api/Statics/IBI",
    getStaticsGroupDeudas: () => "/api/Statics/Deudas",
    getCBUTerrenoHelp: () => "/api/Statics/GetCBUTerrenoHelp",
    getCBUEdifHelp: () => "/api/Statics/GetCBUEdifHelp",

    // Statics property endpoints
    getPropiedadIBI: () => "/api/Statics/GetPropiedadIBI",
    getPropiedadDeudas: () => "/api/Statics/GetPropiedadDeudas",
    getPropiedadCatastrales: () => "/api/Statics/GetPropiedadCatastrales",
    getPropiedadEvolucionCBU: () => "/api/Statics/GetPropiedadEvolucionCBU",
  };