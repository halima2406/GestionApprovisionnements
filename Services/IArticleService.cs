using GestionApprovisionnements.Models;

namespace GestionApprovisionnements.Services
{
    public interface IArticleService
    {
        Task<List<Article>> GetAllAsync();
        
        Task<Article?> GetByIdAsync(int id);
        
        Task<Article> CreateAsync(Article article);
    }
}
