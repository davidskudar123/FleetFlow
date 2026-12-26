import axios from 'axios';

const baseURL = import.meta.env.VITE_API_BASE_URL;

if (!baseURL) {
  throw new Error('VITE_API_BASE_URL is not configured.');
}

const axiosClient = axios.create({
  baseURL,
  timeout: 10000,

  headers: {
    Accept: 'application/json',
  },
});

export default axiosClient;