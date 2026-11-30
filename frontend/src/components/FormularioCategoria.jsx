import { useState } from 'react'

function FormularioCategoria({ categoria, enviando, onSubmit, onCancelar }) {
  const [form, setForm] = useState({
    nombre: categoria?.nombre ?? '',
    descripcion: categoria?.descripcion ?? '',
  })
  const [error, setError] = useState('')

  const enviar = async (event) => {
    event.preventDefault()
    setError('')
    const nombre = form.nombre.trim()
    if (!nombre) {
      setError('El nombre de la categoría es obligatorio.')
      return
    }
    try {
      await onSubmit({
        nombre,
        descripcion: form.descripcion.trim(),
        activa: categoria?.activa ?? true,
      })
    } catch (submitError) {
      setError(submitError.message)
    }
  }

  return (
    <form className="admin-formulario" onSubmit={enviar}>
      {error && <p className="formulario-error" role="alert">{error}</p>}
      <label>
        Nombre *
        <input
          name="nombre"
          required
          value={form.nombre}
          onChange={(event) => setForm((actual) => ({ ...actual, nombre: event.target.value }))}
        />
      </label>
      <label>
        Descripción
        <textarea
          name="descripcion"
          rows="3"
          value={form.descripcion}
          onChange={(event) => setForm((actual) => ({ ...actual, descripcion: event.target.value }))}
        />
      </label>
      <div className="acciones-formulario">
        <button type="submit" className="ml-btn-primary" disabled={enviando}>
          {enviando ? 'Guardando...' : categoria ? 'Guardar cambios' : 'Crear categoría'}
        </button>
        <button type="button" className="ml-btn-secondary" onClick={onCancelar} disabled={enviando}>
          Cancelar
        </button>
      </div>
    </form>
  )
}

export default FormularioCategoria
