import { apiGet } from './api'
import type { Negocio } from '../types/negocio'

export function obtenerNegocios(): Promise<Negocio[]> {
    return apiGet<Negocio[]>('/api/Negocio')
}

export function obtenerNegocioPorId(id: number): Promise<Negocio> {
    return apiGet<Negocio>(`/api/Negocio/${id}`)
}