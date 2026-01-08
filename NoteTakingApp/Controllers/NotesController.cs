using Microsoft.AspNetCore.Mvc;
using NoteTakingApp.Data;
using NoteTakingApp.Models;
using NoteTakingApp.ViewModels;

namespace NoteTakingApp.Controllers
{
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public NotesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // READ: Display all notes
        [HttpGet]
        public IActionResult Index()
        {
            var notes = _dbContext.Notes.OrderByDescending(x => x.DateModified).ToList();
            return View(notes);
        }

        // READ: View individual note
        [HttpGet]
        public IActionResult Details(int id)
        {
            var note = _dbContext.Notes.Find(id);
            
            if (note == null)
            {
                TempData["Error"] = "Note not found.";
                return RedirectToAction("Index");
            }
            
            return View(note);
        }

        // CREATE: Show add form
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // CREATE: Process add form
        [HttpPost]
        public IActionResult Add(NoteViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var note = new Note
            {
                Title = viewModel.Title,
                Content = viewModel.Content,
                Category = viewModel.Category,
                IsImportant = viewModel.IsImportant,
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now
            };

            _dbContext.Notes.Add(note);
            _dbContext.SaveChanges();
            
            TempData["Success"] = "Note added successfully!";
            return RedirectToAction("Index");
        }

        // UPDATE: Show edit form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var note = _dbContext.Notes.Find(id);
            
            if (note == null)
            {
                TempData["Error"] = "Note not found.";
                return RedirectToAction("Index");
            }

            var viewModel = new NoteViewModel
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                Category = note.Category,
                IsImportant = note.IsImportant,
                DateCreated = note.DateCreated,
                DateModified = note.DateModified
            };

            return View(viewModel);
        }

        // UPDATE: Process edit form
        [HttpPost]
        public IActionResult Edit(NoteViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var note = _dbContext.Notes.Find(viewModel.Id);
            
            if (note == null)
            {
                TempData["Error"] = "Note not found.";
                return RedirectToAction("Index");
            }

            // Update properties
            note.Title = viewModel.Title;
            note.Content = viewModel.Content;
            note.Category = viewModel.Category;
            note.IsImportant = viewModel.IsImportant;
            note.DateModified = DateTime.Now;

            _dbContext.SaveChanges();
            
            TempData["Success"] = "Note updated successfully!";
            return RedirectToAction("Details", new { id = note.Id });
        }

        // DELETE: Delete note
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var note = _dbContext.Notes.Find(id);
            
            if (note == null)
            {
                TempData["Error"] = "Note not found.";
                return RedirectToAction("Index");
            }

            _dbContext.Notes.Remove(note);
            _dbContext.SaveChanges();
            
            TempData["Success"] = "Note deleted successfully!";
            return RedirectToAction("Index");
        }

        // SEARCH: Filter notes
        [HttpGet]
        public IActionResult Search(string searchTerm, string category)
        {
            var notes = _dbContext.Notes.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                notes = notes.Where(n => n.Title.Contains(searchTerm) || n.Content.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                notes = notes.Where(n => n.Category == category);
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCategory = category;
            ViewBag.Categories = _dbContext.Notes.Select(n => n.Category).Distinct().ToList();

            return View("Index", notes.OrderByDescending(x => x.DateModified).ToList());
        }
    }
}