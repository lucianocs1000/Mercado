using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mercado.Models
{
    public class Cidade
    {
        [Key]
        public int CidadeId { get; set; }

        [Required(ErrorMessage = "O Campo Cidade é Requerido")]
        [Display(Name = "Cidade")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O Campo Região é Requerido")]
        [Display(Name = "Região")]
        public int RegiaoId { get; set; }
        public virtual ICollection<Loja> Lojas { get; set; }
        public virtual Regiao Regioes { get; set; }
    }
}