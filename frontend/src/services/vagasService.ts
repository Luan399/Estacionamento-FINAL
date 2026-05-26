// ============================================================================
// ARQUIVO: services/vagasService.ts - Serviço de Vagas de Estacionamento
// ============================================================================
// Centraliza todas as operações CRUD de vagas

import api from './api';
import type { VagaDTO, VagaCreateDTO, VagaUpdateDTO } from '../types';

class VagasService {
  /**
   * Obter todas as vagas
   */
  async getAll(): Promise<VagaDTO[]> {
    const response = await api.get<VagaDTO[]>('/vagas');
    return response.data;
  }

  /**
   * Obter uma vaga por ID
   */
  async getById(id: number): Promise<VagaDTO> {
    const response = await api.get<VagaDTO>(`/vagas/${id}`);
    return response.data;
  }

  /**
   * Criar nova vaga
   */
  async create(data: VagaCreateDTO): Promise<VagaDTO> {
    const response = await api.post<VagaDTO>('/vagas', data);
    return response.data;
  }

  /**
   * Atualizar vaga existente
   */
  async update(id: number, data: VagaUpdateDTO): Promise<VagaDTO> {
    const response = await api.put<VagaDTO>(`/vagas/${id}`, data);
    return response.data;
  }

  /**
   * Deletar uma vaga
   */
  async delete(id: number): Promise<void> {
    await api.delete(`/vagas/${id}`);
  }
}

export default new VagasService();
