using System;
using System.Collections.Generic;
using System.Text;
using SitemaBiblioteca.Modelos;

namespace SitemaBiblioteca.Servicos;

internal class Biblioteca
{

    public List<Livro> Livros = new();
    public List<Usuario> Usuarios = new();
    public List<Emprestimo> Emprestimos = new();
    public Dictionary<Usuario, Livro> LivroDoUsuario { get; } = new();


    public void AdicionarUsuario(Usuario usuario)
    {
        Usuarios.Add(usuario);
    }

    public void CadastrarLivro(Livro livro)
    {
        Livros.Add(livro);
    }

}
