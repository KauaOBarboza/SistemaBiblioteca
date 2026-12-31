using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;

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
        Console.WriteLine("4-Consultar sua lista de livros");
        Console.WriteLine("5-Consultar seus emprestimos");
        string resposta = Console.ReadLine()!;

        switch (resposta)
        {
            case "1":
                MenuConsultarCatalogo.Executar(biblioteca, usuario);
                break;
            case "2":
                MenuFazerEmprestimoLivro.Executar(biblioteca, usuario);
                break;
            case "3":
                MenuDevolverLivro.Executar(biblioteca, usuario);
                break;
            case "4":
                MenuExibirLivrosUsuario.Executar(usuario, biblioteca);
                break;
            case "5":
                //MenuExibirEmprestimos.Executar(biblioteca, usuario);
                break;
            default:
                Console.WriteLine("Insira uma opção valida");
                break;
        }
    }
}
