import { Link } from 'react-router-dom'
import type { Negocio } from '../../types/negocio'
import './NegocioCard.css'

interface Props {
    negocio: Negocio
    numero: number
}

function NegocioCard({ negocio, numero }: Props) {
    return (
        <Link to={`/negocios/${negocio.id}`} className="negocio-card">
            {negocio.coverImagenUrl ? (
                <img src={negocio.coverImagenUrl} alt="" className="negocio-card-imagen" />
            ) : (
                <div className="negocio-card-imagen" aria-hidden="true">
                    {negocio.nombre.charAt(0)}
                </div>
            )}

            <div className="negocio-card-contenido">
                <h3>
                    {negocio.nombre} <span className="negocio-card-numero">{numero}</span>
                </h3>
                <p className="negocio-card-categorias">
                    {negocio.categorias.map((categoria) => categoria.nombre).join(', ')}
                </p>
                <p className="negocio-card-descripcion">{negocio.descripcion}</p>
                {!negocio.activo && <span className="negocio-card-inactivo">Inactivo</span>}
            </div>
        </Link>
    )
}

export default NegocioCard