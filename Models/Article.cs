namespace GestionApprovisionnements.Models
{
    public class Article
    {
        public int Id { get; set; }
        
        public required string NomArticle { get; set; }
        
        public decimal PrixUnitaire { get; set; }
        
        public ICollection<DetailApprovisionnement>? Details { get; set; }
    }
}

