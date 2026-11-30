function PaginaInformativa({ titulo, mensaje }) {
  return (
    <section className="form-page">
      <div className="form-card">
        <span className="etiqueta-seccion">TECH PRIME</span>
        <h1>{titulo}</h1>
        <p>{mensaje}</p>
      </div>
    </section>
  )
}

export default PaginaInformativa
