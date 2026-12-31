import { apiPostJson } from './api'

export interface SesionAdmin {
    token: string
    expiracion: string
}

interface RespuestaLogin {
    token: string
    expiracion: string
}

const claveSesion = 'serviclose-admin-session'

export function iniciarSesion(email: string, password: string): Promise<RespuestaLogin> {
    return apiPostJson<RespuestaLogin>('/api/cuentas/Login', {
        Email: email,
        Password: password,
    })
}

export function esAdministrador(token: string): boolean {
    try {
        const segmento = token.split('.')[1]
        if (!segmento) return false

        const base64 = segmento.replace(/-/g, '+').replace(/_/g, '/')
        const bytes = Uint8Array.from(
            atob(base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')),
            (caracter) => caracter.charCodeAt(0),
        )
        const claims = JSON.parse(new TextDecoder().decode(bytes)) as Record<string, unknown>
        const roles = Object.entries(claims)
            .filter(([claim]) =>
                claim === 'role' ||
                claim === 'roles' ||
                claim.endsWith('/role') ||
                claim.endsWith('/claims/role'),
            )
            .flatMap(([, value]) => Array.isArray(value) ? value : [value])

        return roles.includes('Admin')
    } catch {
        return false
    }
}

export function guardarSesionAdmin(sesion: SesionAdmin): void {
    sessionStorage.setItem(claveSesion, JSON.stringify(sesion))
}

export function obtenerSesionAdmin(): SesionAdmin | null {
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
            typeof sesion.expiracion !== 'string' ||
            Date.parse(sesion.expiracion) <= Date.now() ||
            !esAdministrador(sesion.token)
        ) {
            cerrarSesionAdmin()
            return null
        }

        return { token: sesion.token, expiracion: sesion.expiracion }
    } catch {
        cerrarSesionAdmin()
        return null
    }
}

export function cerrarSesionAdmin(): void {
    sessionStorage.removeItem(claveSesion)
}
