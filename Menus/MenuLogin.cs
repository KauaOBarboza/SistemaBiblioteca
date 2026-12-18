using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuLogin 
{
    public static void Executar(Biblioteca biblioteca)
    {
        Console.Clear();
        Console.WriteLine("-------------");
        Console.WriteLine("Area de Login");
        Console.WriteLine("-------------");
        Console.WriteLine("Informe seu email");
        string respostaEmail = Console.ReadLine()!;
        Console.WriteLine("Informe a sua senha");
        string respostaSenha = Console.ReadLine()!;
        Autenticacao autenticacao = new();
        autenticacao.FazerLogin(biblioteca, respostaEmail, respostaSenha);
    }
}
