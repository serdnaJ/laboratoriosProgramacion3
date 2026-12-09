using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace AlcatrazDiscotecaMVC.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NombreCliente { get; set; }

        [Required]
        public string TipoMesa { get; set; }

        [Required]
        public int NumeroPersonas { get; set; }

        [Required]
        public decimal ValorTotal { get; set; }

        [Required]
        public int EventoId { get; set; }

        public virtual ICollection<Reserva> Reservas { get; set; }
    }
}