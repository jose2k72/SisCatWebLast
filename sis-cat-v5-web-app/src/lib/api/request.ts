import axios, { AxiosError, AxiosRequestConfig, AxiosResponse } from "axios";

// Obtener la primera parte del pathname que indica el nombre del sitio
const basePath = window.location.pathname.split('/')[1] ? `/${window.location.pathname.split('/')[1]}` : '';

console.log('basePath', basePath)
export const BASE_API_URL = `${window.location.origin}${basePath}`;

/**
 * A singleton instance of an Axios client configured with default headers.
 * 
 * The client is created using the Axios `create` method, which allows for
 * custom configuration of the Axios instance. The default headers include
 * an `Accept` header that specifies the types of responses that the client
 * can handle.
 * 
 * @constant
 * @type {AxiosInstance}
 */
export const client = (() => {
    return axios.create({
      baseURL: BASE_API_URL,
      headers: {
        Accept: "application/json, text/plain, */*",
      },
    });
  })();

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
const request = async (options: AxiosRequestConfig) => {
  const onSuccess = (response: AxiosResponse) => {
    const { data } = response;
    return data;
  };

  const onError = function (error: AxiosError) {
    return Promise.reject({
      message: error.message,
      code: error.code,
      response: error.response,
    });
  };

  return client(options).then(onSuccess).catch(onError);
};

export default request;