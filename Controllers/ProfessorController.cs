using Microsoft.AspNetCore.Mvc;
using Revision.Models;
using Revision.Subject;

namespace Revision.Controllers;

public class ProfessorController : Controller
{
    private readonly ProfessorService _professorService;

    public ProfessorController(ProfessorService professorService)
    {
        _professorService = professorService;
    }
    
    [HttpGet]
    public IActionResult Index()
    {

        var _professors = _professorService.getAllProfessors();
        
        return View(_professors);
    }


    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Title = "Add Professor";
        return View();
    }

    [HttpPost]
    public IActionResult Create(Professor professor)
    {
        if (ModelState.IsValid)
        {
            _professorService.createProfessor(professor);
            return RedirectToAction("Index");
        }

        return View(professor);
    }

    [HttpGet]
    public IActionResult Delete(long id)
    {
        _professorService.DeleteProfessor(id);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Detail(long id)
    {
        ViewData["title"] = "Professor Details";
        var professor = _professorService.GetProfessorById(id);
        return View(professor);
    }


    [HttpGet]
    public IActionResult Edit(long id)
    {
        var professor = _professorService.GetProfessorById(id);
        return View(professor);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Professor professor)
    {
        if (ModelState.IsValid)
        {
            _professorService.UpdateProfessor(professor);       
            return RedirectToAction("Index");
        }
        return View("Detail", professor);
    }
    
    
    
    
}