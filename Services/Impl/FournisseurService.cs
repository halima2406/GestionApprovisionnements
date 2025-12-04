using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionApprovisionnements.Services.Impl
{
    public class FournisseurService : IFournisseurService
    {

        private readonly ApprovisionnementDbContext _context;
        
        public FournisseurService(ApprovisionnementDbContext context)
        {
            _context = context;
        }
        
        
        public async Task<List<Fournisseur>> GetAllAsync()
        {
            
            return await _context.Fournisseurs
                .OrderBy(f => f.NomFournisseur)
                .ToListAsync();
        }
        
        
        public async Task<Fournisseur?> GetByIdAsync(int id)
        {
            
            return await _context.Fournisseurs.FindAsync(id);
        }
        
        
        public async Task<Fournisseur> CreateAsync(Fournisseur fournisseur)
        {
            
            _context.Fournisseurs.Add(fournisseur);
            await _context.SaveChangesAsync();
            return fournisseur;
        }
    }
}

