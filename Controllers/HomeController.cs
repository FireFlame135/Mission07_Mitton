using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission07_Mitton.Models;
using System.Linq;

namespace Mission07_Mitton.Controllers
{
    public class HomeController : Controller
    {
        // EF context used for querying and saving movie data.
        private MovieContext _context;

        public HomeController(MovieContext temp)
        {
            _context = temp;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Joel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            // Reuse the same form for both create and edit workflows.
            return View(new Movie());
        }

        [HttpPost]
        public IActionResult AddMovie(Movie response)
        {
            // Only save when validation attributes in the model pass.
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();

                return View("Confirmation", response);
            }

            return View(response);
        }

        [HttpGet]
        public IActionResult MovieList()
        {
            // Eager-load category names so the list view can show friendly labels.
            var movies = _context.Movies
                .Include(x => x.Category)
                .OrderBy(x => x.Title)
                .ToList();

            return View(movies);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Load the existing row and send it back through the AddMovie form.
            var recordToEdit = _context.Movies
                .Single(x => x.MovieId == id);

            return View("AddMovie", recordToEdit);
        }

        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            // Persist edits and return to the list on success.
            if (ModelState.IsValid)
            {
                _context.Update(updatedInfo);
                _context.SaveChanges();

                return RedirectToAction("MovieList");
            }

            return View("AddMovie", updatedInfo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            // Show a confirmation page before deleting the selected movie.
            var recordToDelete = _context.Movies
                .Single(x => x.MovieId == id);

            return View(recordToDelete);
        }

        [HttpPost]
        public IActionResult Delete(Movie application)
        {
            // Remove the record after confirmation.
            _context.Movies.Remove(application);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }
    }
}