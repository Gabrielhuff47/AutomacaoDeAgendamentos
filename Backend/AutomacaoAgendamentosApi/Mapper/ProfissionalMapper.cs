using AutomacaoAgendamentosApi.DTOs.Responses;
using DefaultNamespace;

namespace AutomacaoAgendamentosApi.Mapper;

public static class ProfissionalMapper
{
   // Login e senha não entram aqui: o service cria o usuário e gera o hash da senha.
   public static ProfissionalEntity ToEntity(this ProfissionalRequest profissionalRequest)
   {
       return new ProfissionalEntity
       {
            Nome = profissionalRequest.Nome,
            Cpf = profissionalRequest.Cpf,
            Email = profissionalRequest.Email,
            Telefone = profissionalRequest.Telefone,
            IdEstabelecimento =  profissionalRequest.IdEstabelecimento,
            IsAdmin =  profissionalRequest.IsAdministrador,
       };
   }

   public static ProfissionalResponse ToResponse(this ProfissionalEntity profissionalEntity)
   {
       return new ProfissionalResponse
       {
           IdProfissional = profissionalEntity.IdProfissional,
           Nome = profissionalEntity.Nome,
           Cpf = profissionalEntity.Cpf,
           Usuario = profissionalEntity.Usuario?.Login ?? string.Empty,
           Email = profissionalEntity.Email,
           Telefone = profissionalEntity.Telefone,
           IdEstabelecimento = profissionalEntity.IdEstabelecimento,
           IsAdministrador = profissionalEntity.IsAdmin,
       };
    }
}
