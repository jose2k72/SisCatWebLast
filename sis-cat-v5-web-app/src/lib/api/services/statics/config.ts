import { BASE_API_URL } from "../../request";

/**
 * A collection of endpoint functions for the Statics service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const StaticsEndpoints = {
    // Statics group endpoints
    getStaticsGroupIBI: () => BASE_API_URL + "Statics/IBI",
    getStaticsGroupDeudas: () => BASE_API_URL + "Statics/Deudas",
    getCBUTerrenoHelp: () => BASE_API_URL + "Statics/GetCBUTerrenoHelp",
    getCBUEdifHelp: () => BASE_API_URL + "Statics/GetCBUEdifHelp",

    // Statics property endpoints
    getPropiedadIBI: () => BASE_API_URL + "Statics/GetPropiedadIBI",
    getPropiedadDeudas: () => BASE_API_URL + "Statics/GetPropiedadDeudas",
    getPropiedadCatastrales: () => BASE_API_URL + "Statics/GetPropiedadCatastrales",
    getPropiedadEvolucionCBU: () => BASE_API_URL + "Statics/GetPropiedadEvolucionCBU",
  };