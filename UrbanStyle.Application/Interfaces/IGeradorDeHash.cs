

namespace UrbanStyle.Application.Interfaces;

public interface IGeradorDeHash
{
    string GerarHash(string senha);

    bool VerificarSenha(string senha, string senhaHash);
}
