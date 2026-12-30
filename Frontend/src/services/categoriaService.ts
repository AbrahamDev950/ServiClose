import { apiDelete, apiGet, apiPatchJson, apiPostJson, apiPutJson } from './api'
import type { Categoria } from '../types/categoria'

export interface DatosCategoria {
    nombre: string
    descripcion: string
}

export function obtenerCategorias(): Promise<Categoria[]> {
    return apiGet<Categoria[]>('/api/Categoria')
}

export function crearCategoria(datos: DatosCategoria): Promise<Categoria> {
    return apiPostJson<Categoria>('/api/Categoria', {
        Nombre: datos.nombre,
        Descripcion: datos.descripcion,
    })
}

export function actualizarCategoria(id: number, datos: DatosCategoria & { activo: boolean }): Promise<Categoria> {
    return apiPutJson<Categoria>(`/api/Categoria/${id}`, {
        Nombre: datos.nombre,
        Descripcion: datos.descripcion,
        Activo: datos.activo,
    })
}

export function actualizarEstadoCategoria(id: number, activo: boolean): Promise<Categoria> {
    return apiPatchJson<Categoria>(`/api/Categoria/${id}`, { Activo: activo })
}

export function eliminarCategoria(id: number): Promise<void> {
    return apiDelete(`/api/Categoria/${id}`)
}