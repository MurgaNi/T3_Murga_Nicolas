using Microsoft.AspNetCore.Mvc;
using T3_Murga_Nicolas.Data;
using T3_Murga_Nicolas.Models;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace T3_Murga_Nicolas.Controllers
{
    public class LibroController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LibroController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            IEnumerable<Libro> lista = _db.Libro;
            return View(lista);
        }

        [Authorize]
        public IActionResult Crear()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _db.Libro.Add(libro);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        [Authorize]
        public IActionResult Editar(int? Id)
        {
            if (Id == null || Id == 0) return NotFound();
            var obj = _db.Libro.Find(Id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _db.Libro.Update(libro);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        [Authorize]
        public IActionResult Eliminar(int? Id)
        {
            if (Id == null || Id == 0) return NotFound();
            var obj = _db.Libro.Find(Id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(Libro libro)
        {
            if (libro == null) return NotFound();
            _db.Libro.Remove(libro);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}