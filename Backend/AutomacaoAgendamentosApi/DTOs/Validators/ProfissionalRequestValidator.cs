using DefaultNamespace;
using FastEndpoints;
using FluentValidation;

namespace AutomacaoAgendamentosApi.DTOs.Validators;

public class ProfissionalRequestValidator : Validator<ProfissionalRequest>
{
    public ProfissionalRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(60).WithMessage("Informe o nome (até 60 caracteres).");

        RuleFor(x => x.Cpf)
            .Length(11).Must(cpf => cpf.All(char.IsDigit))
            .WithMessage("CPF deve ter 11 dígitos, sem pontuação.");

        RuleFor(x => x.Usuario)
            .NotEmpty().WithMessage("Informe o login.")
            .Length(3, 50).WithMessage("O login deve ter entre 3 e 50 caracteres.");

        RuleFor(x => x.Senha)
            .MinimumLength(6).WithMessage("A senha deve ter pelo menos 6 caracteres.");

        RuleFor(x => x.IdEstabelecimento).GreaterThan(0).WithMessage("Informe o estabelecimento.");
    }
}
