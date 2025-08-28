using ControleDeClientes.Controladores;

Console.WriteLine("\n*** CONTROLE DE CLIENTES: ***\n");

Console.WriteLine("(1) CADASTRAR CLIENTES");
Console.WriteLine("(2) CONSULTAR CLIENTES");

Console.Write("\nENTRE COM A OPÇÃO DESEJADA: ");
var opcao = int.Parse(Console.ReadLine());

//Criando um objeto da classe de controle
var controladorCliente = new ControladorCliente();

switch (opcao)
{
    case 1: controladorCliente.CadastrarCliente();break;
    case 2: controladorCliente.ConsultarClientes(); break;
    default: Console.WriteLine("\nOPÇÃO INVÁLIDA!"); break;
}

//Pausar o prompt de comandos do DOS
Console.ReadKey();