namespace Mercado.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MercadoContext : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bairroes",
                c => new
                    {
                        BairroId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.BairroId);
            
            CreateTable(
                "dbo.Lojas",
                c => new
                    {
                        LojaId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Address = c.String(nullable: false),
                        BairroId = c.Int(nullable: false),
                        Phone = c.String(nullable: false),
                        Logo = c.String(),
                        CidadeId = c.Int(nullable: false),
                        RegiaoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LojaId)
                .ForeignKey("dbo.Bairroes", t => t.BairroId)
                .ForeignKey("dbo.Cidades", t => t.CidadeId)
                .ForeignKey("dbo.Regiaos", t => t.RegiaoId)
                .Index(t => t.BairroId)
                .Index(t => t.CidadeId)
                .Index(t => t.RegiaoId);
            
            CreateTable(
                "dbo.Cidades",
                c => new
                    {
                        CidadeId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        RegiaoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.CidadeId)
                .ForeignKey("dbo.Regiaos", t => t.RegiaoId)
                .Index(t => t.RegiaoId);
            
            CreateTable(
                "dbo.Regiaos",
                c => new
                    {
                        RegiaoId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.RegiaoId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Lojas", "RegiaoId", "dbo.Regiaos");
            DropForeignKey("dbo.Cidades", "RegiaoId", "dbo.Regiaos");
            DropForeignKey("dbo.Lojas", "CidadeId", "dbo.Cidades");
            DropForeignKey("dbo.Lojas", "BairroId", "dbo.Bairroes");
            DropIndex("dbo.Cidades", new[] { "RegiaoId" });
            DropIndex("dbo.Lojas", new[] { "RegiaoId" });
            DropIndex("dbo.Lojas", new[] { "CidadeId" });
            DropIndex("dbo.Lojas", new[] { "BairroId" });
            DropTable("dbo.Regiaos");
            DropTable("dbo.Cidades");
            DropTable("dbo.Lojas");
            DropTable("dbo.Bairroes");
        }
    }
}
