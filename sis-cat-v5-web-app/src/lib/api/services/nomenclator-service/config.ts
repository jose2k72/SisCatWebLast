/**
 * A collection of endpoint functions for the Nomenclator service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const NomenclatorEndpoints = {
    getNeighborhoods: () => "/api/Nomenclators/neighborhood",
    getStates: () => "/api/Nomenclators/states",
    getBlocks: () => "/api/Nomenclators/blocks",
  };