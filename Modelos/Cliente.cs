using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Modelos;

internal class Cliente : Usuario
{
    public Cliente(string nome, string email, string senha, string telefone, string endereco, Biblioteca biblioteca) : 
        base(nome, email, senha, biblioteca)
    {
        Telefone = telefone;
        Endereco = endereco;
    }

    public string Telefone { get; }
    public string Endereco { get; }
}
