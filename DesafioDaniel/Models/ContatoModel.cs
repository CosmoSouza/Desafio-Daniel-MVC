using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioDaniel.Models
{
    public class ContatoModel
    {
        [Key]
       
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "O e-mail informado nao e valido!")]
        public string Email { get; set; }
        [Required(ErrorMessage = "O celular é obrigatório")]
        [Phone(ErrorMessage="O celular informado nao e valido!")]
        public string Celular { get; set; }
    }
}
