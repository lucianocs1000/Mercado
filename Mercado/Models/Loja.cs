using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mercado.Models
{
    public class Loja
    {
        [Key]
        public int LojaId { get; set; }


        [Required(ErrorMessage = "O Campo Nome é Requerido")]
        [Display(Name = "Nome")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O Campo Endereço é Requerido")]
        [Display(Name = "Endereço")]
        public string Address { get; set; }


        [Required(ErrorMessage = "O Campo Bairro é Requerido")]
        [Display(Name = "Bairro")]
        public int BairroId { get; set; }
        public virtual Bairro Bairros { get; set; }

        [Required(ErrorMessage = "O Campo Telefone é Requerido")]
        [Display(Name = "telefone")]
        [DataType(DataType
            .PhoneNumber)]
        public string Phone { get; set; }


        [Display(Name = "Image")]
        [DataType(DataType.ImageUrl)]
        public string Logo { get; set; }

        public int CidadeId { get; set; }

        public int RegiaoId { get; set; }

        public virtual Cidade Cidades { get; set; }
        public virtual Regiao Regioes { get; set; }
    }
}