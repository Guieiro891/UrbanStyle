using UrbanStyle.Application.Interfaces;

namespace UrbanStyle.Infrastructure.Security;

public class GeradorDeHashBCrypt : IGeradorDeHash
{
    public string GerarHash(string senha)
    {
        return BCrypt.Net.BCrypt.HashPassword(senha);
    }

    public bool VerificarSenha(string senha, string senhaHash)
    {
        return BCrypt.Net.BCrypt.Verify(senha, senhaHash);
    }
}
