namespace AlcatrazDiscotecaMVC.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Eventoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Genero = c.String(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Aforo = c.Int(nullable: false),
                        Estado = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Reservas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreCliente = c.String(nullable: false),
                        TipoMesa = c.String(nullable: false),
                        NumeroPersonas = c.Int(nullable: false),
                        ValorTotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        EventoId = c.Int(nullable: false),
                        Reserva_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Reservas", t => t.Reserva_Id)
                .Index(t => t.Reserva_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservas", "Reserva_Id", "dbo.Reservas");
            DropIndex("dbo.Reservas", new[] { "Reserva_Id" });
            DropTable("dbo.Reservas");
            DropTable("dbo.Eventoes");
        }
    }
}
