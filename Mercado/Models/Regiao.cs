using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mercado.Models
{
    public class Regiao
    {
        [Key]
        public int RegiaoId { get; set; }


        [Required(ErrorMessage = "O Campo Região é Requerido")]
        [Display(Name = "Região")]
        public string Name { get; set; }
        public virtual ICollection<Cidade> Cidades { get; set; }
        public virtual ICollection<Loja> Lojas { get; set; }
    }
}