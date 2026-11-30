function Productcard({imagen, icono, id, nombre, categoria, precio, stock, cantidadEnCarrito = 0, onAgregar,})
{
  const stockDisponible = stock == null ? null : Math.max(stock - cantidadEnCarrito, 0)
  const disponible = stockDisponible == null || stockDisponible > 0

  const handleAgregar = () => {
    if (onAgregar && disponible) {
      onAgregar(id, stock)
    }
  }

  return (
    <article className="producto">
      {imagen
        ? (
            <div className="producto-imagen">
              <img src={imagen} alt={nombre} />
            </div>
          )
          : <div className="producto-icono" aria-hidden="true">{icono}</div>}
      <p className="producto-categoria">{categoria}</p>
      <h3>{nombre}</h3>

      <p className={`producto-stock ${disponible ? 'disponible' : 'agotado'}`}>
        {stockDisponible == null
          ? 'Disponible'
          : disponible
            ? `Stock disponible: ${stockDisponible}`
            : 'Agotado'}
      </p>

      <div className="producto-footer">
        <span>{precio}</span>
        <button
          type="button"
          onClick={handleAgregar}
          disabled={!disponible}
          className="producto-agregar"
          aria-label={`Añadir ${nombre} al carrito`}
        >
          {disponible ? '🛒 Añadir al carrito' : 'Agotado'}
        </button>
      </div>
    </article>
  )
}

export default Productcard
