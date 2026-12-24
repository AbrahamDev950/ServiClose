import { apiGet } from './api'
import type { Categoria } from '../types/categoria'

export function obtenerCategorias(): Promise<Categoria[]> {
    return apiGet<Categoria[]>('/api/Categoria')
}