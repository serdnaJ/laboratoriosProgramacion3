using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AlcatrazDiscotecaMVC.Models
{
    public class Evento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Genero { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public int Aforo { get; set; }

        [Required]
        public string Estado { get; set; }
    }
}
