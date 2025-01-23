import request from "../../request";
import { StaticsEndpoints } from "./config";
import { StaticsGroupSearchParams, PropertyStaticsSearchParams } from "./statics-search-params";
import { clsEstadisticasResumen, clsCBUEdifHelpInfo, clsPropiedadCBU, clsPropiedadValoresCatastrales, V_SUAM_Deudas, VCalc_IBI } from "./types";

/**
 * Service class for handling statics-related API requests.
 */
export class StaticsService {
  /**
   * Fetches the IBI statistics groups.
   * 
   * @param {StaticsGroupSearchParams} params - The parameters for fetching the IBI statistics groups.
   * @returns {Promise<clsEstadisticasResumen[]>} A promise that resolves to an array of IBI statistics groups.
   */
  public static readonly getStaticsGroupIBI = (params: StaticsGroupSearchParams): Promise<clsEstadisticasResumen[]> => {
    return request({
      url: StaticsEndpoints.getStaticsGroupIBI(),
      method: 'GET',
      params,
    });
  };

  /**
   * Fetches the debt statistics groups.
   * 
   * @param {StaticsGroupSearchParams} params - The parameters for fetching the debt statistics groups.
   * @returns {Promise<clsEstadisticasResumen[]>} A promise that resolves to an array of debt statistics groups.
   */
  public static readonly getStaticsGroupsDeudas = (params: StaticsGroupSearchParams): Promise<clsEstadisticasResumen[]> => {
    return request({
      url: StaticsEndpoints.getStaticsGroupDeudas(),
      method: 'GET',
      params,
    });
  };

  /**
   * Fetches the CBU terrain help information.
   * 
   * @param {StaticsGroupSearchParams} params - The parameters for fetching the CBU terrain help information.
   * @returns {Promise<clsCBUEdifHelpInfo[]>} A promise that resolves to an array of CBU terrain help information.
   */
  public static readonly getCBUTerrenoHelp = (params: StaticsGroupSearchParams): Promise<clsCBUEdifHelpInfo[]> => {
    return request({
      url: StaticsEndpoints.getCBUTerrenoHelp(),
      method: 'GET',
      params,
    });
  };

  /**
   * Fetches the CBU building help information.
   * 
   * @param {StaticsGroupSearchParams} params - The parameters for fetching the CBU building help information.
   * @returns {Promise<clsCBUEdifHelpInfo[]>} A promise that resolves to an array of CBU building help information.
   */
  public static readonly getCBUEdifHelp = (params: StaticsGroupSearchParams): Promise<clsCBUEdifHelpInfo[]> => {
    return request({
      url: StaticsEndpoints.getCBUEdifHelp(),
      method: 'GET',
      params,
    });
  };

   // Statics property methods

     /**
   * Fetches the IBI statistics for a property.
   * 
   * @param {PropertyStaticsSearchParams} params - The parameters for fetching the IBI statistics.
   * @returns {Promise<clsEstadisticasResumen[]>} A promise that resolves to an array of IBI statistics.
   */
   public static readonly getPropiedadIBI = (params: PropertyStaticsSearchParams): Promise<VCalc_IBI[]> => {
    return request({
      url: StaticsEndpoints.getPropiedadIBI(),
      method: 'GET',
      params,
    });
  };

   /**
   * Fetches the debt statistics for a property.
   * 
   * @param {PropertyStaticsSearchParams} params - The parameters for fetching the debt statistics.
   * @returns {Promise<clsEstadisticasResumen[]>} A promise that resolves to an array of debt statistics.
   */
  public static readonly getPropiedadDeudas = (params: PropertyStaticsSearchParams): Promise<V_SUAM_Deudas[]> => {
    return request({
      url: StaticsEndpoints.getPropiedadDeudas(),
      method: 'GET',
      params,
    });
  };

  /**
   * Fetches the cadastral statistics for a property.
   * 
   * @param {PropertyStaticsSearchParams} params - The parameters for fetching the cadastral statistics.
   * @returns {Promise<clsEstadisticasResumen[]>} A promise that resolves to an array of cadastral statistics.
   */
  public static readonly getPropiedadCatastrales = (params: PropertyStaticsSearchParams): Promise<clsPropiedadValoresCatastrales[]> => {
    return request({
      url: StaticsEndpoints.getPropiedadCatastrales(),
      method: 'GET',
      params,
    });
  };

   /**
   * Fetches the CBU evolution statistics for a property.
   * 
   * @param {PropertyStaticsSearchParams} params - The parameters for fetching the CBU evolution statistics.
   * @returns {Promise<clsCBUEdifHelpInfo[]>} A promise that resolves to an array of CBU evolution statistics.
   */
  public static readonly getPropiedadEvolucionCBU = (params: PropertyStaticsSearchParams): Promise<clsPropiedadCBU[]> => {
    return request({
      url: StaticsEndpoints.getPropiedadEvolucionCBU(),
      method: 'GET',
      params,
    });
  };
}