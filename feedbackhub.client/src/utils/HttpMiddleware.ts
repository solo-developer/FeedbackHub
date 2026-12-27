import axios from 'axios';
import { CLIENT_ROLE } from './Constants';
import { jwtDecode } from 'jwt-decode';
import { getApplicationId } from './AddContextStore';
import { isSuccess, parseData } from './HttpResponseParser';
import { LoginResponseDto } from '../types/account/LoginResponseDto';

const API_BASE_URL = 'https://localhost:7230'; // Your backend API URL here

// Create an Axios instance for all API requests
const api = axios.create({
  baseURL: API_BASE_URL,
  // headers: {
  //   'Content-Type': 'application/json',
  // },
});

// Request interceptor: Add the JWT token to the Authorization header
api.interceptors.request.use(
 async (config) => {
    const token = localStorage.getItem('access_token'); // Get the access token from localStorage
    if (token) {
      config.headers['Authorization'] = `Bearer ${token}`; // Attach token if exists

      try {
        const decoded : any = jwtDecode(token);
        // Check if role is 'application_client'
        if (decoded.role === CLIENT_ROLE) {
          const applicationId = await getApplicationId(); 
          if (applicationId) {
            config.headers['ApplicationId'] = applicationId.toString();
          }
        }
      } catch (err) {
        console.warn('Failed to decode token or fetch ApplicationId', err);
      }
    }
    return config;
  },
  (error) => {
    return Promise.reject(error); // Reject if request fails
  }
);

const endSession = () => {
  localStorage.removeItem('access_token');
  localStorage.removeItem('refresh_token');
  window.location.href = '/login';
};

const renewSession = async (failedToken: string | undefined): Promise<boolean> => {
  const accessToken = localStorage.getItem('access_token');
  const refreshToken = localStorage.getItem('refresh_token');
  if (!accessToken || !refreshToken) return false;

  // Another request or browser tab already renewed the session.
  if (failedToken && failedToken !== accessToken) return true;

  try {
    // Plain axios, so a refused renewal does not come back through these interceptors.
    const response = await axios.post(`${API_BASE_URL}/account/refresh-token`, { accessToken, refreshToken });
    if (!isSuccess(response)) return false;
    const tokens = parseData<LoginResponseDto>(response);
    localStorage.setItem('access_token', tokens.Token);
    localStorage.setItem('refresh_token', tokens.RefreshToken);
    return true;
  } catch (err) {
    console.error('Token refresh failed:', err);
    return false;
  }
};

// Each refresh token works once, so renewals run one at a time across requests and tabs.
const renewSessionOnce = (failedToken: string | undefined): Promise<boolean> =>
  navigator.locks.request('feedbackhub-session-renewal', () => renewSession(failedToken));

// Response interceptor: Handle 401 Unauthorized errors (token expired or invalid)
api.interceptors.response.use(
  (response) => {
    return response; // Return the response if no error
  },
  async (error) => {
    const originalRequest = error.config;

    if (error.response && error.response.status === 401) {
      if (!originalRequest._retry) {
        originalRequest._retry = true;
        const failedToken = originalRequest.headers?.['Authorization']?.toString().replace('Bearer ', '');
        if (await renewSessionOnce(failedToken)) {
          return api(originalRequest); // The request interceptor attaches the new token
        }
      }
      endSession();
    }

    // Handle 403 Forbidden errors (Access Denied)
    if (error.response && error.response.status === 403) {
      console.error('Access Denied (403): User does not have permission to access this resource.');
      // Redirect to Access Denied page
      window.location.href = '/access-denied'; // Redirect to your access-denied page
    }

    return Promise.reject(error); // Reject the error if not a 401 or 403
  }
);

export default api;
