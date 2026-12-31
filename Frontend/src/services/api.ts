const API_URL = import.meta.env.VITE_API_URL

export async function apiGet<T>(endpoint: string): Promise<T> {
    const response = await fetch(`${API_URL}${endpoint}`)

    if (!response.ok) {
        throw new Error(`Error HTTP: ${response.status}`)
    }

    return response.json()
}

export async function apiPostForm<T>(endpoint: string, data: FormData): Promise<T> {
    const response = await apiFormRequest(endpoint, 'POST', data)

    return response.json()
}

export async function apiPostJson<T>(endpoint: string, data: unknown): Promise<T> {
    return apiJsonRequest<T>(endpoint, 'POST', data)
}

export async function apiPutJson<T>(endpoint: string, data: unknown): Promise<T> {
    return apiJsonRequest<T>(endpoint, 'PUT', data)
}

export async function apiPatchJson<T>(endpoint: string, data: unknown): Promise<T> {
    return apiJsonRequest<T>(endpoint, 'PATCH', data)
}

export async function apiPutForm(endpoint: string, data: FormData): Promise<void> {
    await apiFormRequest(endpoint, 'PUT', data)
}

export async function apiPatchForm(endpoint: string, data: FormData): Promise<void> {
    await apiFormRequest(endpoint, 'PATCH', data)
}

export async function apiDelete(endpoint: string): Promise<void> {
    const response = await fetch(`${API_URL}${endpoint}`, { method: 'DELETE' })
    if (!response.ok) throw await crearErrorApi(response)
}

async function apiFormRequest(endpoint: string, method: 'POST' | 'PUT' | 'PATCH', data: FormData) {
    const response = await fetch(`${API_URL}${endpoint}`, { method, body: data })
    if (!response.ok) throw await crearErrorApi(response)
    return response
}

async function apiJsonRequest<T>(endpoint: string, method: 'POST' | 'PUT' | 'PATCH', data: unknown): Promise<T> {
    const response = await fetch(`${API_URL}${endpoint}`, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data),
    })
    if (!response.ok) throw await crearErrorApi(response)
    return response.json()
}

async function crearErrorApi(response: Response): Promise<Error> {
    const texto = await response.text()
    type ErrorBody = {
        detail?: string
        title?: string
        mensaje?: string
        errors?: Record<string, string[]>
    }
    let body: ErrorBody | string
    try {
        body = JSON.parse(texto) as ErrorBody | string
    } catch {
        return new Error(texto || `Error HTTP: ${response.status}`)
    }
    if (typeof body === 'string') return new Error(body)

    const validationErrors = body?.errors
        ? Object.values(body.errors).flat().join(' ')
        : null
    return new Error(
        body?.detail ?? body?.mensaje ?? validationErrors ?? body?.title ?? `Error HTTP: ${response.status}`,
    )
}