import { useState } from 'react'

const CAMPOS_INICIALES = {
  calle: '',
  numeroExterior: '',
  numeroInterior: '',
  colonia: '',
  ciudad: '',
  estado: '',
  codigoPostal: '',
  referencias: '',
  predeterminada: false,
}

function FormularioDireccion({
  direccion,
  esPrimera,
  enviando,
  onSubmit,
  onCancelar,
}) {
  const [form, setForm] = useState(() => ({
    ...CAMPOS_INICIALES,
    ...(direccion ?? {}),
    predeterminada: direccion?.predeterminada ?? esPrimera,
  }))
  const [error, setError] = useState('')

  const actualizarCampo = (event) => {
    const { name, value, checked, type } = event.target
    setForm((actual) => ({ ...actual, [name]: type === 'checkbox' ? checked : value }))
  }

  const enviar = async (event) => {
    event.preventDefault()
    setError('')
    const obligatorios = ['calle', 'numeroExterior', 'colonia', 'ciudad', 'estado', 'codigoPostal']
    if (obligatorios.some((campo) => !String(form[campo] ?? '').trim())) {
      setError('Completa todos los campos obligatorios.')
      return
    }
    if (!/^\d{5}$/.test(form.codigoPostal)) {
      setError('El código postal debe contener exactamente 5 dígitos.')
      return
    }

    try {
      await onSubmit({
        ...form,
        calle: form.calle.trim(),
        numeroExterior: form.numeroExterior.trim(),
        numeroInterior: form.numeroInterior.trim(),
        colonia: form.colonia.trim(),
        ciudad: form.ciudad.trim(),
        estado: form.estado.trim(),
        codigoPostal: form.codigoPostal.trim(),
        referencias: form.referencias.trim(),
      })
    } catch (submitError) {
      setError(submitError.message)
    }
  }

  return (
    <form className="formulario-direccion" onSubmit={enviar}>
      {error && <p className="formulario-error" role="alert">{error}</p>}
      <div className="formulario-direccion-grid">
        <label>
          Calle *
          <input name="calle" required value={form.calle} onChange={actualizarCampo} />
        </label>
        <label>
          Número exterior *
          <input name="numeroExterior" required value={form.numeroExterior} onChange={actualizarCampo} />
        </label>
        <label>
          Número interior
          <input name="numeroInterior" value={form.numeroInterior} onChange={actualizarCampo} />
        </label>
        <label>
          Colonia *
          <input name="colonia" required value={form.colonia} onChange={actualizarCampo} />
        </label>
        <label>
          Ciudad *
          <input name="ciudad" required value={form.ciudad} onChange={actualizarCampo} />
        </label>
        <label>
          Estado *
          <input name="estado" required value={form.estado} onChange={actualizarCampo} />
        </label>
        <label>
          Código postal *
          <input
            name="codigoPostal"
            inputMode="numeric"
            autoComplete="postal-code"
            required
            pattern="\d{5}"
            minLength="5"
            maxLength="5"
            title="Ingresa exactamente 5 dígitos."
            value={form.codigoPostal}
            onChange={actualizarCampo}
          />
        </label>
        <label className="formulario-direccion-referencias">
          Referencias
          <textarea name="referencias" rows="3" value={form.referencias} onChange={actualizarCampo} />
        </label>
      </div>
      <label className="direccion-predeterminada-control">
        <input
          type="checkbox"
          name="predeterminada"
          checked={Boolean(form.predeterminada)}
          onChange={actualizarCampo}
        />
        Usar como dirección predeterminada
      </label>
      <div className="acciones-formulario">
        <button type="submit" className="ml-btn-primary" disabled={enviando}>
          {enviando ? 'Guardando...' : direccion ? 'Guardar cambios' : 'Agregar dirección'}
        </button>
        {onCancelar && (
          <button type="button" className="ml-btn-secondary" onClick={onCancelar} disabled={enviando}>
            Cancelar
          </button>
        )}
      </div>
    </form>
  )
}

export default FormularioDireccion
