using AutomacaoAgendamentosApi.DTOs.Requests;
using FastEndpoints;
using FluentValidation;

namespace AutomacaoAgendamentosApi.DTOs.Validators;

public class RemarcarAgendamentoRequestValidator : Validator<RemarcarAgendamentoRequest>
{
    public RemarcarAgendamentoRequestValidator()
    {
        RuleFor(x => x.IdAgendamento)
            .GreaterThan(0)
            .WithMessage("Agendamento inválido.");

        RuleFor(x => x.Data)
            .NotEmpty()
            .WithMessage("Informe a nova data.");

        RuleFor(x => x.HoraInicio)
            .GreaterThanOrEqualTo(TimeSpan.Zero)
            .LessThan(TimeSpan.FromDays(1))
            .WithMessage("Hora inicial inválida.");

        RuleFor(x => x.UsuarioAtualizacao)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("Informe o usuário (até 20 caracteres).");
    }
}
