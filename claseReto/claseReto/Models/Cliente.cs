using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace claseReto.Models
{
    public class Cliente
    {
        [Key]
        public int CedulaCliente { get; set; }
        [Required]
        public string nombrecliente { get; set; }
        public string apellidocliente { get; set; }
        public string direccioncliente { get; set; }
        [Range(18, 100)]
        public int edadcliente { get; set; }
        [Range(18, 100)]
        public string telefonocliente { get; set; }
        public string correocliente { get; set; }

    }
}