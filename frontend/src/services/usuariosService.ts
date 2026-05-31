// ============================================================================
// ARQUIVO: services/usuariosService.ts - Serviço de Usuários
// ============================================================================
// Centraliza todas as operações CRUD de usuários

import api from './api';
import type { UsuarioDTO, UsuarioCreateDTO, UsuarioUpdateDTO } from '../types';

class UsuariosService {
  /**
   * Obter todos os usuários
   */
  async getAll(): Promise<UsuarioDTO[]> {
    const response = await api.get<UsuarioDTO[]>('/usuarios');
    return response.data;
  }

  /**
   * Obter um usuário por ID
   */
  async getById(id: number): Promise<UsuarioDTO> {
    const response = await api.get<UsuarioDTO>(`/usuarios/${id}`);
    return response.data;
  }

  /**
   * Criar novo usuário
   */
  async create(data: UsuarioCreateDTO): Promise<UsuarioDTO> {
    const response = await api.post<UsuarioDTO>('/usuarios', data);
    return response.data;
  }

  /**
   * Atualizar usuário existente
   */
  async update(id: number, data: UsuarioUpdateDTO): Promise<UsuarioDTO> {
    const response = await api.put<UsuarioDTO>(`/usuarios/${id}`, data);
    return response.data;
  }

  /**
   * Deletar um usuário
   */
  async delete(id: number): Promise<void> {
    await api.delete(`/usuarios/${id}`);
  }
}

export default new UsuariosService();
