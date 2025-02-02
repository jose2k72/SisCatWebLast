  /**
 * A collection of endpoint functions for the Nomenclator service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const NomenclatorEndpoints = {
    getNeighborhoods: () => "/Nomenclators/neighborhood",
    getStates: () => "/Nomenclators/states",
    getBlocks: () => "/Nomenclators/blocks",
  };