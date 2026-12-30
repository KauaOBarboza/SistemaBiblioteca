using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Modelos;

internal class Admin : Usuario
{
    public Admin(string nome, string email, string senha, Biblioteca biblioteca) : 
        base(nome, email, senha, biblioteca)
    {
    }
}
