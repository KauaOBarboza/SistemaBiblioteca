using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuCliente
{
    public static void Executar(Biblioteca biblioteca, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine("------------------");
        Console.WriteLine("Biblioteca virtual");
        Console.WriteLine("------------------");
        Console.WriteLine("1-Consultar Catalogo");
        Console.WriteLine("2-Fazer emprestimo de um Livro");
        Console.WriteLine("3-Devolver Livro");
        string resposta = Console.ReadLine()!;

        switch (resposta)
        {
            case "1":
                MenuConsultarCatalogo.Executar(biblioteca, usuario);
                break;
            case "2":
                MenuEmprestimoLivro.Executar(biblioteca, usuario);
                break;
            case "3":
                //MenuDevolver
                break;
            default:
                Console.WriteLine("Insira uma opção valida");
                break;
        }
    }
}
