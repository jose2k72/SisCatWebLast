
/**
 * A collection of endpoint functions for the Statics service.
 * Each function returns the corresponding endpoint URL as a string.
 */
export const StaticsEndpoints = {
    // Statics group endpoints
    getStaticsGroupIBI: () => "/Statics/IBI",
    getStaticsGroupDeudas: () => "/Statics/Deudas",
    getCBUTerrenoHelp: () => "/Statics/GetCBUTerrenoHelp",
    getCBUEdifHelp: () => "/Statics/GetCBUEdifHelp",

    // Statics property endpoints
    getPropiedadIBI: () => "/Statics/GetPropiedadIBI",
    getPropiedadDeudas: () => "/Statics/GetPropiedadDeudas",
    getPropiedadCatastrales: () => "/Statics/GetPropiedadCatastrales",
    getPropiedadEvolucionCBU: () => "/Statics/GetPropiedadEvolucionCBU",
  };