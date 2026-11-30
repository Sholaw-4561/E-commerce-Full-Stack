import { useEffect, useState } from 'react'
import Cargando from '../../components/Cargando.jsx'
import MensajeError from '../../components/MensajeError.jsx'
import SinDatos from '../../components/SinDatos.jsx'
import { obtenerResumenAdmin } from '../../services/adminService.js'
import formatoMoneda from '../../utils/formatoMoneda.js'

function mostrarImporte(value) {
  const importe = Number(value)
  return value === null || value === undefined || !Number.isFinite(importe)
    ? '—'
    : formatoMoneda.format(importe)
}

function AdminResumenPage() {
  const [reintento, setReintento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const cargando = resultado?.reintento !== reintento
  const error = resultado?.reintento === reintento ? resultado.error : ''
  const resumen = resultado?.reintento === reintento ? resultado.resumen : null

  useEffect(() => {
    const controller = new AbortController()
    obtenerResumenAdmin({ signal: controller.signal })
      .then((data) => setResultado({ reintento, resumen: data, error: '' }))
      .catch((loadError) => {
        if (loadError.name !== 'AbortError') {
          setResultado({ reintento, resumen: null, error: loadError.message })
        }
      })
    return () => controller.abort()
  }, [reintento])

  if (cargando) return <Cargando mensaje="Cargando resumen..." />
  if (error) {
    return (
      <div className="admin-content">
        <MensajeError mensaje={error} onReintentar={() => setReintento((actual) => actual + 1)} />
      </div>
    )
  }
  if (!resumen) return <SinDatos mensaje="No hay datos del resumen disponibles." />

  const productosStockBajo = resumen.productosStockBajo.filter(
    (producto) => producto.stock !== null
      && producto.stock !== undefined
      && Number.isFinite(Number(producto.stock))
      && Number(producto.stock) <= 5,
  )

  return (
    <div className="admin-content">
      <header className="admin-page-heading">
        <div>
          <span className="etiqueta-seccion">Vista general</span>
          <h2>Resumen</h2>
        </div>
      </header>

      <section className="admin-metricas" aria-label="Indicadores de la tienda">
        <article className="admin-metrica">
          <span>Total de pedidos</span>
          <strong>{resumen.totalPedidos ?? '—'}</strong>
        </article>
        <article className="admin-metrica">
          <span>Ventas totales</span>
          <strong>{mostrarImporte(resumen.ventasTotales)}</strong>
        </article>
        <article className="admin-metrica">
          <span>Productos con stock bajo</span>
          <strong>{productosStockBajo.length}</strong>
          <small>Stock de 5 o menos</small>
        </article>
      </section>

      <section className="admin-panel">
        <h3>Productos con stock bajo</h3>
        {productosStockBajo.length === 0 ? (
          <SinDatos mensaje="No hay productos con stock de 5 o menos." />
        ) : (
          <ul className="stock-bajo-lista">
            {productosStockBajo.map((producto, index) => (
              <li key={producto.id ?? `${producto.nombre}-${index}`}>
                <span>{producto.nombre || 'Producto sin nombre'}</span>
                <strong className="stock-bajo-valor">{producto.stock ?? '—'} disponibles</strong>
              </li>
            ))}
          </ul>
        )}
      </section>
    </div>
  )
}

export default AdminResumenPage
