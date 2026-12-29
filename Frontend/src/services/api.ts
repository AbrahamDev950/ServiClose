const API_URL = import.meta.env.VITE_API_URL

export async function apiGet<T>(endpoint: string): Promise<T> {
    const response = await fetch(`${API_URL}${endpoint}`)

    if (!response.ok) {
        throw new Error(`Error HTTP: ${response.status}`)
    }

    return response.json()
}

export async function apiPostForm<T>(endpoint: string, data: FormData): Promise<T> {
    const response = await fetch(`${API_URL}${endpoint}`, {
        method: 'POST',
        body: data,
    })

    if (!response.ok) {
        const body = await response.json().catch(() => null) as {
            detail?: string
            title?: string
            mensaje?: string
            errors?: Record<string, string[]>
        } | null
        const validationErrors = body?.errors
            ? Object.values(body.errors).flat().join(' ')
            : null
        throw new Error(
            body?.detail ?? body?.mensaje ?? validationErrors ?? body?.title ?? `Error HTTP: ${response.status}`,
        )
    }

    return response.json()
}