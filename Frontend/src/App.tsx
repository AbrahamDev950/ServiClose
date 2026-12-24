import { Routes, Route } from 'react-router-dom'
import { useEffect, useState } from 'react'
import { obtenerCategorias } from './services/categoriaService'
import type { Categoria } from './types/categoria'
import './App.css'

function Inicio() {
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        obtenerCategorias()
            .then(setCategorias)
            .catch((error: Error) => setError(error.message))
    }, [])

    return (
        <div>
            <h1>Inicio ServiClose</h1>

            <h2>Categorías</h2>

            {error && <p>Error: {error}</p>}

            {categorias.map((categoria) => (
                <p key={categoria.id}>{categoria.nombre}</p>
            ))}
        </div>
    )
}

function App() {
    return (
        <Routes>
            <Route path="/" element={<Inicio />} />
            <Route path="/negocios" element={<h1>Negocios</h1>} />
            <Route path="/categorias/:id" element={<h1>Categoría</h1>} />
            <Route path="/negocios/:id" element={<h1>Detalle del negocio</h1>} />
            <Route path="*" element={<h1>Página no encontrada</h1>} />
        </Routes>
    )
}

export default App