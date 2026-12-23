using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Modelos;

internal class Usuario
{
    public Usuario(string nome, string email, string senha, Biblioteca biblioteca)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
        IdentificadorUsuario = biblioteca.Usuarios.Count + 1;
        livrosUsuario = new();
    }


    private List<Livro> livrosUsuario;
    public IReadOnlyList<Livro> LivrosUsuario => livrosUsuario;
    public string Nome { get; }
    public string Email { get; }
    public string Senha { get; }
    public int IdentificadorUsuario { get; }

    public void AdicionarLivroNaListaUsuario(Livro livro)
    {
        livrosUsuario.Add(livro);
    }
}
