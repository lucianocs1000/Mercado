using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mercado.Models
{
    public class Bairro
    {
        [Key]
        public int BairroId { get; set; }

        [Required(ErrorMessage ="O Campo Bairro é Requerido")]
        [Display(Name ="Bairro")]
        public string Name { get; set; }
        public virtual ICollection<Loja> Lojas { get; set; }
        
    }
}