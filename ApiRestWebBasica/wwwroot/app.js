const tablaProductos = document.getElementById('tablaProductos');
const formProducto = document.getElementById('formProducto');
const mensaje = document.getElementById('mensaje');
const btnRecargar = document.getElementById('btnRecargar');

const apiUrl = '/api/productos';

async function cargarProductos() {
    tablaProductos.innerHTML = '<tr><td colspan="6">Cargando productos...</td></tr>';

    try {
        const respuesta = await fetch(apiUrl);
        const productos = await respuesta.json();

        if (productos.length === 0) {
            tablaProductos.innerHTML = '<tr><td colspan="6">No hay productos registrados.</td></tr>';
            return;
        }

        tablaProductos.innerHTML = productos.map(producto => `
            <tr>
                <td>${producto.id}</td>
                <td>${producto.nombre}</td>
                <td>Q ${Number(producto.precio).toFixed(2)}</td>
                <td>${producto.stock}</td>
                <td>${producto.categoria}</td>
                <td>
                    <button class="boton-eliminar" onclick="eliminarProducto(${producto.id})">Eliminar</button>
                </td>
            </tr>
        `).join('');
    } catch (error) {
        tablaProductos.innerHTML = '<tr><td colspan="6">No se pudo conectar con la API.</td></tr>';
    }
}

formProducto.addEventListener('submit', async (evento) => {
    evento.preventDefault();

    const producto = {
        nombre: document.getElementById('nombre').value,
        precio: Number(document.getElementById('precio').value),
        stock: Number(document.getElementById('stock').value),
        categoria: document.getElementById('categoria').value
    };

    try {
        const respuesta = await fetch(apiUrl, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(producto)
        });

        if (!respuesta.ok) {
            throw new Error('Error al guardar');
        }

        mensaje.textContent = 'Producto guardado correctamente.';
        formProducto.reset();
        cargarProductos();
    } catch (error) {
        mensaje.textContent = 'No se pudo guardar el producto.';
    }
});

async function eliminarProducto(id) {
    try {
        const respuesta = await fetch(`${apiUrl}/${id}`, {
            method: 'DELETE'
        });

        if (!respuesta.ok) {
            throw new Error('Error al eliminar');
        }

        mensaje.textContent = 'Producto eliminado correctamente.';
        cargarProductos();
    } catch (error) {
        mensaje.textContent = 'No se pudo eliminar el producto.';
    }
}

btnRecargar.addEventListener('click', cargarProductos);
cargarProductos();
