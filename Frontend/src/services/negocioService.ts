import { apiGet, apiPostForm } from './api'
import type { Negocio } from '../types/negocio'

export interface DatosCreacionNegocio {
    nombre: string
    descripcion: string
    email: string
    telefono: string
    website: string
    categoriaIds: number[]
    coverImagen?: File
}

export function obtenerNegocios(): Promise<Negocio[]> {
    return apiGet<Negocio[]>('/api/Negocio')
}

export function obtenerNegocioPorId(id: number): Promise<Negocio> {
    return apiGet<Negocio>(`/api/Negocio/${id}`)
}

export function crearNegocio(datos: DatosCreacionNegocio): Promise<Negocio> {
    const formData = new FormData()
    formData.append('Nombre', datos.nombre)
    formData.append('Descripcion', datos.descripcion)
    formData.append('Email', datos.email)
    formData.append('Telefono', datos.telefono)
    formData.append('CategoriaIds', JSON.stringify(datos.categoriaIds))
    if (datos.website) formData.append('Website', datos.website)
    if (datos.coverImagen) formData.append('CoverImagen', datos.coverImagen)

    return apiPostForm<Negocio>('/api/Negocio', formData)
}