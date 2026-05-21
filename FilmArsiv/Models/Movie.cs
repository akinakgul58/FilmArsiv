using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace FilmArsiv.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film Adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Film adı 2-100 karakter arasında olmalıdır.")]
        [Display(Name = "Film Adı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [Display(Name = "Tür")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yönetmen zorunludur.")]
        [Display(Name = "Yönetmen")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        [Range(1888, 2100, ErrorMessage = "Geçerli bir yıl giriniz.")]
        [Display(Name = "Yayın Yılı")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Puan zorunludur.")]
        [Range(1, 10, ErrorMessage = "Puan 1 ile 10 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public decimal Rating { get; set; }

        [Display(Name = "Afiş")]
        public string? PosterPath { get; set; }

        [NotMapped]
        [Display(Name = "Afiş Resmi Yükle")]
        public IFormFile? PosterFile { get; set; }
    }
}