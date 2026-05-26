// ============================================================================
// ARQUIVO: services/authService.ts - Serviço de Autenticação
// ============================================================================
// Centraliza chamadas relacionadas a login e autenticação

import api from './api';
import type { LoginRequest, LoginResponse } from '../types';

class AuthService {
  /**
   * Realiza login e retorna token JWT
   */
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    try {
      console.log('🔐 Iniciando login:', credentials);
      const response = await api.post<LoginResponse>('/auth/login', credentials);
      console.log('✅ Login bem-sucedido:', response.data);
      return response.data;
    } catch (error: any) {
      console.error('❌ Erro ao fazer login:', {
        status: error.response?.status,
        data: error.response?.data,
        message: error.message,
        fullError: error
      });
      throw error;
    }
  }

  /**
   * Remove token do localStorage (logout)
   */
  logout(): void {
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
  }

  /**
   * Verifica se usuário está autenticado
   */
  isAuthenticated(): boolean {
    return !!localStorage.getItem('authToken');
  }

  /**
   * Obtém token armazenado
   */
  getToken(): string | null {
    return localStorage.getItem('authToken');
  }

  /**
   * Obtém nome do usuário armazenado
   */
  getUser(): string | null {
    return localStorage.getItem('user');
  }
}

export default new AuthService();
