using System.ComponentModel.DataAnnotations;
using Younessidrissiagrnid.Models;

namespace Younessidrissiagnid.Models
{
    public class BookFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'ISBN est obligatoire")]
        [StringLength(20)]
        public string Isbn { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Le stock doit être entre 0 et 1000")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Veuillez choisir un auteur")]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Veuillez choisir une catégorie")]
        public int CategoryId { get; set; }

        public List<Author> Authors { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}