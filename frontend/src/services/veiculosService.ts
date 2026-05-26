// ============================================================================
// ARQUIVO: services/veiculosService.ts - Serviço de Veículos
// ============================================================================
// Centraliza todas as operações CRUD de veículos

import api from './api';
import type { VeiculoDTO, VeiculoCreateDTO, VeiculoUpdateDTO } from '../types';

class VeiculosService {
  /**
   * Obter todos os veículos
   */
  async getAll(): Promise<VeiculoDTO[]> {
    const response = await api.get<VeiculoDTO[]>('/veiculos');
    return response.data;
  }

  /**
   * Obter um veículo por ID
   */
  async getById(id: number): Promise<VeiculoDTO> {
    const response = await api.get<VeiculoDTO>(`/veiculos/${id}`);
    return response.data;
  }

  /**
   * Obter veículo pela placa
   */
  async getByPlaca(placa: string): Promise<VeiculoDTO> {
    const response = await api.get<VeiculoDTO>(`/veiculos/placa/${placa}`);
    return response.data;
  }

  /**
   * Criar novo veículo
   */
  async create(data: VeiculoCreateDTO): Promise<VeiculoDTO> {
    const response = await api.post<VeiculoDTO>('/veiculos', data);
    return response.data;
  }

  /**
   * Atualizar veículo existente
   */
  async update(id: number, data: VeiculoUpdateDTO): Promise<VeiculoDTO> {
    const response = await api.put<VeiculoDTO>(`/veiculos/${id}`, data);
    return response.data;
  }

  /**
   * Deletar um veículo
   */
  async delete(id: number): Promise<void> {
    await api.delete(`/veiculos/${id}`);
  }
}

export default new VeiculosService();
