import api from './api';
import type { UsuarioDTO, UsuarioCreateDTO, UsuarioUpdateDTO } from '../types';

class UsuariosService {
  
  async getAll(): Promise<UsuarioDTO[]> {
    const response = await api.get<UsuarioDTO[]>('/usuarios');
    return response.data;
  }

  
  async getById(id: number): Promise<UsuarioDTO> {
    const response = await api.get<UsuarioDTO>(`/usuarios/${id}`);
    return response.data;
  }

  
  async create(data: UsuarioCreateDTO): Promise<UsuarioDTO> {
    const response = await api.post<UsuarioDTO>('/usuarios', data);
    return response.data;
  }

  
  async update(id: number, data: UsuarioUpdateDTO): Promise<UsuarioDTO> {
    const response = await api.put<UsuarioDTO>(`/usuarios/${id}`, data);
    return response.data;
  }

  
  async delete(id: number): Promise<void> {
    await api.delete(`/usuarios/${id}`);
  }
}

export default new UsuariosService();
