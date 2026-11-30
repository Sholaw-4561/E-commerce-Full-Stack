function Hero({ descripcion, numeroProductosDisponibles }) {
  return (
    <section id="inicio" className="presentacion">
      <span className="etiqueta">Black friday</span>

      <h2>El poder de la tecnología en la palma de tu mano</h2>

      <p>{descripcion}</p>

      <div className="botones">
        <a href="#productos" className="boton-principal">Tus futuros productos</a>
        <a href="#ofertas" className="boton-secundario">OFERTAS</a>
      </div>

      <p className="productos-disponibles">
        Productos disponibles: {numeroProductosDisponibles}
      </p>
    </section>
  )
}

export default Hero
