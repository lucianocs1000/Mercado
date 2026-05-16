using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace Mercado.Models
{
    public class MercadoContext : DbContext
    {
        public MercadoContext() : base("DefaultConnection")
        {
            
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
        }

        public System.Data.Entity.DbSet<Mercado.Models.Cidade> Cidades { get; set; }

        public System.Data.Entity.DbSet<Mercado.Models.Regiao> Regiaos { get; set; }

        public System.Data.Entity.DbSet<Mercado.Models.Bairro> Bairroes { get; set; }

        public System.Data.Entity.DbSet<Mercado.Models.Loja> Lojas { get; set; }
    }
}