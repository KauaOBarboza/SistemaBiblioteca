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

    private List<Emprestimo> emprestimos = new();
    public IReadOnlyList<Emprestimo> Emprestimos => emprestimos;
    

    public void AdicionarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public void CadastrarLivro(Livro livro, Usuario usuario)
    {
        switch (usuario)
        {
            case Admin:
                livros.Add(livro);
                break;
            case Cliente:
                Console.WriteLine("Cliente não é permitido cadastrar livros!!");
                break;
            default:
                Console.WriteLine("Insira algo valido");
                break;
        }
        
    }

    public void RegistrarEmprestimo(Livro livro, Usuario usuario, Biblioteca biblioteca)
    {
        if (livro.Disponivel)
        {
            livro.EmprestarLivro(usuario);
            usuario.AdicionarLivroNaListaUsuario(livro);
            Emprestimo e = new(livro, usuario, biblioteca);
            emprestimos.Add(e);
            Console.WriteLine("Emprestimo feito com sucesso, Boa leitura!");
            Console.WriteLine(e.Livro.Nome);
            Console.WriteLine(e.Usuario.Nome);
            Console.WriteLine(e.IdentificadorEmprestimo);
        }
        else
        {
            Console.WriteLine("Livro esta indisponivel no momento.\n");
        }

        
    }

}
