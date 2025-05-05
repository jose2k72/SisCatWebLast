import axios, { AxiosError, AxiosRequestConfig, AxiosResponse } from "axios";
import { loadConfig } from "@/lib/config";

/**
 * A singleton instance of an Axios client configured with default headers.
 * 
 * The client is created using the Axios `create` method, which allows for
 * custom configuration of the Axios instance. The default headers include
 * an `Accept` header that specifies the types of responses that the client
 * can handle.
 */
const createClient = async () => {
    const config = await loadConfig();

    return axios.create({
      baseURL: config.API_BASE_URL,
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