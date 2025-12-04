using GestionApprovisionnements.Models;

namespace GestionApprovisionnements.Services
{
    public interface IFournisseurService
    {
        Task<List<Fournisseur>> GetAllAsync();
        
        Task<Fournisseur?> GetByIdAsync(int id);
        
        Task<Fournisseur> CreateAsync(Fournisseur fournisseur);
    }
}

