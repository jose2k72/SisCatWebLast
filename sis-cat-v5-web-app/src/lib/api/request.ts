import axios, { AxiosError, AxiosRequestConfig, AxiosResponse } from "axios";
import { getBackendUrl } from "@/lib/utils/path-utils";

/**
 * Creates a singleton Axios client instance with default headers and base URL.
 *
 * The base URL is determined by the environment using getBackendUrl():
 * - In production (`import.meta.env.PROD`), it uses the frontend app URL.
 * - In development, it defaults to `https://localhost:5032`.
 *
 * @returns {Promise<import("axios").AxiosInstance>} A promise that resolves to a configured Axios instance.
 */
const createClient = async () => {
    const backendBaseURL = getBackendUrl();
    return axios.create({
    baseURL: backendBaseURL,
      headers: {
        Accept: "application/json, text/plain, */*",
      },
    });
  };

/**
 * Makes an HTTP request using the provided Axios configuration options.
 *
 * @param {AxiosRequestConfig} options - The Axios request configuration options.
 * @returns A promise that resolves with the response data or rejects with an error object.
 *
 * @example
 * ```typescript
 * const options: AxiosRequestConfig = {
 *   method: 'GET',
 *   url: 'https://api.example.com/data',
 * };
 * 
 * request(options)
 *   .then(data => {
 *     console.log(data);
 *   })
 *   .catch(error => {
 *     console.error(error);
 *   });
 * ```
 */
export const request = async (options: AxiosRequestConfig) => {
  const client = await createClient();

  return client(options)
      .then((response: AxiosResponse) => response.data)
      .catch((error: AxiosError) => 
          Promise.reject({
              message: error.message,
              code: error.code,
              response: error.response,
          })
      );
};

export default request;