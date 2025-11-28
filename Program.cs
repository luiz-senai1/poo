using System.ComponentModel;
using poo_27_11_tarde;

// Triangulo trianguloX= new Triangulo();

// Console.WriteLine("Insira os dados do Triângulo X");
// trianguloX.a = double.Parse(Console.ReadLine());
// trianguloX.b = double.Parse(Console.ReadLine());
// trianguloX.c = double.Parse(Console.ReadLine());

// Triangulo trianguloY= new Triangulo();

// Console.WriteLine("Insira os dados do Triângulo Y");
// trianguloY.a = double.Parse(Console.ReadLine());
// trianguloY.b = double.Parse(Console.ReadLine());
// trianguloY.c = double.Parse(Console.ReadLine());

// Console.WriteLine($"A área do Triângulo X é {trianguloX.Area()}");

// Console.WriteLine($"A área do Triângulo Y é {trianguloY.Area()}");

// if (trianguloX.Area() > trianguloY.Area())
// {
//     Console.WriteLine("O triângulo X é maior");
// }
// else if (trianguloX.Area() == trianguloY.Area())
// {
//     Console.WriteLine("O triângulo X tem a mesma medida do triângulo Y");
// }
// else
// {
//     Console.WriteLine("O triângulo Y é maior");
// }


// Pessoa pessoa1= new Pessoa("Thiago" , "29", "5498123912");

// Console.WriteLine("Insira seu nome: ");
// pessoa1.Nome = Console.ReadLine();

// Console.WriteLine("Insira sua idade: ");
// pessoa1.Idade = Console.ReadLine();

// Console.WriteLine("Insira seu telefone: ");
// pessoa1.Telefone = Console.ReadLine();

// pessoa1.Apresentar();

// Produto produto = new Produto();

// Console.WriteLine("Entre os dados do produto: ");
// Console.WriteLine("Nome: ");
// produto.Nome = Console.ReadLine();

// Console.WriteLine("Preço: ");
// produto.Preco = double.Parse(Console.ReadLine());

// Console.WriteLine("Quantidade no Estoque: ");
// produto.Quantidade = int.Parse(Console.ReadLine());

// produto.Apresentar();

// Console.WriteLine("Digite o número de produtos a ser adicionados ao estoque: ");
// int Nq = int.Parse(Console.ReadLine());

// produto.AdicionarProdutos(Nq);

// produto.Apresentar();

// Console.WriteLine("Digite o número de produtos a ser removidos ao estoque: ");

// int Rq = int.Parse(Console.ReadLine());

// produto.RemoverProdutos(Rq);

// produto.Apresentar();


// Veiculo veiculo = new Veiculo();

// Console.WriteLine("Insira o nome do Veículo");
// veiculo.Nome = Console.ReadLine();

// Console.WriteLine("Insira sua Velocidade");
// veiculo.Velocidade = double.Parse(Console.ReadLine());

// Console.WriteLine("Insira quanto vai Acelerar");
// veiculo.Aceleracao = double.Parse(Console.ReadLine());

// veiculo.Acelerar();

// GerarSenha gerarSenha= new GerarSenha();

// Console.WriteLine("Insira o tamanho da senha");
// int x = int.Parse(Console.ReadLine());

// Console.WriteLine(gerarSenha.Gerador(x));

// Aluno aluno1 = new Aluno();

// Console.WriteLine("Insira o nome do aluno");
// aluno1.Nome = Console.ReadLine();

// Console.WriteLine($"Insira a idade do {aluno1.Nome}");
// aluno1.Idade =int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a primeira nota do {aluno1.Nome}");
// aluno1.N1 = int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a segunda nota do {aluno1.Nome}");
// aluno1.N2 = int.Parse(Console.ReadLine());

// Aluno aluno2 = new Aluno();

// Console.WriteLine("Insira o nome do aluno");
// aluno2.Nome = Console.ReadLine();

// Console.WriteLine($"Insira a idade do {aluno2.Nome}");
// aluno2.Idade =int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a primeira nota do {aluno2.Nome}");
// aluno2.N1 = int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a segunda nota do {aluno2.Nome}");
// aluno2.N2 = int.Parse(Console.ReadLine());


// Aluno aluno3 = new Aluno();

// Console.WriteLine("Insira o nome do aluno");
// aluno3.Nome = Console.ReadLine();

// Console.WriteLine($"Insira a idade do {aluno3.Nome}");
// aluno3.Idade =int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a primeira nota do {aluno3.Nome}");
// aluno3.N1 = int.Parse(Console.ReadLine());

// Console.WriteLine($"Insira a segunda nota do {aluno3.Nome}");
// aluno3.N2 = int.Parse(Console.ReadLine());

// Console.WriteLine($"O aluno {aluno1.Nome} tem uma média de {aluno1.Media()}, ele está {aluno1.Aprovacao()}");

// Console.WriteLine($"O aluno {aluno2.Nome} tem uma média de {aluno2.Media()}, ele está {aluno2.Aprovacao()}");

// Console.WriteLine($"O aluno {aluno3.Nome} tem uma média de {aluno3.Media()}, ele está {aluno3.Aprovacao()}");

// ProdutoDesconto produto1 = new ProdutoDesconto();

// Console.WriteLine("Entre os dados do produto: ");
// Console.WriteLine("Nome: ");
// produto1.Nome = Console.ReadLine();

// Console.WriteLine("Preço: ");
// produto1.Preco = double.Parse(Console.ReadLine());

// Console.WriteLine("Entre com a porcentagem que deseja diminuir: ");
// produto1.Porcentagem = double.Parse(Console.ReadLine());

// Console.WriteLine($"Seu produto ficou R$ {produto1.AplicarDesconto()}");

// Console.WriteLine("Entre com a porcentagem que deseja diminuir novamente: ");
// produto1.Porcentagem = double.Parse(Console.ReadLine());

// Console.WriteLine($"Seu produto ficou R$ {produto1.AplicarDesconto()}");

// ContaBancaria contaBancaria = new ContaBancaria();

// int numero = 1;

// Console.WriteLine("Insira o nome para a Criação da Conta: ");
// contaBancaria.Titular = Console.ReadLine();

// Console.WriteLine($"Bem-Vindo {contaBancaria.Titular}!");

// do
// {
//     Console.WriteLine("MENU");
//     Console.WriteLine("1 - SALDO\n2 - DEPOSITAR\n3 - SACAR\n0 - SAIR");

//     numero = int.Parse(Console.ReadLine());

//     if (numero == 1)
//     {
//         contaBancaria.AresentacaoSaldo();
//     }
//     else if (numero == 2)
//     {
//         Console.WriteLine("Quanto você quer Depositar?");
//         contaBancaria.Deposito = int.Parse(Console.ReadLine());
//         contaBancaria.Depositar();

//         Console.WriteLine($"Você depositou {contaBancaria.Deposito}!");
//     }
//     else if (numero == 3)
//     {
//         Console.WriteLine($"Seu saldo é de {contaBancaria.Saldo}!\nDeseja sacar quanto?");
//         contaBancaria.Saque = int.Parse(Console.ReadLine());

//         contaBancaria.Sacar();
//         Console.WriteLine($"Seu saldo é de {contaBancaria.Saldo}!");
//     }
//     else if (numero == 0)
//     {
//         break;
//     }
//     else
//     {
//         Console.WriteLine("Essa opção não está no Menu! Tente Novamente!");
//     }
// } while (numero > 0);

// if(numero == 0)
// {
//     Console.WriteLine("Você saiu do Banco!\nVolte sempre!");
// }

// Retangulo retangulo= new Retangulo();

// Console.WriteLine("Insira a Largura do Retângulo");
// retangulo.Largura = double.Parse(Console.ReadLine());

// Console.WriteLine("Insira a Altura do Retângulo");
// retangulo.Altura = double.Parse(Console.ReadLine());

// Console.WriteLine($"O Perímetro é {retangulo.CalcularPerimetro()}cm");

// Console.WriteLine($"A área é {retangulo.CalcularArea()}cm²");

// Carro carro = new Carro();

// Console.WriteLine("Insira a marca do Carro");
// carro.Marca = Console.ReadLine();

// Console.WriteLine("Insira o modelo do Carro");
// carro.Modelo = Console.ReadLine();

// Console.WriteLine($"Insira a Velocidade Atual do {carro.Marca} {carro.Modelo}");
// carro.VelocidadeAtual = double.Parse(Console.ReadLine());

// carro.Apresentar();

// Console.WriteLine("Acelere");
// double mudanca = double.Parse(Console.ReadLine());

// carro.Acelerar(mudanca);
// carro.Apresentar();

// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine("Acelere");
//     mudanca = double.Parse(Console.ReadLine());
//     carro.Acelerar(mudanca);
//     carro.Apresentar();
// }

// for (int i = 0; i < 3; i++)
// {
//     Console.WriteLine("Freie");
//     mudanca = double.Parse(Console.ReadLine());
//     carro.Freiar(mudanca);
//     carro.Apresentar();
// }

// Console.WriteLine($"A velocidade final é {carro.VelocidadeAtual}Km/h");   

// Ingresso ingresso = new Ingresso();
// IngressoVip ingressoVip= new IngressoVip(110, 50);

// ingresso.MostrarValor();
// ingressoVip.MostrarValor();

// 8. Classe Funcionário + Método CalcularSalario

// Crie a classe Funcionario com Nome, SalarioBase e PercentualBonus.
// Crie o método CalcularSalarioTotal().
// No programa, crie um funcionário e exiba seu salário total.

// 9. Classe Animal (Polimorfismo)

// Crie uma classe Animal com o método Falar().
// Crie classes Cachorro e Gato que sobrescrevem Falar().
// Crie uma lista de animais e faça todos “falarem”.

// 10. Classe Pedido (Composição)

// Crie a classe Item com Nome e Preco.
// Crie a classe Pedido, contendo uma lista de itens e um método CalcularTotal().
// Adicione 3 itens ao pedido e mostre o valor final.