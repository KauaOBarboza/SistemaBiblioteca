
using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Menus;

internal static class MenuExibirLivrosUsuario
{
    public static void Executar(Usuario usuario, Biblioteca biblioteca)
    {
        Console.Clear();
        Console.WriteLine("------------------");
        Console.WriteLine("Livros Emprestados");
        Console.WriteLine("------------------");

        foreach(var livro in usuario.LivrosUsuario)
        {
            Console.WriteLine($"\nNome do livro: {livro.Nome}");
            Console.WriteLine($"Autor(a): {livro.Autor}");
            Console.WriteLine($"Descrição: {livro.Descricao}");
            Console.WriteLine($"Ano de lançamento: {livro.AnoLancamento}");
            Console.WriteLine($"Editora: {livro.Editora}");

        }

        Console.WriteLine("\nPressione Enter para continuar!");
        Console.ReadLine();
        MenuCliente.Executar(biblioteca, usuario);
    }
}
