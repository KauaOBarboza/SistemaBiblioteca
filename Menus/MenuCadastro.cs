using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuCadastro
{
    public static void Executar()
    {
        Console.WriteLine("Fazer Cadastro");
        Console.WriteLine("Insira seu Nome");
        string nome = Console.ReadLine()!;
        Console.WriteLine("Insira seu email");
        string email = Console.ReadLine()!;
        Console.WriteLine("Insira sua senha");
        string senha = Console.ReadLine()!;
        Console.WriteLine("Insira seu telefone");
        string telefone = Console.ReadLine()!;
        Console.WriteLine("Insira seu endereço");
        string endereco = Console.ReadLine()!;
        Cliente cliente = new(nome, email, senha, telefone, endereco);
        Autenticacao autenticacao = new();
        autenticacao.FazerCadastro(cliente);
    }
}
