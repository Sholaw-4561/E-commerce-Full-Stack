import { Link } from 'react-router-dom'

function NoEncontradoPage() {
  return (
    <section className="form-page">
      <div className="form-card">
        <h1>Página no encontrada</h1>
        <p>La dirección solicitada no existe.</p>
        <Link className="boton-principal" to="/">Volver al catálogo</Link>
      </div>
    </section>
  )
}

export default NoEncontradoPage
