using SitemaBiblioteca.Enums;
using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Menus;

internal static class MenuFazerEmprestimoLivro
{
    public static void Executar(Biblioteca biblioteca, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine("---------------------");
        Console.WriteLine("Efetuar Emprestimos de Livros");
        Console.WriteLine("---------------------\n");
        Console.WriteLine("Digite o Id do livro que deseja ler:");
        int resposta = int.Parse(Console.ReadLine()!);

        ResultadoEmprestimo resultado = biblioteca.RegistrarEmprestimo(usuario, resposta, biblioteca);

        switch (resultado)
        {
            case ResultadoEmprestimo.Sucesso:
                Console.WriteLine("Emprestimo foi feito com sucesso. Boa leitura!");
                break;
            case ResultadoEmprestimo.LivroNaoEncontrado:
                Console.WriteLine("Este livro não foi encontrado");
                break;
            case ResultadoEmprestimo.UsuarioJaPossui:
                Console.WriteLine("Voce ja pegou emprestado esse livro");
                break;
            case ResultadoEmprestimo.LivroIndisponivel:
                Console.WriteLine("Outro usuario ja pegou esse livro. Tente novamente outro dia");
                break;
        }

        Console.WriteLine("Pressione Enter para continuar!");
        Console.ReadLine();
        MenuCliente.Executar(biblioteca, usuario);
    }
}
