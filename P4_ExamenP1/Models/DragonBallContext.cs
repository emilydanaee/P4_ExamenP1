using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace P4_ExamenP1.Models
{
    public class DragonBallContext : DbContext
    {
        public DragonBallContext() : base("name=DragonBallContext") { }
        public DbSet<Guerrero> Guerreros { get; set; }
        public DbSet<Tecnica> Tecnicas { get; set; }
    }
}