function Hero({ descripcion, numeroProductosDisponibles }) {
  return (
    <section id="inicio" className="presentacion">
      <span className="etiqueta">Tecnología para tu día a día</span>

      <h2>El poder de la tecnología en la palma de tu mano</h2>

      <p>{descripcion}</p>

      <div className="botones">
        <a href="#productos" className="boton-principal">Explorar catálogo</a>
      </div>

      <p className="productos-disponibles">
        Productos disponibles: {numeroProductosDisponibles}
      </p>
    </section>
  )
}

export default Hero
