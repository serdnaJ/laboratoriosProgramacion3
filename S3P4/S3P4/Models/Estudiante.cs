using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace S3P4.Models
{
    public class Estudiante
    {
        [Key]
        public int estudianteId { get; set; }
        [Required]
        public string estudianteNombre { get; set; }
        [Range(18,99)]
        public int estudianteEdad { get; set; }
        public string estudianteCarrera { get; set; }
    }
}