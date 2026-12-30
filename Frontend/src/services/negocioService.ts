import { apiDelete, apiGet, apiPatchForm, apiPostForm, apiPutForm } from './api'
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

export interface DatosActualizacionNegocio extends DatosCreacionNegocio {
    activo: boolean
}

export function obtenerNegocios(): Promise<Negocio[]> {
    return apiGet<Negocio[]>('/api/Negocio')
}

export function obtenerNegocioPorId(id: number): Promise<Negocio> {
    return apiGet<Negocio>(`/api/Negocio/${id}`)
}

export function crearNegocio(datos: DatosCreacionNegocio): Promise<Negocio> {
    return apiPostForm<Negocio>('/api/Negocio', crearFormulario(datos))
}

export function actualizarNegocio(id: number, datos: DatosActualizacionNegocio): Promise<void> {
    const formData = crearFormulario(datos, 'CoverImagenUrl')
    formData.append('Activo', String(datos.activo))
    return apiPutForm(`/api/Negocio/${id}`, formData)
}

export function actualizarEstadoNegocio(id: number, activo: boolean): Promise<void> {
    const formData = new FormData()
    formData.append('Activo', String(activo))
    return apiPatchForm(`/api/Negocio/${id}`, formData)
}

export function eliminarNegocio(id: number): Promise<void> {
    return apiDelete(`/api/Negocio/${id}`)
}

function crearFormulario(datos: DatosCreacionNegocio, campoImagen = 'CoverImagen'): FormData {
    const formData = new FormData()
    formData.append('Nombre', datos.nombre)
    formData.append('Descripcion', datos.descripcion)
    formData.append('Email', datos.email)
    formData.append('Telefono', datos.telefono)
    formData.append('CategoriaIds', JSON.stringify(datos.categoriaIds))
    if (datos.website) formData.append('Website', datos.website)
    if (datos.coverImagen) formData.append(campoImagen, datos.coverImagen)
    return formData
}