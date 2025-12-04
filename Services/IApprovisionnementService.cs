using GestionApprovisionnements.Models;

namespace GestionApprovisionnements.Services
{
    public interface IApprovisionnementService
    {
        Task<(List<Approvisionnement> Items, int TotalCount)> GetAllAsync(
            DateTime? dateDebut = null,
            DateTime? dateFin = null,
            int pageNumber = 1,
            int pageSize = 5
        );
        
        Task<Approvisionnement?> GetByIdAsync(int id);
        
        Task<Approvisionnement> CreateAsync(Approvisionnement approvisionnement);
        
        Task<Approvisionnement> UpdateAsync(Approvisionnement approvisionnement);
        
        Task DeleteAsync(int id);
        
        Task<string> GenerateReferenceAsync();
    }
}

