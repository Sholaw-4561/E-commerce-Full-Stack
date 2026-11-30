import { useState } from 'react'

function ImagenConFuente({ src, alt, className, onError }) {
  const [fallo, setFallo] = useState(false)

  return (
    <div className={`imagen-producto ${className}`.trim()}>
      {src && !fallo ? (
        <img
          src={src}
          alt={alt}
          loading="lazy"
          onError={() => {
            setFallo(true)
            onError?.()
          }}
        />
      ) : (
        <span role={alt ? 'img' : undefined} aria-label={alt || undefined} aria-hidden={!alt || undefined}>
          📦
        </span>
      )}
    </div>
  )
}

function ImagenProducto({ src, alt = '', className = '', onError }) {
  const fuente = typeof src === 'string' ? src.trim() : ''
  return <ImagenConFuente key={fuente} src={fuente} alt={alt} className={className} onError={onError} />
}

export default ImagenProducto
