import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { obtenerNegocioPorId } from '../../services/negocioService'
import type { Negocio } from '../../types/negocio'
import './NegocioDetalle.css'

function NegocioDetalle() {
    const { id } = useParams()
    const [respuesta, setRespuesta] = useState<{
        id: string
        negocio: Negocio | null
        error: string | null
    } | null>(null)
    const negocioId = Number(id)
    const idValido = Number.isInteger(negocioId) && negocioId > 0

    useEffect(() => {
        let vigente = true

        if (!idValido) return () => { vigente = false }

        obtenerNegocioPorId(negocioId)
            .then((resultado) => {
                if (vigente) setRespuesta({ id: id!, negocio: resultado, error: null })
            })
            .catch((e: Error) => {
                if (vigente) setRespuesta({ id: id!, negocio: null, error: e.message })
            })

        return () => { vigente = false }
    }, [id, idValido, negocioId])

    if (!idValido) {
        return (
            <main className="detalle-ancho detalle-estado">
                <Link to="/" className="detalle-volver">← Volver a explorar</Link>
                <div className="detalle-mensaje-error">
                    <h1>No pudimos mostrar este negocio</h1>
                    <p>El negocio solicitado no es válido.</p>
                </div>
            </main>
        )
    }

    const respuestaActual = respuesta?.id === id ? respuesta : null
    const negocio = respuestaActual?.negocio ?? null
    const error = respuestaActual?.error ?? null

    if (!respuestaActual) {
        return (
            <main className="detalle-ancho detalle-estado" aria-live="polite">
                <Link to="/" className="detalle-volver">← Volver a explorar</Link>
                <p>Cargando información del negocio...</p>
            </main>
        )
    }

    if (error || !negocio) {
        return (
            <main className="detalle-ancho detalle-estado">
                <Link to="/" className="detalle-volver">← Volver a explorar</Link>
                <div className="detalle-mensaje-error">
                    <h1>No pudimos mostrar este negocio</h1>
                    <p>{error ?? 'No encontramos la información solicitada.'}</p>
                </div>
            </main>
        )
    }

    const websiteUrl = negocio.website
        ? /^https?:\/\//i.test(negocio.website) ? negocio.website : `https://${negocio.website}`
        : null

    return (
        <>
            <header className="encabezado">
                <div className="ancho"><Link to="/" className="detalle-marca">ServiClose</Link></div>
            </header>
            <main className="detalle-ancho">
                <Link to="/" className="detalle-volver">← Volver a explorar</Link>

                <section className="detalle-portada" aria-label={`Portada de ${negocio.nombre}`}>
                    {negocio.coverImagenUrl ? (
                        <img src={negocio.coverImagenUrl} alt="" className="detalle-portada-imagen" />
                    ) : (
                        <div className="detalle-portada-fallback" aria-hidden="true">
                            <span>{negocio.nombre.charAt(0).toUpperCase()}</span>
                        </div>
                    )}
                    <div className="detalle-portada-sombra" />
                </section>

                <div className="detalle-contenido">
                    <section className="detalle-principal">
                        <div className="detalle-titulo">
                            <div>
                                <p className="detalle-etiqueta">Negocio local</p>
                                <h1>{negocio.nombre}</h1>
                            </div>
                            <span className={`detalle-estado-negocio${negocio.activo ? '' : ' inactivo'}`}>
                                <span aria-hidden="true" />
                                {negocio.activo ? 'Abierto al público' : 'Actualmente inactivo'}
                            </span>
                        </div>

                        {negocio.categorias.length > 0 && (
                            <div className="detalle-categorias" aria-label="Categorías">
                                {negocio.categorias.map((categoria) => (
                                    <span key={categoria.id}>{categoria.nombre}</span>
                                ))}
                            </div>
                        )}

                        <section className="detalle-descripcion">
                            <h2>Sobre el negocio</h2>
                            <p>{negocio.descripcion || 'Este negocio aún no ha agregado una descripción.'}</p>
                        </section>
                    </section>

                    <aside className="detalle-contacto">
                        <p className="detalle-etiqueta">¿Te interesa?</p>
                        <h2>Contacta al negocio</h2>
                        <div className="detalle-enlaces">
                            {negocio.telefono && (
                                <a className="detalle-accion principal" href={`tel:${negocio.telefono}`}>
                                    <span className="detalle-icono" aria-hidden="true">☎</span>
                                    <span><small>Llamar</small>{negocio.telefono}</span>
                                    <span className="detalle-flecha" aria-hidden="true">↗</span>
                                </a>
                            )}
                            {negocio.email && (
                                <a className="detalle-accion" href={`mailto:${negocio.email}`}>
                                    <span className="detalle-icono" aria-hidden="true">✉</span>
                                    <span><small>Correo electrónico</small>{negocio.email}</span>
                                    <span className="detalle-flecha" aria-hidden="true">↗</span>
                                </a>
                            )}
                            {websiteUrl && (
                                <a
                                    className="detalle-accion"
                                    href={websiteUrl}
                                    target="_blank"
                                    rel="noreferrer"
                                >
                                    <span className="detalle-icono" aria-hidden="true">↗</span>
                                    <span><small>Sitio web</small>{negocio.website}</span>
                                    <span className="detalle-flecha" aria-hidden="true">↗</span>
                                </a>
                            )}
                            {!negocio.telefono && !negocio.email && !websiteUrl && (
                                <p className="detalle-sin-contacto">Este negocio todavía no ha publicado sus datos de contacto.</p>
                            )}
                        </div>
                    </aside>
                </div>
            </main>
        </>
    )
}

export default NegocioDetalle
