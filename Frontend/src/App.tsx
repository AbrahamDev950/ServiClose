import { Routes, Route } from 'react-router-dom'
import './App.css'

function App() {
  return (
      <Routes>
        <Route path="/" element={<h1>Inicio ServiClose</h1>} />
        <Route path="/negocios" element={<h1>Negocios</h1>} />
        <Route path="/categorias/:id" element={<h1>Categoría</h1>} />
        <Route path="/negocios/:id" element={<h1>Detalle del negocio</h1>} />
        <Route path="*" element={<h1>Página no encontrada</h1>} />
      </Routes>
  )
}

export default App