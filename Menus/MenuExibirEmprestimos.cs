using SitemaBiblioteca.Enums;
using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;

namespace SitemaBiblioteca.Menus;

internal static class MenuExibirEmprestimos;

//public static void Executar(Biblioteca biblioteca, Usuario usuario)
//{
//    Console.Clear();
//    Console.WriteLine("------------------------");
//    Console.WriteLine("Historico de Emprestimos");
//    Console.WriteLine("----------------------\n");

    //ResultadoExibirEmprestimo resultado = biblioteca.ExibirEmprestimos(usuario);

    //switch (resultado)
    //{
    //    case ResultadoExibirEmprestimo.UsuarioNaoPossuiEmprestimo:
    //        Console.WriteLine("Voce ainda não possui emprestimo. " +
    //            "Volte para o menu para pegar um livro!");
    //        break;
    //    case ResultadoExibirEmprestimo.UsuarioPossuiAtivoEDesativado:
    //        Console.WriteLine("Emprestimos Ativos: ");
    //        foreach(var e in usuario.Emprestimos)
    //        {
    //            if (e.Ativo)
    //            {
    //                Console.WriteLine($"Livro emprestado: {e.Livro.Nome}");
    //                Console.WriteLine($"Data e hora do emprestimo: {e.DataEmprestimo}");
    //                Console.WriteLine($"Id do emprestimo: {e.IdentificadorEmprestimo}\n");
    //            }
    //            else
    //            {
    //                continue;
    //            }

    //        }

    //        Console.WriteLine("Emprestimos desativados:\n");

    //        foreach(var e in usuario.Emprestimos)
    //        {
    //            if (!e.Ativo)
    //            {
    //                Console.WriteLine($"Livro emprestado: {e.Livro.Nome}");
    //                Console.WriteLine($"Data e hora do emprestimo: {e.DataEmprestimo}");
    //                Console.WriteLine($"Data e hora da devolução: {e.DataDevolucao}");
    //                Console.WriteLine($"Id do emprestimo: {e.IdentificadorEmprestimo}\n");
    //            }
    //            else
    //            {
    //                continue;
    //            }
    //        }
    //        break;
    //    case ResultadoExibirEmprestimo.UsuarioPossuiSomenteAtivos:
    //        Console.WriteLine("Emprestimos Ativos:\n");

    //        foreach(var e in usuario.Emprestimos)
    //        {
    //            Console.WriteLine($"Livro emprestado: {e.Livro.Nome}");
    //            Console.WriteLine($"Data e hora do emprestimo: {e.DataEmprestimo}");
    //            Console.WriteLine($"Id do emprestimo: {e.IdentificadorEmprestimo}\n");
    //        }

    //        Console.WriteLine("Voce não possui emprestimos desativados!");
    //        break;
    //}

    //    if(usuario.Emprestimos.Count == 0)
    //    {
    //        Console.WriteLine("Voce ainda não possui emprestimo. Volte para o menu para pegar um livro!");
    //    }
    //    else
    //    {

    //    }
    //    Console.WriteLine("Emprestimos Ativos:\n");

    //    foreach(var e in usuario.Emprestimos)
    //    {
    //        if (e.Ativo)
    //        {
    //            Console.WriteLine($"Livro emprestado: {e.Livro.Nome}");
    //            Console.WriteLine($"Data e hora do emprestimo: {e.DataEmprestimo}");
    //            Console.WriteLine($"Id do emprestimo: {e.IdentificadorEmprestimo}\n");
    //        }
    //        else
    //        {
    //            continue;
    //        }
    //    }

    //    Console.WriteLine("Emprestimos Desativados:\n");

    //    foreach (var e in usuario.Emprestimos)
    //    {
    //        if (!e.Ativo)
    //        {
    //            Console.WriteLine($"Livro emprestado: {e.Livro.Nome}");
    //            Console.WriteLine($"Data e hora do emprestimo: {e.DataEmprestimo}");
    //            Console.WriteLine($"Data e hora da devolução: {e.DataDevolucao}");
    //            Console.WriteLine($"Id do emprestimo: {e.IdentificadorEmprestimo}\n");
    //        }
    //        else
    //        {
    //            continue;
    //        }
    //    }

    //    Console.WriteLine("Pressione Enter para continuar!");
    //    Console.ReadLine();
    //    MenuCliente.Executar(biblioteca, usuario);
    //}
    //}