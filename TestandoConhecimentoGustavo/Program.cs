using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestandoConhecimentoGustavo
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {


                    Console.WriteLine("Para cadastrar passageiro, digite 1: ");
                    Console.WriteLine("Para cadastrar Voo Domestico, digite 2: ");
                    Console.WriteLine("Para cadastrar Voo Internacional, digite 3: ");
                    Console.WriteLine("Para cadastrar Reserva digite 4: ");
                    Console.WriteLine("Para FECHAR digite 0: ");
                    int opcao = int.Parse(Console.ReadLine());

                    if (opcao == 1)
                    {
                        Passageiro p1 = new Passageiro();

                        Console.WriteLine("Informe o nome do passageiro: ");
                        p1.nome = Console.ReadLine();

                        Console.WriteLine("Informe a data de nascimento do passageiro");
                        p1.data_nascimento = DateTime.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o email do passageiro");
                        p1.email = Console.ReadLine();

                        Console.WriteLine("Informe o telefone do passageiro");
                        p1.telefone = Console.ReadLine();

                        Console.WriteLine("Informe o cpf do passageiro");
                        p1.CPF = Console.ReadLine();


                        Console.WriteLine("Passageiro cadastrado com sucesso!!");
                        Console.WriteLine("Nome " + p1.nome);


                    }

                    if (opcao == 2)
                    {

                        Console.WriteLine("Informe o numero do voo");
                        int numero_voo = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe a origem do voo");
                        string origem = Console.ReadLine();

                        Console.WriteLine("Informe o destino do voo");
                        string destino = Console.ReadLine();

                        Console.WriteLine("Informe a data do voo");
                        DateTime data = DateTime.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o horario do voo");
                        TimeSpan horario = TimeSpan.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o total de assentos do voo");
                        int total_assentos = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o portao de embarque do voo: ");
                        string portao_embarque = Console.ReadLine();

                        Console.WriteLine("Informe o nome da aeronave do voo: ");
                        string nome_aeronave = Console.ReadLine();

                        Console.WriteLine("Informe a taxa do embarque do voo: ");
                        double taxa_embarque = Double.Parse(Console.ReadLine());

                        VooDomestico v1 = new VooDomestico(numero_voo, origem, destino, data, horario,
                            total_assentos, portao_embarque, nome_aeronave, taxa_embarque);

                    }
                    if (opcao == 3)
                    {
                        Console.WriteLine("Informe o numero do voo");
                        int numero_voo = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe a origem do voo");
                        string origem = Console.ReadLine();

                        Console.WriteLine("Informe o destino do voo");
                        string destino = Console.ReadLine();

                        Console.WriteLine("Informe a data do voo");
                        DateTime data = DateTime.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o horario do voo");
                        TimeSpan horario = TimeSpan.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o total de assentos do voo");
                        int total_assentos = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o portao de embarque do voo: ");
                        string portao_embarque = Console.ReadLine();

                        Console.WriteLine("Informe o nome da aeronave do voo: ");
                        string nome_aeronave = Console.ReadLine();

                        Console.WriteLine("Informe a taxa do embarque do voo: ");
                        double taxa_embarque = Double.Parse(Console.ReadLine());

                        VooInternacional v2 = new VooInternacional(numero_voo, origem, destino, data, horario,
                            total_assentos, portao_embarque, nome_aeronave, taxa_embarque);
                    }

                    if (opcao == 4)
                    {
                        Reserva r1 = new Reserva();

                        Console.WriteLine("Informe o numero do assento");
                        r1.numero_assento = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o valor da passagem: ");
                        r1.valor_passagem = double.Parse(Console.ReadLine());

                        Console.WriteLine("Informe a classe: ");
                        r1.classe = Console.ReadLine();

                        Console.WriteLine("Informe o status : ");
                        r1.status = Console.ReadLine();


                    }

                    if (opcao == 0)
                    {
                        Console.WriteLine("Saindo do programa. Até mais!");
                        break; // Sai do loop 'while(true)' e encerra o programa
                    }

                }
                catch
                {
                    throw new Exception("Cadastro não foi feito!");
                }


            }
        }
    }
}
