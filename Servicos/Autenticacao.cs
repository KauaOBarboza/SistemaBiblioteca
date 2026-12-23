using SitemaBiblioteca.Menus;
using SitemaBiblioteca.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SitemaBiblioteca.Servicos;

internal class Autenticacao
{
    public void FazerCadastro(Usuario usuario, Biblioteca biblioteca)
    {
        biblioteca.AdicionarUsuario(usuario);
        Console.WriteLine("Cadastro feito com sucesso. Pressione qualquer tecla para continuar");

        foreach(var usuario1 in biblioteca.Usuarios)
        {
            Console.WriteLine($"Nome: {usuario1.Nome}");
            Console.WriteLine($"ID: {usuario1.IdentificadorUsuario}");
        }
        Console.ReadLine();
        MenuEntrada.Executar(biblioteca);
    }

    public void FazerLogin(Biblioteca biblioteca, string email, string senha)
    {
        foreach (var usuario in biblioteca.Usuarios)
        {
            if (usuario.Email == email)
            {
                if (usuario.Senha == senha)
                {
                    Console.WriteLine("voce logou com sucesso");

                    switch (usuario)
                    {
                        case Cliente:
                            MenuCliente.Executar(biblioteca, usuario);
                            break;
                        case Admin:
                            //menuAdm
                            break;
                    }
                    Thread.Sleep(4000);
                    MenuEntrada.Executar(biblioteca);
                }
                else
                {
                    Console.WriteLine("Senha incorreta");
                    Thread.Sleep(4000);
                    MenuEntrada.Executar(biblioteca);
                }
            }
            else 
            {
                Console.WriteLine("email ou senha incorretos");
                Thread.Sleep(4000);
                MenuEntrada.Executar(biblioteca);
            }
        }
    }
}
