using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuCadastro
{
    public static void Executar(Biblioteca biblioteca)
    {
        Console.Clear();
        Console.WriteLine("--------------");
        Console.WriteLine("Fazer Cadastro");
        Console.WriteLine("--------------");
        Console.WriteLine("\nPara comerçarmos insira o seu nome completo, por gentileza!");
        string nome = Console.ReadLine()!;
        Console.WriteLine("\nInsira seu email");
        string email = Console.ReadLine()!;
        Console.WriteLine("\nInsira sua senha");
        string senha = Console.ReadLine()!;
        Console.WriteLine("\nInsira seu telefone");
        string telefone = Console.ReadLine()!;
        Console.WriteLine("\nInsira seu endereço");
        string endereco = Console.ReadLine()!;
        Cliente cliente = new(nome, email, senha, telefone, endereco, biblioteca);
        Autenticacao autenticacao = new();
        autenticacao.FazerCadastro(cliente, biblioteca);
        
    }
}
