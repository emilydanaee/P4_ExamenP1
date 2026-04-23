using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace P4_ExamenP1.Models
{
    public class Guerrero
    {
        [Key]
        public int GuerreroId { get; set; }
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public int NivelPoder { get; set; }
        public string Transformacion { get; set; }
        public virtual ICollection<Tecnica> Tecnicas { get; set; }
    }
}