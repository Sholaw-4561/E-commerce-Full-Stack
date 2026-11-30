function SinDatos({ mensaje = 'No hay datos para mostrar.' }) {
  return <p className="estado-vacio" role="status">{mensaje}</p>
}

export default SinDatos
