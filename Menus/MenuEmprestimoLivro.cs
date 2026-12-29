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
        int id = 0;
        Livro l = null;
        int resposta = int.Parse(Console.ReadLine()!);

        foreach(var livro in biblioteca.Livros)
        {
            if(resposta == livro.IdentificadorLivro)
            {
                id = resposta;
                l = livro;
            }
            else
            {
                continue;
            }
        }
        if(resposta == id)
        {
            biblioteca.RegistrarEmprestimo(l, usuario, biblioteca);
        }
        else
        {
            Console.WriteLine("ID invalido, Esse livro não esta no catalogo. ");
        }
        Console.WriteLine("Pressione Enter para continuar!");
        Console.ReadLine();
        MenuCliente.Executar(biblioteca, usuario);
    }
}
