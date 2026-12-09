namespace S3P4.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Estudiantes",
                c => new
                    {
                        estudianteId = c.Int(nullable: false, identity: true),
                        estudianteNombre = c.String(nullable: false),
                        estudianteEdad = c.Int(nullable: false),
                        estudianteCarrera = c.String(),
                    })
                .PrimaryKey(t => t.estudianteId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Estudiantes");
        }
    }
}
