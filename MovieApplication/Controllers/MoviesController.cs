using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;
using X.PagedList;
using X.PagedList.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace MovieApplication.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieApplicationContext _context;
        private readonly IWebHostEnvironment webHostEnvironment;

        public MoviesController(MovieApplicationContext context, IWebHostEnvironment env)
        {
            _context = context;
            webHostEnvironment = env;
        }

        // GET: Movies
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1; // if no page was specified in the querystring, default to the first page (1)
            int pageSize = 5;               // Show 5 movies per page
                                            // Replace the following code in the Index action:
                                            // var movies = await _context.Movie
                                            //     .Include(m => m.Genre)
                                            //     .OrderBy(m => m.Name)
                                            //     .ToPagedList(pageNumber, pageSize);

            // Query from EF Core
            var moviesQuery = _context.Movie
                .Include(m => m.Genre)
                .OrderBy(m => m.Name);

            // Execute the query (async)
            var moviesList = await moviesQuery.ToListAsync();

            // Apply pagination (sync)
            var moviesPaged = moviesList.ToPagedList(pageNumber, pageSize);

            return View(moviesPaged);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genre, "Id", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieApplication.Models.MovieVM model)
        {
            if (model.photo == null)
                return Content("File not uploaded");
            try
            {
                var imagesFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }
                var path = Path.Combine(imagesFolder, model.photo.FileName);
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await model.photo.CopyToAsync(stream);
                }
                model.movie.ImageFile = model.photo.FileName;
                var movie = new Movie
                {
                    Name = model.movie.Name,
                    GenreId = model.movie.GenreId,
                    DateAjoutMovie = model.movie.DateAjoutMovie,
                    ImageFile = model.photo.FileName,
                    Stock = model.movie.Stock
                };
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreId"] = new SelectList(_context.Genre, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,Stock,DateAjoutMovie,ImageFile")] Movie movie, IFormFile photo)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle image upload if a new file is provided
                    if (photo != null && photo.Length > 0)
                    {
                        var imagesFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }
                        
                        // Generate unique filename to avoid conflicts
                        var uniqueFileName = Path.GetFileNameWithoutExtension(photo.FileName) 
                            + "_" + Guid.NewGuid().ToString().Substring(0, 8) 
                            + Path.GetExtension(photo.FileName);
                        
                        var path = Path.Combine(imagesFolder, uniqueFileName);
                        
                        using (FileStream stream = new FileStream(path, FileMode.Create))
                        {
                            await photo.CopyToAsync(stream);
                        }
                        
                        movie.ImageFile = uniqueFileName;
                    }
                    
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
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
            ViewData["GenreId"] = new SelectList(_context.Genre, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
            {
                _context.Movie.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
