import compuImg from '../img/compu.jpg'
import monitorImg from '../img/Monitor.jpg'
import audifonosImg from '../img/Audifonos.webp'
import mouseGamerImg from '../img/mousegamer.jpg'
import tecladoImg from '../img/teclado.jpg'

const products = [
  {
    id: 1,
    imagen: compuImg,
    nombre: 'Laptop Gamer',
    descripcion: 'Potencia y rendimiento para jugar, crear y trabajar.',
    categoria: 'Computadoras',
    precio: 18500,
    stock: 4,
  },
  {
    id: 2,
    imagen: monitorImg,
    nombre: 'Monitor 24" 144Hz',
    descripcion: 'Imagen fluida y nítida para una experiencia inmersiva.',
    categoria: 'Monitores',
    precio: 3200,
    stock: 7,
  },
  {
    id: 3,
    imagen: audifonosImg,
    nombre: 'Audífonos Inalámbricos',
    descripcion: 'Sonido envolvente para disfrutar tu música donde quieras.',
    categoria: 'Audio',
    precio: 1200,
    stock: 10,
  },
  {
    id: 4,
    imagen: mouseGamerImg,
    nombre: 'Mouse Gamer',
    descripcion: 'Precisión y comodidad para cada movimiento.',
    categoria: 'Periféricos',
    precio: 850,
    stock: 12,
  },
  {
    id: 5,
    imagen: tecladoImg,
    nombre: 'Teclado Mecánico',
    descripcion: 'Respuesta precisa y escritura cómoda en cada partida.',
    categoria: 'Periféricos',
    precio: 1450,
    stock: 6,
  },
]

export default products