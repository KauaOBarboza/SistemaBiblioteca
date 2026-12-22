using System;
using System.Collections.Generic;
using System.Text;
using SitemaBiblioteca.Modelos;

namespace SitemaBiblioteca.Servicos;

internal class Biblioteca
{

    private List<Livro> livros { get; } =  new();
    public IReadOnlyList<Livro> Livros => livros;

    private List<Usuario> usuarios = new();

    //Aqui foi usado o get. Seria amesma coisa de colocar dentro do get o return a lista original
    public IReadOnlyList<Usuario> Usuarios => usuarios;
    
    public List<Emprestimo> Emprestimos { get; } = new();

    public void AdicionarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public void CadastrarLivro(Livro livro)
    {
        livros.Add(livro);
    }

}
