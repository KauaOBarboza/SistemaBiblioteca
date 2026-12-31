using SitemaBiblioteca.Enums;
using SitemaBiblioteca.Modelos;

namespace SitemaBiblioteca.Servicos;

internal class Biblioteca
{

    private List<Livro> livros { get; } =  new();
    public IReadOnlyList<Livro> Livros => livros;

    private List<Usuario> usuarios = new();

    //Aqui foi usado o get. Seria amesma coisa de colocar dentro do get o return a lista original
    public IReadOnlyList<Usuario> Usuarios => usuarios;

    private List<Emprestimo> emprestimos = new();
    public IReadOnlyList<Emprestimo> Emprestimos => emprestimos;
    

    public void AdicionarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public void CadastrarLivro(Livro livro, Usuario usuario)
    {
        switch (usuario)
        {
            case Admin:
                livros.Add(livro);
                break;
            case Cliente:
                Console.WriteLine("Cliente não é permitido cadastrar livros!!");
                break;
            default:
                Console.WriteLine("Insira algo valido");
                break;
        }
        
    }

    public ResultadoEmprestimo RegistrarEmprestimo(Usuario usuario, int resposta, Biblioteca biblioteca)
    {
        Livro livro = null;
        int Id = 0;
        foreach(var l in Livros)
        {
            if(l.IdentificadorLivro == resposta)
            {
                livro = l;
                Id = resposta;
            }
            else
            {
                continue;
            }
        }


        if(Id == resposta)
        {
            if (usuario.LivrosUsuario.Contains(livro))
            {
                return ResultadoEmprestimo.UsuarioJaPossui;
            }

            livro.EmprestarLivro();
            Emprestimo emprestimo = new(livro, usuario, biblioteca);
            emprestimos.Add(emprestimo);
            usuario.AdicionarLivroNaListaUsuario(livro, emprestimo);
            return ResultadoEmprestimo.Sucesso;
        }

        return ResultadoEmprestimo.LivroNaoEncontrado;

    }

    public ResultadoDevolucao RegistrarDevolucao(Usuario usuario, int resposta)
    {
        Livro livro = null;
        int Id = 0;
        foreach(var l in usuario.LivrosUsuario)
        {
            if(resposta == l.IdentificadorLivro)
            {
                livro = l;
                Id = resposta;
            }
            else
            {
                continue;
            }
        }

        if(Id == resposta)
        {
            foreach(var e in Emprestimos)
            {
                if(e.Livro == livro)
                {
                    livro.DevolverLivro();
                    usuario.RemoverLivroNaListaUsuario(livro);
                    e.RegistrarDataDevolucao();
                    return ResultadoDevolucao.Sucesso;
                }
            }
        }

        return ResultadoDevolucao.LivroNaoEncontrado;

    }


    //public ResultadoExibirEmprestimo ExibirEmprestimos(Usuario usuario)
    //{
    //    if(usuario.Emprestimos.Count == 0)
    //    {
    //        return ResultadoExibirEmprestimo.UsuarioNaoPossuiEmprestimo;
    //    }
    //    else
    //    {
    //        foreach(var e in usuario.Emprestimos)
    //        {
    //            if(e)
    //        }
    //    }
    //}
}
