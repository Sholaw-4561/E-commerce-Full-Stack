function MensajeError({ mensaje, onReintentar }) {
  if (!mensaje) return null

  return (
    <div className="estado-error" role="alert">
      <p>{mensaje}</p>
      {onReintentar && (
        <button type="button" className="boton-secundario" onClick={onReintentar}>
          Reintentar
        </button>
      )}
    </div>
  )
}

export default MensajeError
