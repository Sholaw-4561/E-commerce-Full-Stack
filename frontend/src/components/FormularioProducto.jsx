import { useState } from 'react'
import ImagenProducto from './ImagenProducto.jsx'

function urlValida(value) {
  if (!value) return true
  try {
    const url = new URL(value)
    return ['http:', 'https:', 'ftp:'].includes(url.protocol) && Boolean(url.hostname)
  } catch {
    return false
  }
}

function FormularioProducto({ producto, categorias, enviando, onSubmit, onCancelar }) {
  const [form, setForm] = useState(() => ({
    nombre: producto?.nombre ?? '',
    descripcion: producto?.descripcion ?? '',
    precio: producto?.precio === undefined ? '' : String(producto.precio),
    stock: producto?.stock === undefined ? '' : String(producto.stock),
    imagenUrl: producto?.imagenUrl ?? '',
    categoriaId: producto?.categoriaId === undefined ? '' : String(producto.categoriaId),
  }))
  const [error, setError] = useState('')
  const [imagenRota, setImagenRota] = useState(false)
  const urlImagen = form.imagenUrl.trim()
  const imagenValida = urlValida(urlImagen) && urlImagen.length <= 300

  const actualizarCampo = (event) => {
    const { name, value } = event.target
    setForm((actual) => ({ ...actual, [name]: value }))
    if (name === 'imagenUrl') setImagenRota(false)
  }

  const enviar = async (event) => {
    event.preventDefault()
    setError('')
    const nombre = form.nombre.trim()
    const precio = Number(form.precio)
    const stock = Number(form.stock)
    const categoria = categorias.find((item) => String(item.id) === form.categoriaId)

    if (!nombre) {
      setError('El nombre del producto es obligatorio.')
      return
    }
    if (!Number.isFinite(precio) || precio <= 0) {
      setError('El precio debe ser mayor que cero.')
      return
    }
    if (!Number.isInteger(stock) || stock < 0) {
      setError('El stock debe ser un número entero igual o mayor que cero.')
      return
    }
    if (!categoria) {
      setError('Selecciona una categoría válida.')
      return
    }
    if (!imagenValida) {
      setError('La URL de la imagen no es válida.')
      return
    }

    try {
      await onSubmit({
        nombre,
        descripcion: form.descripcion.trim(),
        precio,
        stock,
        imagenUrl: urlImagen,
        categoriaId: categoria.id,
        activo: producto?.activo ?? true,
      })
    } catch (submitError) {
      setError(submitError.message)
    }
  }

  return (
    <form className="admin-formulario" onSubmit={enviar}>
      {error && <p className="formulario-error" role="alert">{error}</p>}
      <div className="admin-form-grid">
        <label>
          Nombre *
          <input name="nombre" required value={form.nombre} onChange={actualizarCampo} />
        </label>
        <label>
          Categoría *
          <select
            name="categoriaId"
            required
            value={form.categoriaId}
            onChange={actualizarCampo}
            disabled={categorias.length === 0}
          >
            <option value="">Selecciona una categoría</option>
            {categorias.map((categoria) => (
              <option key={categoria.id} value={categoria.id}>
                {categoria.nombre}{categoria.activa === false ? ' (inactiva)' : ''}
              </option>
            ))}
          </select>
        </label>
        <label className="admin-form-ancho-completo">
          Descripción
          <textarea
            name="descripcion"
            rows="3"
            value={form.descripcion}
            onChange={actualizarCampo}
          />
        </label>
        <label>
          Precio *
          <input
            name="precio"
            type="number"
            min="0.01"
            step="0.01"
            required
            value={form.precio}
            onChange={actualizarCampo}
          />
        </label>
        <label>
          Stock *
          <input
            name="stock"
            type="number"
            min="0"
            step="1"
            required
            value={form.stock}
            onChange={actualizarCampo}
          />
        </label>
        <label className="admin-form-ancho-completo">
          Imagen (URL)
          <input
            name="imagenUrl"
            type="url"
            inputMode="url"
            placeholder="https://..."
            maxLength="300"
            aria-invalid={!imagenValida}
            aria-describedby="imagen-ayuda"
            value={form.imagenUrl}
            onChange={actualizarCampo}
          />
        </label>
      </div>
      <div className="producto-vista-previa">
        <span>Vista previa</span>
        <ImagenProducto
          className="imagen-vista-previa"
          src={imagenValida ? urlImagen : ''}
          alt={`Vista previa de ${form.nombre || 'producto'}`}
          onError={() => setImagenRota(true)}
        />
        <p id="imagen-ayuda" role={!imagenValida || imagenRota ? 'alert' : undefined}>
          {!imagenValida
            ? 'La URL de la imagen no es válida. Usa una dirección http, https o ftp.'
            : imagenRota ? 'No se pudo cargar la imagen.' : 'La imagen es opcional.'}
        </p>
      </div>
      {categorias.length === 0 && (
        <p className="formulario-error">Crea una categoría antes de guardar productos.</p>
      )}
      <div className="acciones-formulario">
        <button
          type="submit"
          className="ml-btn-primary"
          disabled={enviando || categorias.length === 0}
        >
          {enviando ? 'Guardando...' : producto ? 'Guardar cambios' : 'Crear producto'}
        </button>
        <button type="button" className="ml-btn-secondary" onClick={onCancelar} disabled={enviando}>
          Cancelar
        </button>
      </div>
    </form>
  )
}

export default FormularioProducto
