import { useEffect, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Link, Navigate, Outlet, Route, Routes, useNavigate } from 'react-router-dom'
import { obtenerCategorias } from './services/categoriaService'
import type { Categoria } from './types/categoria'
import { obtenerNegocios } from './services/negocioService'
import type { Negocio } from './types/negocio'
import {
    cerrarSesion,
    guardarSesion,
    iniciarSesion,
    obtenerSesion,
    registrarUsuario,
} from './services/authService'
import type { RolSesion, Sesion } from './services/authService'
import NegocioCard from './components/negocios/NegocioCard'
import NegocioCrear from './components/negocios/NegocioCrear'
import NegocioDetalle from './components/negocios/NegocioDetalle'
import NegociosAdministrar from './components/negocios/NegociosAdministrar'
import CategoriasAdministrar from './components/categorias/CategoriasAdministrar'
import './App.css'

interface InicioProps {
    sesion: Sesion | null
    onCambiarSesion: (sesion: Sesion | null) => void
}

function Inicio({ sesion, onCambiarSesion }: InicioProps) {
    const navigate = useNavigate()
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [negocios, setNegocios] = useState<Negocio[]>([])
    const [errorNegocios, setErrorNegocios] = useState<string | null>(null)
    const [error, setError] = useState<string | null>(null)
    const [cargando, setCargando] = useState(true)
    const [texto, setTexto] = useState('')
    const [seleccionada, setSeleccionada] = useState<Categoria['id'] | null>(null)
    const [modoAcceso, setModoAcceso] = useState<'login' | 'registro' | null>(null)
    const [email, setEmail] = useState('')
    const [password, setPassword] = useState('')
    const [errorAcceso, setErrorAcceso] = useState<string | null>(null)
    const [accediendo, setAccediendo] = useState(false)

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

    useEffect(() => {
        if (!modoAcceso) return

        const frame = window.requestAnimationFrame(() => {
            document.getElementById('acceso-email')?.focus({ preventScroll: true })
        })
        return () => window.cancelAnimationFrame(frame)
    }, [modoAcceso])

    const busqueda = texto.trim().toLowerCase()
    const visibles = negocios.filter((negocio) => {
        const contenido = [
            negocio.nombre,
            negocio.descripcion,
            ...negocio.categorias.map((categoria) => categoria.nombre),
        ].join(' ').toLowerCase()

        return contenido.includes(busqueda) &&
            (seleccionada === null || negocio.categorias.some((categoria) => categoria.id === seleccionada))
    })

    async function manejarAcceso(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        if (!modoAcceso) return

        setAccediendo(true)
        setErrorAcceso(null)
        try {
            const nuevaSesion = modoAcceso === 'registro'
                ? await registrarUsuario(email, password)
                : await iniciarSesion(email, password)

            guardarSesion(nuevaSesion)
            onCambiarSesion(nuevaSesion)
            setEmail('')
            setPassword('')
            setModoAcceso(null)
            navigate(nuevaSesion.rol === 'Admin' ? '/admin' : '/', { replace: true })
        } catch (error) {
            setErrorAcceso(error instanceof Error ? error.message : 'No se pudo completar el acceso.')
        } finally {
            setAccediendo(false)
        }
    }

    function salir() {
        cerrarSesion()
        onCambiarSesion(null)
        setErrorAcceso(null)
        setModoAcceso(null)
    }

    function abrirFormularioAcceso(modo: 'login' | 'registro') {
        setErrorAcceso(null)
        setModoAcceso(modo)
        window.scrollTo({ top: 0, behavior: 'smooth' })
    }

    if (sesion?.rol === 'Admin') return <Navigate to="/admin" replace />

    return (
        <>
            <header className="encabezado">
                <div className="ancho encabezado-contenido">
                    <Link to="/" className="marca">ServiClose</Link>
                    {sesion ? (
                        <div className="sesion-usuario">
                            <span>Usuario registrado</span>
                            <button type="button" className="menu-cerrar-sesion" onClick={salir}>
                                Cerrar sesión
                            </button>
                        </div>
                    ) : (
                        <div className="menu-funciones">
                            <button
                                type="button"
                                className="menu-acceso"
                                aria-expanded={modoAcceso !== null}
                                aria-controls="formulario-acceso"
                                onClick={() => {
                                    setErrorAcceso(null)
                                    setModoAcceso((actual) => actual ? null : 'login')
                                }}
                            >
                                {modoAcceso ? 'Cerrar' : 'Iniciar sesión'}
                            </button>
                            {modoAcceso && (
                                <form
                                    id="formulario-acceso"
                                    className="menu-login"
                                    onSubmit={manejarAcceso}
                                >
                                    <h2>{modoAcceso === 'registro' ? 'Crear cuenta' : 'Iniciar sesión'}</h2>
                                    <label htmlFor="acceso-email">Correo electrónico</label>
                                    <input
                                        id="acceso-email"
                                        type="email"
                                        autoComplete="username"
                                        required
                                        value={email}
                                        onChange={(event) => setEmail(event.target.value)}
                                    />
                                    <label htmlFor="acceso-password">Contraseña</label>
                                    <input
                                        id="acceso-password"
                                        type="password"
                                        autoComplete={modoAcceso === 'registro' ? 'new-password' : 'current-password'}
                                        required
                                        value={password}
                                        onChange={(event) => setPassword(event.target.value)}
                                    />
                                    {errorAcceso && <p className="error" role="alert">{errorAcceso}</p>}
                                    <button type="submit" disabled={accediendo}>
                                        {accediendo
                                            ? 'Procesando...'
                                            : modoAcceso === 'registro' ? 'Crear cuenta' : 'Entrar'}
                                    </button>
                                    <button
                                        type="button"
                                        className="menu-cambiar-modo"
                                        onClick={() => {
                                            setErrorAcceso(null)
                                            setModoAcceso(modoAcceso === 'registro' ? 'login' : 'registro')
                                        }}
                                    >
                                        {modoAcceso === 'registro'
                                            ? 'Ya tengo una cuenta'
                                            : 'Crear una cuenta nueva'}
                                    </button>
                                </form>
                            )}
                        </div>
                    )}
                </div>
            </header>

            <main className="ancho explorador">
                <div
                    className={`explorador-contenido${sesion ? '' : ' contenido-difuminado'}`}
                    aria-hidden={!sesion}
                    inert={!sesion}
                >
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
                            onChange={(event) => setTexto(event.target.value)}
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
                </div>

                {!sesion && (
                    <section className="invitacion-registro" aria-labelledby="invitacion-titulo">
                        <div className="invitacion-registro-tarjeta">
                            <p className="portada-etiqueta">Una comunidad más cerca</p>
                            <h2 id="invitacion-titulo">Regístrate para descubrir negocios locales</h2>
                            <p>Únete gratis para ver servicios, conocer sus detalles y contactar negocios de tu zona.</p>
                            <button
                                type="button"
                                onClick={() => abrirFormularioAcceso('registro')}
                            >
                                Crear cuenta gratis
                            </button>
                            <button
                                type="button"
                                className="invitacion-iniciar-sesion"
                                onClick={() => abrirFormularioAcceso('login')}
                            >
                                Ya tengo una cuenta
                            </button>
                        </div>
                    </section>
                )}
            </main>
        </>
    )
}

interface RutaProtegidaProps {
    sesion: Sesion | null
    rolesPermitidos: RolSesion[]
    children: ReactNode
}

function RutaProtegida({ sesion, rolesPermitidos, children }: RutaProtegidaProps) {
    return sesion && rolesPermitidos.includes(sesion.rol)
        ? children
        : <Navigate to="/" replace />
}

interface LayoutAdministradorProps {
    sesion: Sesion | null
    onCambiarSesion: (sesion: Sesion | null) => void
}

function LayoutAdministrador({ sesion, onCambiarSesion }: LayoutAdministradorProps) {
    if (sesion?.rol !== 'Admin') return <Navigate to="/" replace />

    function salir() {
        cerrarSesion()
        onCambiarSesion(null)
    }

    return (
        <>
            <header className="encabezado">
                <div className="ancho encabezado-contenido admin-encabezado">
                    <Link to="/admin" className="marca">ServiClose · Administración</Link>
                    <nav className="admin-navegacion" aria-label="Panel de administración">
                        <Link to="/admin">Panel</Link>
                        <Link to="/negocios/administrar">Negocios</Link>
                        <Link to="/categorias/administrar">Categorías</Link>
                        <button type="button" onClick={salir}>Cerrar sesión</button>
                    </nav>
                </div>
            </header>
            <Outlet />
        </>
    )
}

function PanelAdministrador() {
    return (
        <main className="ancho panel-administrador">
            <p className="admin-etiqueta">Panel de control</p>
            <h1>Administración de ServiClose</h1>
            <p>Gestiona los negocios y las categorías que aparecen en la plataforma.</p>
            <div className="panel-admin-opciones">
                <Link to="/negocios/administrar">
                    <h2>Administrar negocios</h2>
                    <p>Agrega, edita y controla los negocios publicados.</p>
                </Link>
                <Link to="/categorias/administrar">
                    <h2>Administrar categorías</h2>
                    <p>Crea y mantén las categorías que organizan los negocios.</p>
                </Link>
            </div>
        </main>
    )
}

function App() {
    const [sesion, setSesion] = useState<Sesion | null>(() => obtenerSesion())

    useEffect(() => {
        if (!sesion) return

        const tiempoRestante = Date.parse(sesion.expiracion) - Date.now()
        const timeout = window.setTimeout(() => {
            cerrarSesion()
            setSesion(null)
        }, Math.max(tiempoRestante, 0))

        return () => window.clearTimeout(timeout)
    }, [sesion])

    return (
        <Routes>
            <Route
                path="/"
                element={<Inicio sesion={sesion} onCambiarSesion={setSesion} />}
            />
            <Route element={<LayoutAdministrador sesion={sesion} onCambiarSesion={setSesion} />}>
                <Route path="/admin" element={<PanelAdministrador />} />
                <Route path="/negocios/nuevo" element={<NegocioCrear />} />
                <Route path="/negocios/administrar" element={<NegociosAdministrar />} />
                <Route path="/categorias/administrar" element={<CategoriasAdministrar />} />
            </Route>
            <Route
                path="/negocios/:id"
                element={
                    <RutaProtegida sesion={sesion} rolesPermitidos={['UsuarioRegistrado', 'Admin']}>
                        <NegocioDetalle />
                    </RutaProtegida>
                }
            />
            <Route path="/negocios" element={<h1>Negocios</h1>} />
            <Route path="/categorias/:id" element={<h1>Categoría</h1>} />
            <Route path="*" element={<h1>Página no encontrada</h1>} />
        </Routes>
    )
}

export default App
