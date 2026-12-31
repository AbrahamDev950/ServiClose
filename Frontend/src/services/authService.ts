import { apiPostJson } from './api'

export type RolSesion = 'Admin' | 'UsuarioRegistrado'

export interface Sesion {
    token: string
    expiracion: string
    rol: RolSesion
}

interface RespuestaToken {
    token: string
    expiracion: string
}

const claveSesion = 'serviclose-admin-session'

export async function iniciarSesion(email: string, password: string): Promise<Sesion> {
    const respuesta = await apiPostJson<RespuestaToken>('/api/cuentas/Login', {
        Email: email,
        Password: password,
    })
    return crearSesion(respuesta)
}

export async function registrarUsuario(email: string, password: string): Promise<Sesion> {
    const respuesta = await apiPostJson<RespuestaToken>('/api/cuentas/Crear', {
        Email: email,
        Password: password,
    })
    return crearSesion(respuesta)
}

export function crearSesion(respuesta: RespuestaToken): Sesion {
    const expiracion = Date.parse(respuesta.expiracion)
    const rol = obtenerRol(respuesta.token)

    if (
        !respuesta.token ||
        !Number.isFinite(expiracion) ||
        expiracion <= Date.now() ||
        !rol
    ) {
        throw new Error('La cuenta no tiene un rol válido o la sesión ya expiró.')
    }

    const claims = obtenerClaims(respuesta.token)
    const expiraToken = claims?.exp
    if (typeof expiraToken !== 'number' || expiraToken * 1000 <= Date.now()) {
        throw new Error('La sesión recibida no es válida o ya expiró.')
    }

    return {
        token: respuesta.token,
        expiracion: new Date(Math.min(expiracion, expiraToken * 1000)).toISOString(),
        rol,
    }
}

export function obtenerSesion(): Sesion | null {
    const guardada = sessionStorage.getItem(claveSesion)
    if (!guardada) return null

    try {
        const sesion: unknown = JSON.parse(guardada)
        if (
            typeof sesion !== 'object' ||
            sesion === null ||
            !('token' in sesion) ||
            typeof sesion.token !== 'string' ||
            !('expiracion' in sesion) ||
            typeof sesion.expiracion !== 'string'
        ) {
            throw new Error('La sesión guardada no es válida.')
        }

        return crearSesion({ token: sesion.token, expiracion: sesion.expiracion })
    } catch {
        cerrarSesion()
        return null
    }
}

export function guardarSesion(sesion: Sesion): void {
    sessionStorage.setItem(claveSesion, JSON.stringify(sesion))
}

export function cerrarSesion(): void {
    sessionStorage.removeItem(claveSesion)
}

function obtenerRol(token: string): RolSesion | null {
    const claims = obtenerClaims(token)
    if (!claims) return null

    const roles = Object.entries(claims)
        .filter(([claim]) =>
            claim === 'role' ||
            claim === 'roles' ||
            claim.endsWith('/role') ||
            claim.endsWith('/claims/role'),
        )
        .flatMap(([, value]) => Array.isArray(value) ? value : [value])
        .filter((value): value is string => typeof value === 'string')

    if (roles.includes('Admin')) return 'Admin'
    if (roles.includes('UsuarioRegistrado')) return 'UsuarioRegistrado'
    return null
}

function obtenerClaims(token: string): Record<string, unknown> | null {
    try {
        const segmento = token.split('.')[1]
        if (!segmento) return null

        const base64 = segmento.replace(/-/g, '+').replace(/_/g, '/')
        const bytes = Uint8Array.from(
            atob(base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')),
            (caracter) => caracter.charCodeAt(0),
        )
        const claims: unknown = JSON.parse(new TextDecoder().decode(bytes))
        return typeof claims === 'object' && claims !== null
            ? claims as Record<string, unknown>
            : null
    } catch {
        return null
    }
}
