using CrudSqlServer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudSqlServer.Validators
{
    /// <summary>
    /// Classe para validação da entidade Cliente
    /// </summary>
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            //Validação do campo 'Nome'
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O campo nome é obrigatório.")
                .MinimumLength(8).WithMessage("O nome deve ter no mínimo 8 caracteres.")
                .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");

            //Validação do campo 'Email'
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("O campo email é obrigatório")
                .EmailAddress().WithMessage("O email informado não é válido.");
            //Validação do campo cpf
            RuleFor(c => c.Cpf)
                .NotEmpty().WithMessage("o campo cpf é obrigatorio")
                .Matches("^[0-9]{11}$").WithMessage("o campo cpf deve ter exatamente 11 numeros");
        }
    }
}


