using GestionApprovisionnements.Models;
using GestionApprovisionnements.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionApprovisionnements.Controllers
{
    public class ApprovisionnementController : Controller
    {

        private readonly IApprovisionnementService _approService;
        private readonly IFournisseurService _fournisseurService;
        private readonly IArticleService _articleService;
        
        public ApprovisionnementController(
            IApprovisionnementService approService,
            IFournisseurService fournisseurService,
            IArticleService articleService)
        {
            _approService = approService;
            _fournisseurService = fournisseurService;
            _articleService = articleService;
        }
        
        
        public async Task<IActionResult> Index(
            DateTime? dateDebut,
            DateTime? dateFin,
            int pageNumber = 1)
        {
            
            var (approvisionnements, totalCount) = await _approService.GetAllAsync(
                dateDebut,
                dateFin,
                pageNumber,
                pageSize: 5
            );
            
            
            
            
            
            int pageSize = 5;
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            
            
            
            
            
            

            ViewBag.Approvisionnements = approvisionnements;
            

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            

            ViewBag.DateDebut = dateDebut?.ToString("yyyy-MM-dd");
            ViewBag.DateFin = dateFin?.ToString("yyyy-MM-dd");
            
            
            
            return View();
            
            
        }
        
        
        public async Task<IActionResult> Create()
        {
            
            

            ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
            

            ViewBag.Articles = await _articleService.GetAllAsync();
            

            ViewBag.Reference = await _approService.GenerateReferenceAsync();
            
            
            
            return View();
            
            
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Approvisionnement approvisionnement)
        {
            
            

            ModelState.Remove("Fournisseur");
            ModelState.Remove("Details");
            ModelState.Remove("Reference");
            
            if (!ModelState.IsValid)
            {

                ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
                ViewBag.Articles = await _articleService.GetAllAsync();
                ViewBag.Reference = await _approService.GenerateReferenceAsync();
                return View(approvisionnement);
            }
            
            
            
            
            
            try
            {
                await _approService.CreateAsync(approvisionnement);
                
                
                
                
                
                TempData["Success"] = "Approvisionnement créé avec succès !";
                
                
                
                return RedirectToAction(nameof(Index));
                
                
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("", $"Erreur lors de la création : {ex.Message}");
                ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
                ViewBag.Articles = await _articleService.GetAllAsync();
                ViewBag.Reference = await _approService.GenerateReferenceAsync();
                return View(approvisionnement);
            }
        }
        
        
        
        public async Task<IActionResult> Details(int id)
        {
            
            var approvisionnement = await _approService.GetByIdAsync(id);
            
            if (approvisionnement == null)
            {

                return NotFound();
            }
            
            
            return View(approvisionnement);
            
            
        }
        
        
        public async Task<IActionResult> Edit(int id)
        {
            
            var approvisionnement = await _approService.GetByIdAsync(id);
            
            if (approvisionnement == null)
            {
                return NotFound();
            }
            
            
            ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
            ViewBag.Articles = await _articleService.GetAllAsync();
            
            return View(approvisionnement);
            
            
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Approvisionnement approvisionnement)
        {
            
            if (id != approvisionnement.Id)
            {
                return NotFound();
            }
            
            
            ModelState.Remove("Fournisseur");
            ModelState.Remove("Details");
            ModelState.Remove("Reference");
            
            if (!ModelState.IsValid)
            {
                ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
                ViewBag.Articles = await _articleService.GetAllAsync();
                return View(approvisionnement);
            }
            
            try
            {
                
                await _approService.UpdateAsync(approvisionnement);
                
                TempData["Success"] = "Approvisionnement modifié avec succès !";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erreur lors de la modification : {ex.Message}");
                ViewBag.Fournisseurs = await _fournisseurService.GetAllAsync();
                ViewBag.Articles = await _articleService.GetAllAsync();
                return View(approvisionnement);
            }
        }
        
        
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                
                await _approService.DeleteAsync(id);
                
                
                return Json(new { success = true, message = "Approvisionnement supprimé avec succès !" });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = $"Erreur : {ex.Message}" });
            }
            
            
        }
    }
}

