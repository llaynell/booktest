using System.ComponentModel.DataAnnotations;

namespace Books.Data.Models
{
    public class Book
    {
        public const int TextMaxLength = 200;

        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(TextMaxLength, ErrorMessage = "Title cannot exceed 200 characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(TextMaxLength, ErrorMessage = "Author cannot exceed 200 characters.")]
        [Display(Name = "Author")]
        public string Author { get; set; }

        [Range(1, 9999, ErrorMessage = "Enter a valid publication year.")]
        [Display(Name = "Publication year")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "Table of contents is required.")]
        [Display(Name = "Table of contents")]
        public string ContentsXml { get; set; }
    }
}
