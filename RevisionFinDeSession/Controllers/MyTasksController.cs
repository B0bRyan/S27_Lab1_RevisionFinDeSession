using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(p => p.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            ViewBag.ProjetId = new SelectList(_context.Projects.ToList(), "Id", "Name");
            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ProjetId = new SelectList(_context.Projects.ToList(),"Id","Name");

            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        public async Task<IActionResult> Complete(MyTask myT)
        {
            //var myTasks = await _context.MyTasks.FirstOrDefaultAsync(m => m.Id == myT.Id);
            
            //if(myTasks != null && myTasks.CompletionDate == null)
            //{
            //    myTasks.CompletionDate = DateTime.Now;

            //    //_context.Update(myTasks);
            //    //await _context.SaveChangesAsync();

            //    return Json(myTasks.CompletionDate);

            //}



            return Json(DateTime.Now);
        }


        // TODO: Ajouter une méthode Delete pour supprimer une tâche


    }
}
