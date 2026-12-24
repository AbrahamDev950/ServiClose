export interface CategoriaNegocio {
    id: number
    nombre: string
}

export interface Negocio {
    id: number
    nombre: string
    descripcion: string
    email: string
    telefono: string
    website: string | null
    coverImagenUrl: string | null
    activo: boolean
    fechaCreacion: string
    fechaActualizacion: string | null
    categorias: CategoriaNegocio[]
}