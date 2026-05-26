// ============================================================================
// ARQUIVO: services/api.ts - Configuração da API REST
// ============================================================================
// Configura o cliente Axios para comunicação com o backend
// Adiciona interceptadores para JWT automaticamente

import axios, { type AxiosInstance, type AxiosError } from 'axios';

const API_URL = 'http://localhost:5005/api';

/**
 * Instância do Axios configurada com:
 * - URL base da API
 * - Headers padrão
 * - Interceptadores de requisição/resposta
 */
const api: AxiosInstance = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

/**
 * Interceptador de Requisição
 * Adiciona token JWT automaticamente a cada requisição
 */
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken');
    
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

/**
 * Interceptador de Resposta
 * Trata erros comuns como token expirado
 */
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    // Se for erro 401 (não autorizado), limpa token e redireciona para login
    if (error.response?.status === 401) {
      localStorage.removeItem('authToken');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }

    return Promise.reject(error);
  }
);

export default api;
