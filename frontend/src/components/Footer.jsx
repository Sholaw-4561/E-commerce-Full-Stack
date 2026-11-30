const anioActual = new Date().getFullYear()

function Footer({ nombreTienda }) {
  return (
    <footer id="contacto" className="pie-pagina">
      <p>{anioActual} {nombreTienda}</p>
    </footer>
  )
}

export default Footer