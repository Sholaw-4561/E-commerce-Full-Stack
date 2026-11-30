function Cargando({ mensaje = 'Cargando...' }) {
  return <p className="estado-cargando" role="status" aria-live="polite">{mensaje}</p>
}

export default Cargando
