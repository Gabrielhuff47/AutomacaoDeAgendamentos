using AutomacaoAgendamentosApi.DTOs.Requests;
using FastEndpoints;
using FluentValidation;

namespace AutomacaoAgendamentosApi.DTOs.Validators;

public class CadastroClienteRequestValidator : Validator<CadastroClienteRequest>
{
    public CadastroClienteRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(60);

        RuleFor(x => x.Telefone)
            .Must(t => QuantidadeDigitos(t) is >= 10 and <= 13)
            .WithMessage("Telefone inválido. Informe DDD + número.");

        RuleFor(x => x.Cpf)
            .Must(cpf => QuantidadeDigitos(cpf) == 11 && cpf!.All(char.IsDigit))
            .When(x => !string.IsNullOrWhiteSpace(x.Cpf))
            .WithMessage("CPF deve ter 11 dígitos, sem pontuação.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .MaximumLength(150)
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("E-mail inválido.");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Informe o login.")
            .Length(3, 50).WithMessage("O login deve ter entre 3 e 50 caracteres.");

        RuleFor(x => x.Senha)
            .MinimumLength(6).WithMessage("A senha deve ter pelo menos 6 caracteres.");
    }

    private static int QuantidadeDigitos(string? valor)
        => valor?.Count(char.IsDigit) ?? 0;
}
