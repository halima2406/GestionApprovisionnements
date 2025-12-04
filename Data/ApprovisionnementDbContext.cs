using GestionApprovisionnements.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionApprovisionnements.Data
{
    
    public class ApprovisionnementDbContext : DbContext
    {
        
        public DbSet<Fournisseur> Fournisseurs { get; set; } = null!;
        
       
        public DbSet<Article> Articles { get; set; } = null!;
    
        public DbSet<Approvisionnement> Approvisionnements { get; set; } = null!;
        
      
        public DbSet<DetailApprovisionnement> DetailsApprovisionnement { get; set; } = null!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Fournisseur>()
                .ToTable("fournisseurs");
       
            modelBuilder.Entity<Fournisseur>()
                .Property(f => f.NomFournisseur)
                .IsRequired()
                .HasMaxLength(100);
            
            
            modelBuilder.Entity<Fournisseur>()
                .Property(f => f.Telephone)
                .HasMaxLength(20);
            
          
            modelBuilder.Entity<Fournisseur>()
                .Property(f => f.Adresse)
                .HasMaxLength(255);
            
            
            modelBuilder.Entity<Article>()
                .ToTable("articles");
            
 
            modelBuilder.Entity<Article>()
                .Property(a => a.NomArticle)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<Article>()
                .Property(a => a.PrixUnitaire)
                .HasColumnType("decimal(10,2)");
            
            
            
            modelBuilder.Entity<Approvisionnement>()
                .ToTable("approvisionnements");
            
            modelBuilder.Entity<Approvisionnement>()
                .Property(a => a.Reference)
                .IsRequired()
                .HasMaxLength(50);
            
            modelBuilder.Entity<Approvisionnement>()
                .HasIndex(a => a.Reference)
                .IsUnique();
            
            modelBuilder.Entity<Approvisionnement>()
                .Property(a => a.MontantTotal)
                .HasColumnType("decimal(15,2)");
            
            modelBuilder.Entity<Approvisionnement>()
                .Property(a => a.Statut)
                .HasConversion<int>(); 
            
            modelBuilder.Entity<Approvisionnement>()
                .Property(a => a.Observations)
                .HasColumnType("TEXT");
            
           modelBuilder.Entity<Approvisionnement>()
                .HasOne(a => a.Fournisseur)          
                .WithMany(f => f.Approvisionnements)  
                .HasForeignKey(a => a.FournisseurId)  
                .OnDelete(DeleteBehavior.Restrict);   
            
            
           modelBuilder.Entity<DetailApprovisionnement>()
                .ToTable("details_approvisionnement");
            
           
            modelBuilder.Entity<DetailApprovisionnement>()
                .Property(d => d.PrixUnitaire)
                .HasColumnType("decimal(10,2)");
            

            modelBuilder.Entity<DetailApprovisionnement>()
                .Property(d => d.Montant)
                .HasColumnType("decimal(15,2)");

            modelBuilder.Entity<DetailApprovisionnement>()
                .HasOne(d => d.Approvisionnement)    
                .WithMany(a => a.Details)            
                .HasForeignKey(d => d.ApprovisionnementId)
                .OnDelete(DeleteBehavior.Cascade); 
            modelBuilder.Entity<DetailApprovisionnement>()
                .HasOne(d => d.Article)               
                .WithMany(a => a.Details)             
                .HasForeignKey(d => d.ArticleId)
                .OnDelete(DeleteBehavior.Restrict);  
        }
        
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
          
            optionsBuilder.UseMySql(
                "Server=localhost;Port=8889;Database=GestionApprovisionnements;User=root;Password=root;",
                new MySqlServerVersion(new Version(8, 0, 40)) 
            );
        }
    }
}

