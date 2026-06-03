import api from './api';
import type { VagaDTO, VagaCreateDTO, VagaUpdateDTO } from '../types';

class VagasService {
  
  async getAll(): Promise<VagaDTO[]> {
    const response = await api.get<VagaDTO[]>('/vagas');
    return response.data;
  }

  
  async getById(id: number): Promise<VagaDTO> {
    const response = await api.get<VagaDTO>(`/vagas/${id}`);
    return response.data;
  }

  
  async create(data: VagaCreateDTO): Promise<VagaDTO> {
    const response = await api.post<VagaDTO>('/vagas', data);
    return response.data;
  }

  
  async update(id: number, data: VagaUpdateDTO): Promise<VagaDTO> {
    const response = await api.put<VagaDTO>(`/vagas/${id}`, data);
    return response.data;
  }

  
  async delete(id: number): Promise<void> {
    await api.delete(`/vagas/${id}`);
  }
}

export default new VagasService();
