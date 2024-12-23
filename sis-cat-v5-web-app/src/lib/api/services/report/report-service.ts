import { ReportEndpoints } from "./config";
import { ReportParams, ReportResponse } from "./types";
import request from "../../request";

/**
 * Service class for handling report-related API requests.
 */
export class ReportService {
  /**
   * Generates a report.
   * 
   * @param {ReportParams} params - The parameters for generating the report.
   * @returns {Promise<ReportResponse>} A promise that resolves to the report response.
   */
  public static readonly generateReport = async (params: ReportParams): Promise<ReportResponse> => {
    return request({
      url: ReportEndpoints.generateReport(),
      method: 'POST',
      data: params,
    });
  };
}