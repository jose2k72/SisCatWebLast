import { BASE_API_URL } from "../../request";

/**
 * A collection of endpoint functions for the Report service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const ReportEndpoints = {
    generateReport: () => BASE_API_URL + "Report/generate",
  };