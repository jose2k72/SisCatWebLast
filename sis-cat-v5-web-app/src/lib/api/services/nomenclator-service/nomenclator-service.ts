import request from "../../request";
import { NomenclatorEndpoints } from "./config";
import { Neighborhood, State, Block } from "./types";

/**
 * Service class for handling nomenclator-related API requests.
 */
export class NomenclatorService {
  /**
   * Fetches the list of neighborhoods.
   * 
   * @returns {Promise<Neighborhood[]>} A promise that resolves to an array of neighborhoods.
   */
  public static readonly getNeighborhoods = (): Promise<Neighborhood[]> => {
    return request({
    url: NomenclatorEndpoints.getNeighborhoods(),
    method: 'GET',
    });
  };

  /**
   * Fetches the list of states.
   * 
   * @returns {Promise<State[]>} A promise that resolves to an array of states.
   */
  public static readonly getStates = (): Promise<State[]> => {
    return request({
    url: NomenclatorEndpoints.getStates(),
    method: 'GET',
    });
  };

  /**
   * Fetches the list of blocks.
   * 
   * @returns {Promise<Block[]>} A promise that resolves to an array of blocks.
   */
  public static readonly getBlocks = (): Promise<Block[]> => {
    return request({
    url: NomenclatorEndpoints.getBlocks(),
    method: 'GET',
    });
  };
}