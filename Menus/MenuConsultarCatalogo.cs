using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuConsultarCatalogo
{
    public static void Executar(Biblioteca biblioteca, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Catalogo de Livros disponiveis");
        Console.WriteLine("-----------------------------\n");

        foreach(var livro in biblioteca.Livros)
        {
            if(!livro.Disponivel)
            {
                continue;
            }
            else
            {
                Console.WriteLine($"\nNome: {livro.Nome}");
                Console.WriteLine($"Autor: {livro.Autor}");
                Console.WriteLine($"Descrição: {livro.Descricao}");
                Console.WriteLine($"Ano Lançamento: {livro.AnoLancamento}");
                Console.WriteLine($"Editora: {livro.Editora}");
                Console.WriteLine($"Id do Livro: {livro.IdentificadorLivro}");

            }
        }
        Console.ReadLine();
        MenuCliente.Executar(biblioteca, usuario);
    }
}
