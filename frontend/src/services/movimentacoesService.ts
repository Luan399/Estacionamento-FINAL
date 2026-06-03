import api from './api';
import type { MovimentacaoDTO, MovimentacaoCreateDTO, MovimentacaoUpdateDTO } from '../types';

class MovimentacoesService {
  
  async getAll(): Promise<MovimentacaoDTO[]> {
    const response = await api.get<MovimentacaoDTO[]>('/movimentacoes');
    return response.data;
  }

  
  async getById(id: number): Promise<MovimentacaoDTO> {
    const response = await api.get<MovimentacaoDTO>(`/movimentacoes/${id}`);
    return response.data;
  }

  
  async create(data: MovimentacaoCreateDTO): Promise<MovimentacaoDTO> {
    const response = await api.post<MovimentacaoDTO>('/movimentacoes', data);
    return response.data;
  }

  
  async update(id: number, data: MovimentacaoUpdateDTO): Promise<MovimentacaoDTO> {
    const response = await api.put<MovimentacaoDTO>(`/movimentacoes/${id}`, data);
    return response.data;
  }

  
  async checkout(id: number, valor?: number, observacoes?: string): Promise<MovimentacaoDTO> {
    const data: MovimentacaoUpdateDTO = {
      status: 'Finalizado',
    };
    if (valor !== undefined) data.valor = valor;
    if (observacoes !== undefined) data.observacoes = observacoes;
    
    return this.update(id, data);
  }

  
  async delete(id: number): Promise<void> {
    await api.delete(`/movimentacoes/${id}`);
  }
}

export default new MovimentacoesService();
