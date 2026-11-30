import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/authContext.js'

const formatoMoneda = new Intl.NumberFormat('es-MX', {
  style: 'currency',
  currency: 'MXN',
})

function ProductCard({ producto, categoria, onAgregar }) {
  const { usuario } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const agotado = producto.stock <= 0

  const handleAgregar = () => {
    if (!usuario) {
      navigate('/login', { state: { from: location } })
      return
    }
    onAgregar(producto.id)
  }

  return (
    <article className="producto">
      <Link className="producto-enlace" to={`/producto/${producto.id}`}>
        <div className="producto-imagen">
          {producto.imagenUrl
            ? <img src={producto.imagenUrl} alt={producto.nombre} loading="lazy" />
            : <span aria-hidden="true">📦</span>}
        </div>
        {categoria && <p className="producto-categoria">{categoria}</p>}
        <h3>{producto.nombre}</h3>
      </Link>
      <p className={`producto-stock ${agotado ? 'agotado' : 'disponible'}`}>
        {agotado ? 'Agotado' : `Stock disponible: ${producto.stock}`}
      </p>
      <div className="producto-footer">
        <span>{formatoMoneda.format(producto.precio)}</span>
        <button
          type="button"
          onClick={handleAgregar}
          disabled={agotado}
          className="producto-agregar"
        >
          {usuario ? 'Agregar al carrito' : 'Inicia sesión para comprar'}
        </button>
      </div>
    </article>
  )
}

export default ProductCard
