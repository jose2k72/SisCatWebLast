import axios, { AxiosError, AxiosRequestConfig, AxiosResponse } from "axios";

export const BASE_API_URL = '/api' + import.meta.env.BASE_URL;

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

//   client.interceptors.request.use(
//     (config: InternalAxiosRequestConfig) => {
//       const accessToken = localStorage.getItem(STORAGE_TOKEN.ACCESS_TOKEN);
//       if (accessToken) {
//         config.headers.Authorization = `Bearer ${accessToken}`;
//       }
//       return config;
//     },
//     (error: AxiosError) => {
//       return Promise.reject(error);
//     },
//   );

//   client.interceptors.response.use(
//     (res: AxiosResponse) => {
//       return res; // Simply return the response
//     },
//     async (err) => {
//       const status = error.response ? error.response.status : null;
  
//       if (status === 401) {
//         try {
//           const refreshTokenFromStorage = localStorage.getItem(
//             STORAGE_TOKEN.REFRESH_TOKEN
//           );
//           const { accessToken, refreshToken } = await AuthService.refresh(
//             refreshTokenFromStorage
//           );
  
//           LocalStorageService.setTokens(accessToken, refreshToken);
//           client.defaults.headers.common.Authorization = `Bearer ${accessToken}`;
  
//           return await client(originalConfig);
//         } catch (error: AxiosError) {
//           return Promise.reject(error);
//         }
//       }
  
//       if (status === 403 && err.response.data) {
//         return Promise.reject(err.response.data);
//       }
  
//       return Promise.reject(err);
//     }
//   );