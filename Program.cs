using SitemaBiblioteca.Modelos;
using SitemaBiblioteca.Menus;
using SitemaBiblioteca.Servicos;

Biblioteca biblioteca = new();
MenuEntrada.Executar(biblioteca);


//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));
//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));
//biblioteca.AdicionarUsuario(new Cliente("kaua", "ksdncj sd", "jhxs", "bdch", "hbdh", biblioteca));

//foreach (var usuario in biblioteca.Usuarios)
//{
//    Console.WriteLine($"Nome: {usuario.Nome}");
//    Console.WriteLine($"Id: {usuario.IdentificadorUsuario}");
//}

//biblioteca.CadastrarLivro(new Livro("H.P", "dchj", "hds", 2026, "bsdubdsb", biblioteca));
//biblioteca.CadastrarLivro(new Livro("Pequeno Principe", "dchj", "hds", 2026, "bsdubdsb", biblioteca));
//biblioteca.CadastrarLivro(new Livro("H.P", "dchj", "hds", 2026, "bsdubdsb", biblioteca));

//foreach (var livro in biblioteca.livros)
//{
//    Console.WriteLine($"Nome: {livro.Nome}");
//    Console.WriteLine($"Id: {livro.IdentificadorLivro}");
//}

//biblioteca.AdicionarUsuario(new Admin("Admin", "admin@gmail.com", "adm123"));
//biblioteca.LivroDoUsuario.Add(new Admin("Admin", "odmin@gmail.com", "odm123"), null);

//MenuEntrada.Executar(biblioteca);

//Livro l1 = new("Harry potter", "J.K Rolling", "Um jovem descobre que é bruxo", 1990, "Rocco");
//Cliente c1 = new("Kauã", "email@gmail.com", "123", "11 1234-567", "Rua ficticia 123", 1);
//Cliente c2 = new("Jorge", "email@gmail.com", "123", "11 1234-567", "Rua ficticia 123", 2);

//Emprestimo e1 = new(l1, c1, 1);
//Emprestimo e2 = new(l1, c2, 2);
