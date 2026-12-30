import { useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import {
    actualizarCategoria,
    actualizarEstadoCategoria,
    crearCategoria,
    eliminarCategoria,
    obtenerCategorias,
} from '../../services/categoriaService'
import type { Categoria } from '../../types/categoria'
import './CategoriasAdministrar.css'

function CategoriasAdministrar() {
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [editando, setEditando] = useState<Categoria | null>(null)
    const [formularioAbierto, setFormularioAbierto] = useState(false)
    const [cargando, setCargando] = useState(true)
    const [guardando, setGuardando] = useState(false)
    const [ocupadoId, setOcupadoId] = useState<number | null>(null)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        obtenerCategorias()
            .then(setCategorias)
            .catch((error: Error) => setError(error.message))
            .finally(() => setCargando(false))
    }, [])

    function comenzarCreacion() {
        setError(null)
        setEditando(null)
        setFormularioAbierto(true)
    }

    function comenzarEdicion(categoria: Categoria) {
        setError(null)
        setEditando(categoria)
        setFormularioAbierto(true)
    }

    async function guardarCategoria(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        setError(null)
        const formulario = event.currentTarget
        if (!formulario.reportValidity()) return

        const datos = new FormData(formulario)
        setGuardando(true)
        try {
            if (editando) {
                const actualizada = await actualizarCategoria(editando.id, {
                    nombre: String(datos.get('Nombre')),
                    descripcion: String(datos.get('Descripcion')),
                    activo: datos.get('Activo') === 'on',
                })
                setCategorias((actuales) => actuales.map((categoria) => (
                    categoria.id === actualizada.id ? actualizada : categoria
                )))
            } else {
                const nueva = await crearCategoria({
                    nombre: String(datos.get('Nombre')),
                    descripcion: String(datos.get('Descripcion')),
                })
                setCategorias((actuales) => [...actuales, nueva])
            }
            setFormularioAbierto(false)
            setEditando(null)
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo guardar la categoría.')
        } finally {
            setGuardando(false)
        }
    }

    async function cambiarEstado(categoria: Categoria) {
        setError(null)
        setOcupadoId(categoria.id)
        try {
            const actualizada = await actualizarEstadoCategoria(categoria.id, !categoria.activo)
            setCategorias((actuales) => actuales.map((actual) => (
                actual.id === actualizada.id ? actualizada : actual
            )))
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo cambiar el estado de la categoría.')
        } finally {
            setOcupadoId(null)
        }
    }

    async function borrarCategoria(categoria: Categoria) {
        if (!window.confirm(`¿Eliminar permanentemente la categoría "${categoria.nombre}"?`)) return
        setError(null)
        setOcupadoId(categoria.id)
        try {
            await eliminarCategoria(categoria.id)
            setCategorias((actuales) => actuales.filter((actual) => actual.id !== categoria.id))
            if (editando?.id === categoria.id) {
                setEditando(null)
                setFormularioAbierto(false)
            }
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo eliminar la categoría.')
        } finally {
            setOcupadoId(null)
        }
    }

    return (
        <>
            <header className="encabezado">
                <div className="ancho encabezado-contenido">
                    <Link to="/" className="marca">ServiClose</Link>
                    <Link to="/" className="boton-agregar">Volver a explorar</Link>
                </div>
            </header>
            <main className="categorias-admin-ancho">
                <div className="categorias-admin-titulo">
                    <div>
                        <p className="categorias-admin-etiqueta">Panel de control</p>
                        <h1>Administrar categorías</h1>
                        <p>Crea y mantén las categorías que organizan los negocios.</p>
                    </div>
                    <button className="categorias-admin-crear" type="button" onClick={comenzarCreacion}>
                        Agregar categoría
                    </button>
                </div>

                {error && <p className="categorias-admin-error" role="alert">{error}</p>}

                {formularioAbierto && (
                    <section className="categorias-admin-editor" aria-labelledby="categorias-admin-editor-titulo">
                        <div className="categorias-admin-editor-cabecera">
                            <h2 id="categorias-admin-editor-titulo">
                                {editando ? 'Editar categoría' : 'Nueva categoría'}
                            </h2>
                            <button
                                type="button"
                                className="categorias-admin-cerrar"
                                onClick={() => {
                                    setFormularioAbierto(false)
                                    setEditando(null)
                                }}
                            >
                                Cancelar
                            </button>
                        </div>
                        <form
                            className="categorias-admin-formulario"
                            key={editando?.id ?? 'nueva'}
                            onSubmit={guardarCategoria}
                        >
                            <label>
                                Nombre
                                <input
                                    name="Nombre"
                                    required
                                    minLength={3}
                                    maxLength={50}
                                    pattern="^\S+(?: \S+)*$"
                                    title="Usa entre 3 y 50 caracteres, sin espacios al inicio, al final ni consecutivos."
                                    defaultValue={editando?.nombre ?? ''}
                                />
                            </label>
                            <label>
                                Descripción
                                <textarea
                                    name="Descripcion"
                                    required
                                    minLength={10}
                                    maxLength={300}
                                    rows={4}
                                    title="Usa entre 10 y 300 caracteres, sin espacios al inicio, al final ni consecutivos."
                                    defaultValue={editando?.descripcion ?? ''}
                                    onChange={(event) => {
                                        const value = event.currentTarget.value
                                        event.currentTarget.setCustomValidity(
                                            value && !/^\S+(?: \S+)*$/.test(value)
                                                ? 'La descripción no puede tener espacios al inicio, al final ni espacios consecutivos.'
                                                : '',
                                        )
                                    }}
                                />
                            </label>
                            {editando && (
                                <label className="categorias-admin-activo">
                                    <input name="Activo" type="checkbox" defaultChecked={editando.activo} />
                                    Categoría activa
                                </label>
                            )}
                            <button className="categorias-admin-guardar" type="submit" disabled={guardando}>
                                {guardando ? 'Guardando...' : editando ? 'Guardar cambios' : 'Crear categoría'}
                            </button>
                        </form>
                    </section>
                )}

                <section className="categorias-admin-listado" aria-label="Categorías registradas">
                    {cargando ? (
                        <p className="categorias-admin-vacio" role="status">Cargando categorías...</p>
                    ) : categorias.length === 0 ? (
                        <p className="categorias-admin-vacio">Todavía no hay categorías registradas.</p>
                    ) : categorias.map((categoria) => (
                        <article className="categorias-admin-item" key={categoria.id}>
                            <div className="categorias-admin-info">
                                <h2>{categoria.nombre}</h2>
                                <p>{categoria.descripcion || 'Sin descripción'}</p>
                                <span className={categoria.activo ? 'categorias-admin-estado' : 'categorias-admin-estado inactivo'}>
                                    {categoria.activo ? 'Activa' : 'Inactiva'}
                                </span>
                            </div>
                            <div className="categorias-admin-acciones">
                                <button type="button" onClick={() => comenzarEdicion(categoria)}>Editar</button>
                                <button
                                    type="button"
                                    disabled={ocupadoId === categoria.id}
                                    onClick={() => void cambiarEstado(categoria)}
                                >
                                    {categoria.activo ? 'Desactivar' : 'Activar'}
                                </button>
                                <button
                                    type="button"
                                    className="categorias-admin-eliminar"
                                    disabled={ocupadoId === categoria.id}
                                    onClick={() => void borrarCategoria(categoria)}
                                >
                                    Eliminar
                                </button>
                            </div>
                        </article>
                    ))}
                </section>
            </main>
        </>
    )
}

export default CategoriasAdministrar
