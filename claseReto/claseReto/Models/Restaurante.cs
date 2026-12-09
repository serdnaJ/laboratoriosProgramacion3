using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace claseReto.Models
{
    public class Restaurante
    {
        [Key]
        public int IdRestaurante { get; set; }
        [Required]
        public string nombreRestaurante { get; set; }
        [Required]
        public string direccionRestaurante { get; set; }
        [Range(1, 1000)]
        public decimal calificacionRestaurante { get; set; }
        [Required]
        public string tipoComidaRestaurante { get; set; }
        [Required]
        public decimal precioPromedioRestaurante { get; set; }
        [Required]
        public string horarioAtencionRestaurante { get; set; }
    }
}