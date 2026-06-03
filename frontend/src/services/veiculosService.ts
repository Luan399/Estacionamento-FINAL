import api from './api';
import type { VeiculoDTO, VeiculoCreateDTO, VeiculoUpdateDTO } from '../types';

class VeiculosService {
  
  async getAll(): Promise<VeiculoDTO[]> {
    const response = await api.get<VeiculoDTO[]>('/veiculos');
    return response.data;
  }

  
  async getById(id: number): Promise<VeiculoDTO> {
    const response = await api.get<VeiculoDTO>(`/veiculos/${id}`);
    return response.data;
  }


  async getByPlaca(placa: string): Promise<VeiculoDTO> {
    const response = await api.get<VeiculoDTO>(`/veiculos/placa/${placa}`);
    return response.data;
  }

  
  async create(data: VeiculoCreateDTO): Promise<VeiculoDTO> {
    const response = await api.post<VeiculoDTO>('/veiculos', data);
    return response.data;
  }

  
  async update(id: number, data: VeiculoUpdateDTO): Promise<VeiculoDTO> {
    const response = await api.put<VeiculoDTO>(`/veiculos/${id}`, data);
    return response.data;
  }


  async delete(id: number): Promise<void> {
    await api.delete(`/veiculos/${id}`);
  }
}

export default new VeiculosService();
