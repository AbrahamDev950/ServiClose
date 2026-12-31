import { Routes, Route, Link } from 'react-router-dom'
import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { obtenerCategorias } from './services/categoriaService'
import type { Categoria } from './types/categoria'
import { obtenerNegocios } from './services/negocioService'
import type { Negocio } from './types/negocio'
import {
    cerrarSesionAdmin,
    esAdministrador,
    guardarSesionAdmin,
    iniciarSesion,
    obtenerSesionAdmin,
} from './services/authService'
import type { SesionAdmin } from './services/authService'
import NegocioCard from './components/negocios/NegocioCard'
import NegocioCrear from './components/negocios/NegocioCrear'
import NegocioDetalle from './components/negocios/NegocioDetalle'
import NegociosAdministrar from './components/negocios/NegociosAdministrar'
import CategoriasAdministrar from './components/categorias/CategoriasAdministrar'
import './App.css'

function Inicio() {
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [negocios, setNegocios] = useState<Negocio[]>([])
    const [errorNegocios, setErrorNegocios] = useState<string | null>(null)
    const [error, setError] = useState<string | null>(null)
    const [cargando, setCargando] = useState(true)
    const [texto, setTexto] = useState('')
    const [seleccionada, setSeleccionada] = useState<Categoria['id'] | null>(null)
    const [sesionAdmin, setSesionAdmin] = useState<SesionAdmin | null>(() => obtenerSesionAdmin())
    const [email, setEmail] = useState('')
    const [password, setPassword] = useState('')
    const [errorLogin, setErrorLogin] = useState<string | null>(null)
    const [iniciandoSesion, setIniciandoSesion] = useState(false)

    useEffect(() => {
        Promise.all([
            obtenerCategorias()
                .then(setCategorias)
                .catch((error: Error) => setError(error.message)),
            obtenerNegocios()
                .then(setNegocios)
                .catch((error: Error) => setErrorNegocios(error.message)),
        ]).finally(() => setCargando(false))
    }, [])

    const busqueda = texto.trim().toLowerCase()
    const visibles = negocios.filter((negocio) => {
        const contenido = [
            negocio.nombre,
            negocio.descripcion,
            ...negocio.categorias.map((c) => c.nombre),
        ].join(' ').toLowerCase()

        return contenido.includes(busqueda) &&
            (seleccionada === null || negocio.categorias.some((c) => c.id === seleccionada))
    })

    async function manejarLogin(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        setIniciandoSesion(true)
        setErrorLogin(null)

        try {
            const sesion = await iniciarSesion(email, password)
            if (!esAdministrador(sesion.token)) {
                cerrarSesionAdmin()
                setErrorLogin('La cuenta no tiene permisos de administrador.')
                return
            }

            guardarSesionAdmin(sesion)
            setSesionAdmin(sesion)
            setEmail('')
            setPassword('')
        } catch (error) {
            setErrorLogin(error instanceof Error ? error.message : 'No se pudo iniciar sesión.')
        } finally {
            setIniciandoSesion(false)
        }
    }

    function manejarCerrarSesion() {
        cerrarSesionAdmin()
        setSesionAdmin(null)
        setErrorLogin(null)
    }

    return (
        <>
            <header className="encabezado">
                <div className="ancho encabezado-contenido">
                    <Link to="/" className="marca">ServiClose</Link>
                    <details className="menu-funciones">
                        <summary>{sesionAdmin ? 'Funciones' : 'Iniciar sesión'}</summary>
                        {sesionAdmin ? (
                            <div className="menu-funciones-opciones">
                                <nav aria-label="Funciones">
                                    <Link to="/negocios/administrar">Administrar negocios</Link>
                                    <Link to="/categorias/administrar">Administrar categorías</Link>
                                </nav>
                                <button
                                    type="button"
                                    className="menu-cerrar-sesion"
                                    onClick={manejarCerrarSesion}
                                >
                                    Cerrar sesión
                                </button>
                            </div>
                        ) : (
                            <form className="menu-login" onSubmit={manejarLogin}>
                                <label htmlFor="login-email">Correo electrónico</label>
                                <input
                                    id="login-email"
                                    type="email"
                                    autoComplete="username"
                                    required
                                    value={email}
                                    onChange={(event) => setEmail(event.target.value)}
                                />
                                <label htmlFor="login-password">Contraseña</label>
                                <input
                                    id="login-password"
                                    type="password"
                                    autoComplete="current-password"
                                    required
                                    value={password}
                                    onChange={(event) => setPassword(event.target.value)}
                                />
                                {errorLogin && <p className="error" role="alert">{errorLogin}</p>}
                                <button type="submit" disabled={iniciandoSesion}>
                                    {iniciandoSesion ? 'Ingresando...' : 'Entrar'}
                                </button>
                            </form>
                        )}
                    </details>
                </div>
            </header>

            <main className="ancho">
                <section className="portada">
                    <p className="portada-etiqueta">Explora tu barrio</p>
                    <h1>Encuentra lo que necesitas, cerca de ti.</h1>
                    <p>Busca servicios y negocios locales.</p>
                    <input
                        type="search"
                        className="buscador"
                        aria-label="¿Qué necesitas?"
                        placeholder="¿Qué necesitas? Ej. plomería, veterinaria, limpieza"
                        value={texto}
                        onChange={(e) => setTexto(e.target.value)}
                    />
                </section>

                {cargando ? (
                    <section className="carga-inicial" role="status" aria-live="polite">
                        <span className="carga-spinner" aria-hidden="true" />
                        <h2>Cargando servicios...</h2>
                        <p>El servidor puede tardar unos segundos en iniciar.</p>
                    </section>
                ) : (
                    <>
                        {error && <p className="error">Error: {error}</p>}
                        <div className="filtros">
                            <button
                                type="button"
                                aria-pressed={seleccionada === null}
                                onClick={() => setSeleccionada(null)}
                            >
                                Todos
                            </button>
                            {categorias.map((categoria) => (
                                <button
                                    type="button"
                                    key={categoria.id}
                                    aria-pressed={seleccionada === categoria.id}
                                    onClick={() => setSeleccionada(categoria.id)}
                                >
                                    {categoria.nombre}
                                </button>
                            ))}
                        </div>

                        <div className="resultados">
                            <section>
                                <h2>Servicios cerca de ti</h2>
                                <p className="conteo">{visibles.length} resultados</p>
                                {errorNegocios && <p className="error">Error: {errorNegocios}</p>}
                                <div className="lista">
                                    {visibles.map((negocio) => (
                                        <NegocioCard key={negocio.id} negocio={negocio} />
                                    ))}
                                </div>
                            </section>
                        </div>
                    </>
                )}
            </main>
        </>
    )
}

function App() {
    return (
        <Routes>
            <Route path="/" element={<Inicio />} />
            <Route path="/negocios/nuevo" element={<NegocioCrear />} />
            <Route path="/negocios/administrar" element={<NegociosAdministrar />} />
            <Route path="/categorias/administrar" element={<CategoriasAdministrar />} />
            <Route path="/negocios" element={<h1>Negocios</h1>} />
            <Route path="/categorias/:id" element={<h1>Categoría</h1>} />
            <Route path="/negocios/:id" element={<NegocioDetalle />} />
            <Route path="*" element={<h1>Página no encontrada</h1>} />
        </Routes>
    )
}

export default App