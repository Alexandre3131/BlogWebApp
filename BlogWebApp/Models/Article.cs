using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BlogWebApp.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [Display(Name = "Titre de l'article")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le contenu est requis")]
        [Display(Name = "Contenu de l'article")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Date de publication")]
        public DateTime PublishedDate { get; set; } = DateTime.Now;

        [Display(Name = "Image de couverture")]
        public string? ImagePath { get; set; }

        [NotMapped]
        [Display(Name = "Télécharger une image")]
        public IFormFile? ImageFile { get; set; }

        public int CategoryId { get; set; }

        [Display(Name = "Catégorie de l'article")]
        public Category? Category { get; set; }

        public string? AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        [Display(Name = "Auteur de l'article")]
        public IdentityUser? Author { get; set; }
    }
}