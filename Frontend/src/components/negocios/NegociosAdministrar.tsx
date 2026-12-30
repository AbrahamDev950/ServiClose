import { useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { actualizarEstadoNegocio, actualizarNegocio, eliminarNegocio, obtenerNegocios } from '../../services/negocioService'
import { obtenerCategorias } from '../../services/categoriaService'
import type { Categoria } from '../../types/categoria'
import type { Negocio } from '../../types/negocio'
import './NegociosAdministrar.css'

function NegociosAdministrar() {
    const [negocios, setNegocios] = useState<Negocio[]>([])
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [editando, setEditando] = useState<Negocio | null>(null)
    const [categoriasSeleccionadas, setCategoriasSeleccionadas] = useState<number[]>([])
    const [cargando, setCargando] = useState(true)
    const [guardando, setGuardando] = useState(false)
    const [ocupadoId, setOcupadoId] = useState<number | null>(null)
    const [error, setError] = useState<string | null>(null)

    async function cargarNegocios() {
        try {
            setNegocios(await obtenerNegocios())
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudieron cargar los negocios.')
        }
    }

    useEffect(() => {
        obtenerNegocios()
            .then(setNegocios)
            .catch((error: Error) => setError(error.message))
            .finally(() => setCargando(false))
        obtenerCategorias()
            .then(setCategorias)
            .catch((error: Error) => setError(`No se pudieron cargar las categorías: ${error.message}`))
    }, [])

    function comenzarEdicion(negocio: Negocio) {
        setError(null)
        setEditando(negocio)
        setCategoriasSeleccionadas(negocio.categorias.map((categoria) => categoria.id))
    }

    function alternarCategoria(id: number) {
        setCategoriasSeleccionadas((seleccionadas) => (
            seleccionadas.includes(id)
                ? seleccionadas.filter((seleccionada) => seleccionada !== id)
                : [...seleccionadas, id]
        ))
    }

    async function guardarEdicion(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        setError(null)
        const formulario = event.currentTarget
        if (!formulario.reportValidity() || !editando) return
        if (categoriasSeleccionadas.length === 0) {
            setError('Selecciona al menos una categoría.')
            return
        }

        const datos = new FormData(formulario)
        const imagen = datos.get('CoverImagen')
        setGuardando(true)
        try {
            await actualizarNegocio(editando.id, {
                nombre: String(datos.get('Nombre')),
                descripcion: String(datos.get('Descripcion')),
                email: String(datos.get('Email')),
                telefono: String(datos.get('Telefono')),
                website: String(datos.get('Website') ?? '').trim(),
                categoriaIds: categoriasSeleccionadas,
                activo: datos.get('Activo') === 'on',
                ...(imagen instanceof File && imagen.size > 0 ? { coverImagen: imagen } : {}),
            })
            setEditando(null)
            await cargarNegocios()
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo actualizar el negocio.')
        } finally {
            setGuardando(false)
        }
    }

    async function cambiarEstado(negocio: Negocio) {
        setError(null)
        setOcupadoId(negocio.id)
        try {
            await actualizarEstadoNegocio(negocio.id, !negocio.activo)
            setNegocios((actuales) => actuales.map((actual) => (
                actual.id === negocio.id ? { ...actual, activo: !negocio.activo } : actual
            )))
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo cambiar el estado del negocio.')
        } finally {
            setOcupadoId(null)
        }
    }

    async function borrarNegocio(negocio: Negocio) {
        if (!window.confirm(`¿Eliminar permanentemente "${negocio.nombre}"?`)) return
        setError(null)
        setOcupadoId(negocio.id)
        try {
            await eliminarNegocio(negocio.id)
            setNegocios((actuales) => actuales.filter((actual) => actual.id !== negocio.id))
            if (editando?.id === negocio.id) setEditando(null)
        } catch (error) {
            setError(error instanceof Error ? error.message : 'No se pudo eliminar el negocio.')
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
            <main className="admin-ancho">
                <div className="admin-titulo">
                    <div>
                        <p className="admin-etiqueta">Panel de control</p>
                        <h1>Administrar negocios</h1>
                        <p>Agrega, edita y controla los negocios publicados.</p>
                    </div>
                    <Link to="/negocios/nuevo" className="admin-crear">Agregar negocio</Link>
                </div>

                {error && <p className="admin-error" role="alert">{error}</p>}

                {editando && (
                    <section className="admin-editor" aria-labelledby="admin-editor-titulo">
                        <div className="admin-editor-cabecera">
                            <h2 id="admin-editor-titulo">Editar negocio</h2>
                            <button type="button" className="admin-cerrar" onClick={() => setEditando(null)}>Cancelar</button>
                        </div>
                        <form className="admin-formulario" onSubmit={guardarEdicion}>
                            <label>
                                Nombre
                                <input name="Nombre" required minLength={1} maxLength={100} defaultValue={editando.nombre} />
                            </label>
                            <label>
                                Descripción
                                <textarea name="Descripcion" required minLength={1} maxLength={500} rows={4} defaultValue={editando.descripcion} />
                            </label>
                            <div className="admin-campos-dobles">
                                <label>
                                    Correo electrónico
                                    <input name="Email" type="email" required defaultValue={editando.email} />
                                </label>
                                <label>
                                    Teléfono
                                    <input name="Telefono" type="tel" required defaultValue={editando.telefono} />
                                </label>
                            </div>
                            <label>
                                Sitio web <span>(opcional)</span>
                                <input name="Website" type="text" defaultValue={editando.website ?? ''} />
                            </label>
                            <label>
                                Imagen de portada <span>(opcional, deja vacío para conservar la actual)</span>
                                <input name="CoverImagen" type="file" accept="image/*" />
                            </label>
                            <fieldset className="admin-categorias">
                                <legend>Categorías</legend>
                                <div className="admin-lista-categorias">
                                    {categorias.map((categoria) => (
                                        <label key={categoria.id}>
                                            <input
                                                type="checkbox"
                                                checked={categoriasSeleccionadas.includes(categoria.id)}
                                                onChange={() => alternarCategoria(categoria.id)}
                                            />
                                            {categoria.nombre}
                                        </label>
                                    ))}
                                </div>
                            </fieldset>
                            <label className="admin-activo">
                                <input name="Activo" type="checkbox" defaultChecked={editando.activo} />
                                Negocio activo
                            </label>
                            <button className="admin-guardar" type="submit" disabled={guardando}>
                                {guardando ? 'Guardando...' : 'Guardar cambios'}
                            </button>
                        </form>
                    </section>
                )}

                <section className="admin-listado" aria-label="Negocios registrados">
                    {cargando ? (
                        <p className="admin-vacio" role="status">Cargando negocios...</p>
                    ) : negocios.length === 0 ? (
                        <p className="admin-vacio">Todavía no hay negocios registrados.</p>
                    ) : negocios.map((negocio) => (
                        <article className="admin-negocio" key={negocio.id}>
                            <div className="admin-negocio-info">
                                <h2>{negocio.nombre}</h2>
                                <p>{negocio.categorias.map((categoria) => categoria.nombre).join(', ') || 'Sin categorías'}</p>
                                <span className={negocio.activo ? 'admin-estado' : 'admin-estado inactivo'}>
                                    {negocio.activo ? 'Activo' : 'Inactivo'}
                                </span>
                            </div>
                            <div className="admin-acciones">
                                <button type="button" onClick={() => comenzarEdicion(negocio)}>Editar</button>
                                <button
                                    type="button"
                                    disabled={ocupadoId === negocio.id}
                                    onClick={() => void cambiarEstado(negocio)}
                                >
                                    {negocio.activo ? 'Desactivar' : 'Activar'}
                                </button>
                                <button
                                    type="button"
                                    className="admin-eliminar"
                                    disabled={ocupadoId === negocio.id}
                                    onClick={() => void borrarNegocio(negocio)}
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

export default NegociosAdministrar
