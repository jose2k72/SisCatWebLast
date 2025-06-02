/**
 * Información sobre el CBU predominante de las edificaciones.
 */
export interface BarrioEdificacionesInfo {
  /**
   * CBU Predominante C$ (Texto completo: "CBU Predominante C$ ... Cantidad de Edificaciones alrededor del CBU")
   */
  cbuEdifPredominante?: number;
  /**
   * Cantidad de Edificaciones alrededor del CBU (Texto completo: "CBU Predominante C$ ... Cantidad de Edificaciones alrededor del CBU")
   */
  cbuEdifPredominanteCant?: number;
    /**
   * con Tipologia Baja (< C$ 2500)
   */
  cbuEdificioBajo?: number; 
   /**
   * con Tipologia Media (entre C$ 2,500 y 5,074)
   */
  cbuEdificioMedio?: number;
    /**
   * con Tipologia Alta (> C$ 5,074)
   */
  cbuEdificioAlto?: number;
}
