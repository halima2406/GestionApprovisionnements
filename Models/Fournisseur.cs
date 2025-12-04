namespace GestionApprovisionnements.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }
        
        public required string NomFournisseur { get; set; }
        
        public string? Telephone { get; set; }
        
        public string? Adresse { get; set; }
        
        public ICollection<Approvisionnement>? Approvisionnements { get; set; }
    }
}

