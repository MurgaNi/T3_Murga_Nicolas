using System;
using System.ComponentModel.DataAnnotations;

namespace T3_Murga_Nicolas.Models
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del libro es obligatorio.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor del libro es obligatorio.")]
        [Display(Name = "Autor")]
        public string Autor { get; set; }

        [Required(ErrorMessage = "El tema o asunto del libro es obligatorio.")]
        [Display(Name = "Tema")]
        public string Tema { get; set; }

        [Required(ErrorMessage = "La editorial es obligatoria.")]
        [Display(Name = "Editorial")]
        public string Editorial { get; set; }

        [Required(ErrorMessage = "El año de publicación es obligatorio.")]
        [Range(1900, 3000, ErrorMessage = "El año de publicación debe estar entre 1900 y 3000.")]
        [Display(Name = "Año de Publicación")]
        public int AnioPublicacion { get; set; }

        [Required(ErrorMessage = "La cantidad de páginas es obligatoria.")]
        [Range(10, 1000, ErrorMessage = "El número de páginas debe estar entre 10 y 1000.")]
        [Display(Name = "Páginas")]
        public int Paginas { get; set; }

        [Required(ErrorMessage = "La categoría del libro es obligatoria.")]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; }

        [Required(ErrorMessage = "El tipo de material es obligatorio.")]
        [Display(Name = "Material")]
        public string Material { get; set; }

        [Required(ErrorMessage = "El número de copias disponibles es obligatorio.")]
        [Range(1, 20, ErrorMessage = "La cantidad de copias debe estar entre 1 y 20.")]
        [Display(Name = "Copias")]
        public int Copias { get; set; }
    }
}