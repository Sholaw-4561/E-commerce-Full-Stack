import { useEffect, useState } from 'react'
import '../BannerInteractivo.css'

// Tiempo entre promociones, expresado en milisegundos (10 000 ms = 10 s).
const INTERVALO_PROMOCION_MS = 5000

// Contenido de cada diapositiva. Cada objeto contiene los textos, la foto, el icono y su enlace.
const promociones = [
  {
    etiqueta: 'Potencia para tus proyectos a lo grande ',
    titulo: 'Tu próxima laptop te espera pronto ',
    descripcion: 'Encuentra equipos para estudair y jugar toda tu vida ',
    icono: '💻',
    llamada: 'Explorar laptops',
  },
  {
    etiqueta: 'Sonido unico y espacialemente para todos ',
    titulo: 'Lleva tu música contigo siempre ',
    descripcion: 'Descubre auriculares del dia a dia',
    icono: '🎧',
    llamada: 'Ver audifonos',
  },
  {
    etiqueta: 'Lotiwquit',
    titulo: 'con que jugaras??',
    descripcion: 'Completa tu area y disfruta tu nuevo teclado',
    icono: '😎',
    llamada: 'ver teclados',
  },
]

function BannerInteractivo() {
  // Índice de la promoción visible; 0 corresponde al primer elemento del arreglo.
  const [promocionActual, setPromocionActual] = useState(0)
  // Obtiene el objeto completo que corresponde al índice seleccionado.
  const promocion = promociones[promocionActual]

  // Programa el cambio automático y lo cancela cuando el componente sale de la página.
  useEffect(() => {
    const temporizador = window.setInterval(() => {
      // Suma uno al índice y vuelve a cero después de la última promoción.
      setPromocionActual((actual) => (actual + 1) % promociones.length)
    }, INTERVALO_PROMOCION_MS)

    return () => window.clearInterval(temporizador)
  }, [])

  // Cambia la promoción al pulsar un indicador. El módulo permite volver al inicio
  // si el índice queda fuera del arreglo.
  const mostrarPromocion = (indice) => {
    setPromocionActual((indice + promociones.length) % promociones.length)
  }

  // El id "ofertas" conecta el banner con el enlace correspondiente del menú.
  return (
    <section
      id="ofertas"
      className="banner-interactivo"
      aria-label="Promociones destacadas"
      aria-roledescription="carrusel"
    >
      {/* Agrupa el texto de la oferta y su imagen en la misma diapositiva. */}
      <div
        className="banner-contenido"
        aria-live="polite"
        aria-atomic="true"
      >
        <div
          className="banner-texto"
          role="group"
          aria-roledescription="diapositiva"
          aria-label={`${promocionActual + 1} de ${promociones.length}`}
        >
          {/* El aria-label anterior identifica el número de diapositiva para lectores de pantalla. */}
          <span className="banner-etiqueta">{promocion.etiqueta}</span>
          <h2>{promocion.titulo}</h2>
          <p>{promocion.descripcion}</p>
          <a className="banner-llamada" href="#productos">
            {promocion.llamada}
            {/* La flecha solo decora el enlace; se oculta a lectores de pantalla. */}
            <span aria-hidden="true"> →</span>
          </a>
        </div>

        {/* Usa el icono de cada oferta como elemento visual destacado. */}
        <div className="banner-visual">
          <div className="banner-producto" aria-hidden="true">
            <span className="banner-icono">{promocion.icono}</span>
            <span className="banner-sello">Oferta destacada</span>
          </div>
        </div>
      </div>

      {/* Genera un botón por cada promoción para permitir cambiarla manualmente. */}
      <div className="banner-controles" aria-label="Controles de promociones">
        <div className="banner-indicadores">
          {promociones.map((item, indice) => (
            <button
              key={item.titulo}
              className={`banner-indicador ${indice === promocionActual ? 'activo' : ''}`}
              type="button"
              onClick={() => mostrarPromocion(indice)}
              aria-label={`Mostrar promoción ${indice + 1}: ${item.etiqueta}`}
              aria-pressed={indice === promocionActual}
            />
          ))}
        </div>
      </div>
    </section>
  )
}

export default BannerInteractivo