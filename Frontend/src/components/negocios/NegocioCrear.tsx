import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { obtenerCategorias } from '../../services/categoriaService'
import { crearNegocio } from '../../services/negocioService'
import type { Categoria } from '../../types/categoria'
import './NegocioCrear.css'

function NegocioCrear() {
    const navigate = useNavigate()
    const [categorias, setCategorias] = useState<Categoria[]>([])
    const [errorCategorias, setErrorCategorias] = useState<string | null>(null)
    const [errorEnvio, setErrorEnvio] = useState<string | null>(null)
    const [categoriasSeleccionadas, setCategoriasSeleccionadas] = useState<number[]>([])
    const [cargando, setCargando] = useState(true)
    const [enviando, setEnviando] = useState(false)

    useEffect(() => {
        let vigente = true

        obtenerCategorias()
            .then((resultado) => {
                if (vigente) setCategorias(resultado.filter((categoria) => categoria.activo))
            })
            .catch((error: Error) => {
                if (vigente) setErrorCategorias(error.message)
            })
            .finally(() => {
                if (vigente) setCargando(false)
            })

        return () => { vigente = false }
    }, [])

    function alternarCategoria(id: number) {
        setCategoriasSeleccionadas((seleccionadas) => (
            seleccionadas.includes(id)
                ? seleccionadas.filter((seleccionada) => seleccionada !== id)
                : [...seleccionadas, id]
        ))
    }

    async function enviarFormulario(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        setErrorEnvio(null)

        const formulario = event.currentTarget
        if (!formulario.reportValidity()) return
        if (categoriasSeleccionadas.length === 0) {
            setErrorEnvio('Selecciona al menos una categoría.')
            return
        }

        const datos = new FormData(formulario)
        const coverImagen = datos.get('CoverImagen')

        setEnviando(true)
        try {
            const negocio = await crearNegocio({
                nombre: String(datos.get('Nombre')),
                descripcion: String(datos.get('Descripcion')),
                email: String(datos.get('Email')),
                telefono: String(datos.get('Telefono')),
                website: String(datos.get('Website') ?? '').trim(),
                categoriaIds: categoriasSeleccionadas,
                ...(coverImagen instanceof File && coverImagen.size > 0 ? { coverImagen } : {}),
            })
            navigate(`/negocios/${negocio.id}`)
        } catch (error) {
            setErrorEnvio(error instanceof Error ? error.message : 'No se pudo crear el negocio.')
        } finally {
            setEnviando(false)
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
            <main className="crear-ancho">
                <Link to="/" className="crear-volver">← Volver a explorar</Link>
                <section className="crear-panel">
                    <p className="crear-etiqueta">Presencia local</p>
                    <h1>Agrega tu negocio</h1>
                    <p className="crear-intro">Comparte tus servicios con las personas de tu comunidad.</p>

                    {errorCategorias && <p className="crear-error" role="alert">No se pudieron cargar las categorías: {errorCategorias}</p>}
                    {errorEnvio && <p className="crear-error" role="alert">{errorEnvio}</p>}

                    <form className="crear-formulario" onSubmit={enviarFormulario}>
                        <label>
                            Nombre del negocio
                            <input
                                name="Nombre"
                                type="text"
                                required
                                minLength={1}
                                maxLength={100}
                                pattern="^\S+(?: \S+)*$"
                                title="Usa entre 1 y 100 caracteres, sin espacios al inicio, al final ni consecutivos."
                            />
                        </label>

                        <label>
                            Descripción
                            <textarea
                                name="Descripcion"
                                required
                                minLength={10}
                                maxLength={500}
                                rows={5}
                                title="Usa entre 10 y 500 caracteres, sin espacios al inicio, al final ni consecutivos."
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

                        <div className="crear-campos-dobles">
                            <label>
                                Correo electrónico
                                <input
                                    name="Email"
                                    type="email"
                                    required
                                    pattern="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
                                    title="Ingresa un correo electrónico válido."
                                />
                            </label>
                            <label>
                                Teléfono
                                <input
                                    name="Telefono"
                                    type="tel"
                                    required
                                    minLength={7}
                                    maxLength={10}
                                    pattern="^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$"
                                    title="Ingresa un teléfono válido de 7 a 10 caracteres."
                                />
                            </label>
                        </div>

                        <label>
                            Sitio web <span className="crear-opcional">(opcional)</span>
                            <input name="Website" type="text" placeholder="https://ejemplo.com" />
                        </label>

                        <label>
                            Imagen de portada <span className="crear-opcional">(opcional)</span>
                            <input name="CoverImagen" type="file" accept="image/*" />
                        </label>

                        <fieldset className="crear-categorias">
                            <legend>Categorías</legend>
                            {cargando ? (
                                <p>Cargando categorías...</p>
                            ) : categorias.length === 0 ? (
                                <p>No hay categorías disponibles por el momento.</p>
                            ) : (
                                <div className="crear-lista-categorias">
                                    {categorias.map((categoria) => (
                                        <label key={categoria.id} className="crear-categoria">
                                            <input
                                                type="checkbox"
                                                checked={categoriasSeleccionadas.includes(categoria.id)}
                                                onChange={() => alternarCategoria(categoria.id)}
                                            />
                                            {categoria.nombre}
                                        </label>
                                    ))}
                                </div>
                            )}
                        </fieldset>

                        <button
                            className="crear-enviar"
                            type="submit"
                            disabled={cargando || categorias.length === 0 || enviando}
                        >
                            {enviando ? 'Guardando...' : 'Agregar negocio'}
                        </button>
                    </form>
                </section>
            </main>
        </>
    )
}

export default NegocioCrear
