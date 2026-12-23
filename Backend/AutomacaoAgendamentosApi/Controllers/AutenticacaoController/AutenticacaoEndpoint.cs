using AutomacaoAgendamentos.Service.Interfaces;
using AutomacaoAgendamentosApi.DTOs.Requests;
using AutomacaoAgendamentosApi.DTOs.Responses;
using AutomacaoAgendamentosApi.Extensions;
using AutomacaoAgendamentosApi.Security;
using FastEndpoints;
using FastEndpoints.Security;
using Microsoft.Extensions.Options;

namespace AutomacaoAgendamentosApi.Controllers.AutenticacaoControllers;

/// <summary>
/// Login único para profissionais e clientes. Devolve um token JWT com o perfil (role)
/// e os ids do usuário (IdProfissional/IdEstabelecimento ou IdCliente) como claims.
/// </summary>
public class AutenticacaoEndpoint(
    IAutenticacaoService autenticacaoService,
    IOptions<JwtConfiguracao> jwtOptions) : Endpoint<LoginRequest, LoginResponse>
{
    public override void Configure()
    {
        Post("/autenticacao");
        AllowAnonymous();
        Tags("Autenticação");

        Description(d => d
            .Produces<LoginResponse>(200)
            .ProducesProblem(400)
            .ProducesProblem(401));
    }

    public override async Task HandleAsync(LoginRequest request, CancellationToken ct)
    {
        var resultado = await autenticacaoService.Autenticar(request.Login, request.Senha, ct);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct))
            return;

        var usuario = resultado.Dados!;
        var jwt = jwtOptions.Value;
        var expiraEm = DateTime.UtcNow.AddHours(jwt.ExpiracaoHoras);

        var token = JwtBearer.CreateToken(o =>
        {
            o.SigningKey = jwt.ChaveAssinatura;
            o.ExpireAt = expiraEm;

            o.User.Roles.Add(usuario.Perfil.ToString());
            if (usuario.IsAdmin)
                o.User.Roles.Add(Perfis.Admin);

            o.User[ClaimsDoSistema.IdUsuario] = usuario.IdUsuario.ToString();
            o.User[ClaimsDoSistema.Nome] = usuario.Nome;

            if (usuario.IdProfissional is not null)
                o.User[ClaimsDoSistema.IdProfissional] = usuario.IdProfissional.Value.ToString();

            if (usuario.IdEstabelecimento is not null)
                o.User[ClaimsDoSistema.IdEstabelecimento] = usuario.IdEstabelecimento.Value.ToString();

            if (usuario.IdCliente is not null)
                o.User[ClaimsDoSistema.IdCliente] = usuario.IdCliente.Value.ToString();
        });

        await Send.OkAsync(new LoginResponse
        {
            Token = token,
            ExpiraEm = expiraEm,
            Perfil = usuario.Perfil.ToString(),
            Nome = usuario.Nome,
            IdProfissional = usuario.IdProfissional,
            IdEstabelecimento = usuario.IdEstabelecimento,
            IdCliente = usuario.IdCliente,
            IsAdmin = usuario.IsAdmin
        }, ct);
    }
}
