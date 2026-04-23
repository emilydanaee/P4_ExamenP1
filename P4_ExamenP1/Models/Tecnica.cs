using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace P4_ExamenP1.Models
{
    public class Tecnica
    {
        [Key]
        public int Id { get; set; }
        public string NombreTecnica {get; set;}
        public string Tipo { get; set; }
        public int NivelDano { get; set; }
        public int GuerreroId { get; set; }
        [ForeignKey("GuerreroId")]
        public virtual Guerrero guerreros { get; set; }
    }
}