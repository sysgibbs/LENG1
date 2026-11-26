using Microsoft.AspNetCore.Mvc;
using MVC_EF.Data;
using MVC_EF.Models;

namespace MVC_EF.Controllers
{

    public class UsuarioController : Controller
    {
        private readonly DbCons _context;

        public UsuarioController(DbCons context)
        {
            _context = context;
        }

        // Listar
        public IActionResult Index()
        {
            var usuarios =_context.ObtenerUsuarios();
            return View(usuarios);
        }

        // Crear
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Usuario usuario)
        {
            if(ModelState.IsValid && usuario.Nombre is not null)
            {
                _context.InsertarUsuario(usuario.Nombre, usuario.Edad);
                return RedirectToAction("Index");
            }
            return View();
        }

        // Editar
        [HttpGet]
        public IActionResult Actualizar(int id)
        {
            var usuario = _context.ObtenerUsuarioId(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost]
        public IActionResult Actualizar(Usuario usuario)
        {
            if (ModelState.IsValid && !string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                _context.ActualizarUsuario(usuario.Id_Usuario, usuario.Nombre, usuario.Edad);
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        // Eliminar
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var usuario = _context.ObtenerUsuarioId(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost, ActionName("Eliminar")]
        public IActionResult EliminarConfirmado(int id)
        {
          _context.EliminarUsuario(id);
          return RedirectToAction("Index");
        }



    }
}
