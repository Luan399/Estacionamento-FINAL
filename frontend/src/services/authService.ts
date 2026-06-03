import api from './api';
import type { LoginRequest, LoginResponse } from '../types';

class AuthService {
  
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    try {
      console.log('🔐 Iniciando login:', credentials);
      const response = await api.post<LoginResponse>('/auth/login', credentials);
      console.log('✅ Login bem-sucedido:', response.data);
      return response.data;
    } catch (error: any) {
      console.error(' Erro ao fazer login:', {
        status: error.response?.status,
        data: error.response?.data,
        message: error.message,
        fullError: error
      });
      throw error;
    }
  }

  logout(): void {
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('authToken');
  }

  
  getToken(): string | null {
    return localStorage.getItem('authToken');
  }

  
  getUser(): string | null {
    return localStorage.getItem('user');
  }
}

export default new AuthService();
