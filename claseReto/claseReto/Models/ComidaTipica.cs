using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace claseReto.Models
{
    public class ComidaTipica
    {
        [Key]
        public int IdComidaTipica { get; set; }
        [Required]
        public string nombreComida { get; set; }
        public string descripcionComida { get; set; }
        [Range(1, 1000)]
        public decimal precioComida { get; set; }
        [Required]
        public string paisOrigen { get; set; }
        public string ingredientesComida { get; set; }
        public string tipoComida { get; set; }
    }
}