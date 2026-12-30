using SitemaBiblioteca.Enums;
using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Menus;

internal static class MenuDevolverLivro
{
    public static void Executar(Biblioteca biblioteca, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine("-------------------");
        Console.WriteLine("Devolução de livros");
        Console.WriteLine("-------------------\n");
        Console.WriteLine("Digite o ID do livro que deseja devolver:");
        int resposta = int.Parse(Console.ReadLine()!);

        ResultadoDevolucao resultado = biblioteca.RegistrarDevolucao(usuario, resposta);

        switch (resultado)
        {
            case ResultadoDevolucao.Sucesso:
                Console.WriteLine("Livro devolvido com sucesso");
                break;
            case ResultadoDevolucao.LivroNaoEncontrado:
                Console.WriteLine("Este livro não esta na sua lista");
                break;
        }


        Console.WriteLine("Pressione Enter para continuar!");
        Console.ReadLine();
        MenuCliente.Executar(biblioteca, usuario);
    }
}
