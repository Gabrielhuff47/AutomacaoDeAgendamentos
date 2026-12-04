using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentosApi.DTOs.Requests;
using AutomacaoAgendamentosApi.DTOs.Responses;

namespace AutomacaoAgendamentosApi.Mapper;

public static class ClienteMapper
{
    // Login e senha não entram aqui: o service cria o usuário e gera o hash da senha.
    public static ClienteEntity ToEntity(this CadastroClienteRequest request)
    {
        return new ClienteEntity
        {
            Nome = request.Nome.Trim(),
            Telefone = request.Telefone,
            Cpf = string.IsNullOrWhiteSpace(request.Cpf) ? null : request.Cpf,
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim()
        };
    }

    public static ClienteResponse ToResponse(this ClienteEntity entity)
    {
        return new ClienteResponse
        {
            IdCliente = entity.IdCliente,
            Nome = entity.Nome,
            Telefone = entity.Telefone,
            Cpf = entity.Cpf,
            Email = entity.Email,
            Login = entity.Usuario?.Login
        };
    }
}
