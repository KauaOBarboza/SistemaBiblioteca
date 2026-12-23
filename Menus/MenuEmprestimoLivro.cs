using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuEmprestimoLivro
{
    public static void Executar(Biblioteca biblioteca, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine("---------------------");
        Console.WriteLine("Emprestimos de livros");
        Console.WriteLine("---------------------\n");
        Console.WriteLine("Digite o Id do livro que deseja ler:");
        int resposta = int.Parse(Console.ReadLine()!);

        foreach(var livro in biblioteca.Livros)
        {
            if(resposta == livro.IdentificadorLivro)
            {
                //livro.EmprestarLivro(usuario);
                //usuario.LivrosUsuario.Add(livro);
                //Emprestimo e = new(livro, usuario, biblioteca);
                //biblioteca.RegistrarEmprestimo(e);
                //break;
            }
            else
            {
                Console.WriteLine("Insira um ID valido");
            }
        }
    }
}
