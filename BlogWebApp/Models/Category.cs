using System.ComponentModel.DataAnnotations;

namespace BlogWebApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom de la catégorie")]
        public string Name { get; set; } = string.Empty;

        public List<Article>? Articles { get; set; }
    }
}