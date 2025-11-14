using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nov13parcial.Data;
using nov13parcial.Models;

namespace nov13parcial.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly InventarioContext _context;

        public ProductosController(InventarioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> ListarProductos()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToListAsync();

            return Ok(productos);
        }

      
        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = producto.Id }, producto);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Producto>> ObtenerProductoPorId(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditarProducto(int id, [FromBody] Producto productoActualizado)
        {
            if (id != productoActualizado.Id)
                return BadRequest("El Id de la URL no coincide con el del cuerpo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(productoActualizado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var existe = await _context.Productos.AnyAsync(p => p.Id == id);
                if (!existe)
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("ordenados-por-categoria")]
        public async Task<ActionResult<IEnumerable<Producto>>> OrdenarPorCategoria()
        {
            var productosOrdenados = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .OrderBy(p => p.CategoriaId)
                .ThenBy(p => p.Nombre)
                .ToListAsync();

            return Ok(productosOrdenados);
        }


        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Producto>>> BuscarPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe enviar un nombre a buscar.");

            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.Nombre.Contains(nombre))
                .ToListAsync();

            return Ok(productos);
        }

    
        [HttpGet("proveedor/{proveedorId:int}")]
        public async Task<ActionResult<IEnumerable<Producto>>> ListarPorProveedor(int proveedorId)
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.ProveedorId == proveedorId)
                .ToListAsync();

            return Ok(productos);
        }
    }
}
