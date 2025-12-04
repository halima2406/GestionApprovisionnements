using System.ComponentModel.DataAnnotations.Schema;

namespace GestionApprovisionnements.Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        
        public required string Reference { get; set; }
        
        public DateTime DateApprovisionnement { get; set; }
        
        public decimal MontantTotal { get; set; }
        
        public DateTime DateCreation { get; set; } = DateTime.Now;
        
        public StatutApprovisionnement Statut { get; set; } = StatutApprovisionnement.EnAttente;
        
        public string? Observations { get; set; }
        
        public int FournisseurId { get; set; }
        
        public Fournisseur? Fournisseur { get; set; }
        
        public ICollection<DetailApprovisionnement>? Details { get; set; }
        
        [NotMapped]
        public int NombreArticles => Details?.Count ?? 0;
    }
}

