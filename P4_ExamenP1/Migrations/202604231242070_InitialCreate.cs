namespace P4_ExamenP1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Guerreroes",
                c => new
                    {
                        GuerreroId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Raza = c.String(),
                        NivelPoder = c.Int(nullable: false),
                        Transformacion = c.String(),
                    })
                .PrimaryKey(t => t.GuerreroId);
            
            CreateTable(
                "dbo.Tecnicas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreTecnica = c.String(),
                        Tipo = c.String(),
                        NivelDano = c.Int(nullable: false),
                        GuerreroId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Guerreroes", t => t.GuerreroId, cascadeDelete: true)
                .Index(t => t.GuerreroId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tecnicas", "GuerreroId", "dbo.Guerreroes");
            DropIndex("dbo.Tecnicas", new[] { "GuerreroId" });
            DropTable("dbo.Tecnicas");
            DropTable("dbo.Guerreroes");
        }
    }
}
