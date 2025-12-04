using GestionApprovisionnements.Data;
using GestionApprovisionnements.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionApprovisionnements.Services.Impl
{
    public class ArticleService : IArticleService
    {
        private readonly ApprovisionnementDbContext _context;
        
        public ArticleService(ApprovisionnementDbContext context)
        {
            _context = context;
        }
        
        
        public async Task<List<Article>> GetAllAsync()
        {
            return await _context.Articles
                .OrderBy(a => a.NomArticle)
                .ToListAsync();
        }
        
        
        public async Task<Article?> GetByIdAsync(int id)
        {
            return await _context.Articles.FindAsync(id);
        }
        
        
        public async Task<Article> CreateAsync(Article article)
        {
            _context.Articles.Add(article);
            await _context.SaveChangesAsync();
            return article;
        }
    }
}
