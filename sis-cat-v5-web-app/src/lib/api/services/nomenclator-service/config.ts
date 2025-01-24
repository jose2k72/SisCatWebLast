import { BASE_API_URL } from "../../request";

/**
 * A collection of endpoint functions for the Nomenclator service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const NomenclatorEndpoints = {
    getNeighborhoods: () => BASE_API_URL + "Nomenclators/neighborhood",
    getStates: () => BASE_API_URL + "Nomenclators/states",
    getBlocks: () => BASE_API_URL + "Nomenclators/blocks",
  };