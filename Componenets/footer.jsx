function Footer({ nombreTienda }) {
  const anioActual = new Date().getFullYear()

  return (
    <footer id="contacto" className="pie-pagina">
      <p>{anioActual} {nombreTienda}</p>
    </footer>
  )
}

export default Footer