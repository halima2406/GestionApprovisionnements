using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionApprovisionnements.Services.Impl
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly ApprovisionnementDbContext _context;
        
        public ApprovisionnementService(ApprovisionnementDbContext context)
        {
            _context = context;
        }
        
        
        public async Task<(List<Approvisionnement> Items, int TotalCount)> GetAllAsync(
            DateTime? dateDebut = null,
            DateTime? dateFin = null,
            int pageNumber = 1,
            int pageSize = 5)
        {
            
            

            IQueryable<Approvisionnement> query = _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Details!)
                    .ThenInclude(d => d.Article);
            
            
            
            
            
            

            if (dateDebut.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement >= dateDebut.Value);
                
            }
            

            if (dateFin.HasValue)
            {
                query = query.Where(a => a.DateApprovisionnement <= dateFin.Value);
                
            }
            
            
            
            

            int totalCount = await query.CountAsync();
            
            
            
            
            

            query = query.OrderByDescending(a => a.DateApprovisionnement);
            

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            
            
            
            
            

            return (items, totalCount);
            
            
        }
        
        
        
        public async Task<Approvisionnement?> GetByIdAsync(int id)
        {
            
            return await _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Details!)
                    .ThenInclude(d => d.Article)
                .FirstOrDefaultAsync(a => a.Id == id);
            
            
        }
        
        
        public async Task<Approvisionnement> CreateAsync(Approvisionnement approvisionnement)
        {
            
            approvisionnement.Reference = await GenerateReferenceAsync();

            
            
            
            if (approvisionnement.Details != null)
            {
                foreach (var detail in approvisionnement.Details)
                {

                    detail.Montant = detail.Quantite * detail.PrixUnitaire;
                    
                    
                }
            }
            
            
            
            approvisionnement.MontantTotal = approvisionnement.Details?.Sum(d => d.Montant) ?? 0;
            
            
            
            
            
            approvisionnement.DateCreation = DateTime.Now;
            
            
            
            _context.Approvisionnements.Add(approvisionnement);
            await _context.SaveChangesAsync();
            
            
            
            return approvisionnement;
        }
        
        
        public async Task<Approvisionnement> UpdateAsync(Approvisionnement approvisionnement)
        {
            
            if (approvisionnement.Details != null)
            {
                foreach (var detail in approvisionnement.Details)
                {
                    detail.Montant = detail.Quantite * detail.PrixUnitaire;
                }
            }
            
            approvisionnement.MontantTotal = approvisionnement.Details?.Sum(d => d.Montant) ?? 0;
            
            
            _context.Approvisionnements.Update(approvisionnement);
            await _context.SaveChangesAsync();
            
            return approvisionnement;
        }
        
        
        public async Task DeleteAsync(int id)
        {

            var approvisionnement = await _context.Approvisionnements.FindAsync(id);
            
            if (approvisionnement != null)
            {
                
                _context.Approvisionnements.Remove(approvisionnement);
                await _context.SaveChangesAsync();
            }
        }
        
        
        public async Task<string> GenerateReferenceAsync()
        {
            
            var dernierAppro = await _context.Approvisionnements
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync();
            
            
            
            int prochainNumero = 1;
            
            if (dernierAppro != null)
            {

                prochainNumero = dernierAppro.Id + 1;
            }
            
            
            
            int anneeActuelle = DateTime.Now.Year;
            

            string reference = $"APP-{anneeActuelle}-{prochainNumero:D3}";
            
            
            
            return reference;
            
            
        }
    }
}

