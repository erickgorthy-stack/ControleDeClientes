using ControleDeClientes.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleDeClientes.Repositorios
{
    public class ClienteRepositorio
    {
        /*
         * Método para salvar os dados do cliente
         * em um arquivo de extensão TXT
         */
        public void SalvarDados(Cliente cliente)
        {
            //Abrindo um arquivo em modo de escrita
            var streamWriter = new StreamWriter("c:\\temp\\clientes.txt", true);

            //Gravando os dados do cliente no arquivo
            streamWriter.WriteLine(cliente.Id);
            streamWriter.WriteLine(cliente.Nome);
            streamWriter.WriteLine(cliente.Email);
            streamWriter.WriteLine(cliente.Telefone);
            streamWriter.WriteLine(cliente.DataHoraCadastro);
            streamWriter.WriteLine("...");

            //fechando o arquivo
            streamWriter.Close();
        }

        /*
        * Método para consultar os dados dos clientes
        * gravados no arquivo txt
        */
        public string ObterDados()
        {
            //Abrindo o arquivo em modo de consulta
            var streamReader = new StreamReader("c:\\temp\\clientes.txt");

            //Ler todo o conteúdo do arquivo
            var conteudo = streamReader.ReadToEnd();

            //Fechar o arquivo
            streamReader.Close();

            //retornar o conteudo lido do arquivo
            return conteudo;
        }
    }
}
