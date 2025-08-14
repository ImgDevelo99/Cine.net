using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EjercicioCine.Models;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;

namespace EjercicioCine.Controllers
{
    [Authorize]
    public class CalificacionesController : Controller
    {
        private readonly EjercicioCineContext _context;

        public CalificacionesController(EjercicioCineContext context)
        {
            _context = context;
        }

        // GET: Calificaciones
        public async Task<IActionResult> Index()
        {
            var topRatedMovies = _context.Calificaciones
            .GroupBy(r => r.Pelicula)
            .Select(group => new
            {
                MovieId = group.Key,
                AverageRating = group.Average(r => r.Estrellas),
                MovieName = group.FirstOrDefault().PeliculaNavigation.Titulo
            })
            .OrderByDescending(result => result.AverageRating)
            .Take(5)
            .ToList();


            var movieTitles = topRatedMovies.Select(m => m.MovieName).ToList();
            var ratings = topRatedMovies.Select(m => m.AverageRating).ToList();

            ViewData["MovieTitles"] = JsonConvert.SerializeObject(movieTitles);
            ViewData["Ratings"] = JsonConvert.SerializeObject(ratings);

            return View();

        }

        // GET: Calificaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Calificaciones == null)
            {
                return NotFound();
            }

            var calificacione = await _context.Calificaciones
                .Include(c => c.PeliculaNavigation)
                .FirstOrDefaultAsync(m => m.CalificacionId == id);
            if (calificacione == null)
            {
                return NotFound();
            }

            return View(calificacione);
        }

        // GET: Calificaciones/Create
        [AllowAnonymous]
        public IActionResult Create()
        {
            ViewData["Pelicula"] = new SelectList(_context.Peliculas, "PeliculaId", "PeliculaId");
            return View();
        }

        // POST: Calificaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CalificacionId,Pelicula,Estrellas")] Calificacione calificacione)
        {
            if (ModelState.IsValid)
            {
                _context.Add(calificacione);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index","Peliculas");
            }
            ViewData["Pelicula"] = new SelectList(_context.Peliculas, "PeliculaId", "PeliculaId", calificacione.Pelicula);
            return View();
        }

        // GET: Calificaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Calificaciones == null)
            {
                return NotFound();
            }

            var calificacione = await _context.Calificaciones.FindAsync(id);
            if (calificacione == null)
            {
                return NotFound();
            }
            ViewData["Pelicula"] = new SelectList(_context.Peliculas, "PeliculaId", "PeliculaId", calificacione.Pelicula);
            return View(calificacione);
        }

        // POST: Calificaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CalificacionId,Pelicula,Estrellas")] Calificacione calificacione)
        {
            if (id != calificacione.CalificacionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(calificacione);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CalificacioneExists(calificacione.CalificacionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Pelicula"] = new SelectList(_context.Peliculas, "PeliculaId", "PeliculaId", calificacione.Pelicula);
            return View(calificacione);
        }

        // GET: Calificaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Calificaciones == null)
            {
                return NotFound();
            }

            var calificacione = await _context.Calificaciones
                .Include(c => c.PeliculaNavigation)
                .FirstOrDefaultAsync(m => m.CalificacionId == id);
            if (calificacione == null)
            {
                return NotFound();
            }

            return View(calificacione);
        }

        // POST: Calificaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Calificaciones == null)
            {
                return Problem("Entity set 'EjercicioCineContext.Calificaciones'  is null.");
            }
            var calificacione = await _context.Calificaciones.FindAsync(id);
            if (calificacione != null)
            {
                _context.Calificaciones.Remove(calificacione);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CalificacioneExists(int id)
        {
          return (_context.Calificaciones?.Any(e => e.CalificacionId == id)).GetValueOrDefault();
        }
    }
}
