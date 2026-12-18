using SitemaBiblioteca.Servicos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Menus;

internal static class MenuEntrada
{
    public static void Executar(Biblioteca biblioteca)
    {
        Console.Clear();
        //Simbolo da biblioteca
        Console.WriteLine("\r\n  █▀▀▀▀█▄  ██  ██        ██  ██             ▄                              \r\n  █     █  ▄▄  ██ ▄▄▄    ██  ▄▄    ▄▄▄▄   ▄▄█▄▄    ▄▄▄▄     ▄▄▄▄   ▄▄▄▄▄   \r\n  █▄▄▄▄▀▀  ██  ██▀  ▀█▄  ██  ██  ▄█▀  ▀█▄  ██    ▄█▀  ██  ▄█▀  ▀   ▀   █▄  \r\n  █    ▀█  ██  ██    ██  ██  ██  █     ██  ██    █▄▄▄▄▄█  █        ▄▄▄▄██  \r\n  █     █▀ ██  ██    ██  ██  ██  █▄    ██  ██    █▄       █▄      █▀   ██  \r\n  █▄▄▄▄█▀  ██  █▀▀▄▄█▀   ██  ██   ▀█▄▄█▀    █▄▄   ▀█▄▄▄█   ▀█▄▄█  ▀█▄▄▀▀█  \r\n                                                                           ");
        Console.WriteLine("Boas vindas a nossa biblioteca virtual!");
        Console.WriteLine("\nDigite a numeração do que deseja fazer:");
        Console.WriteLine("1 - Fazer Cadastro");
        Console.WriteLine("2 - Fazer login");
        string resposta = Console.ReadLine()!;

        switch (resposta)
        {
            case "1":
                MenuCadastro.Executar(biblioteca);
                break;
            case "2":
                MenuLogin.Executar(biblioteca);
                break;
            default:
                Console.WriteLine("Escolha uma opção valida");
                break;
        }
    }
}
