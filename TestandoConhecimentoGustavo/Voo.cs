using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestandoConhecimentoGustavo
{
    public abstract class Voo
    {
        public int numero_voo;
        public string origem;
        public string destino;
        public DateTime data;
        public TimeSpan horario;

        private int t_assentos;
        public int total_assentos
        {
            get { return t_assentos; }
            set
            {
                if (value < 0)
                {
                    throw new Exception("O valor total de assentos deve ser maior que zero!");
                }
                t_assentos = value;
            }
        }
       


        public string portao_embarque;
        public string nome_aeronave;
        

        private double tx_embarque;
        public double taxa_embarque
        {
            get {  return tx_embarque; }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Valor inválido!");
                }
                tx_embarque = value;
            }
        }



        public bool[] Assentos;
        public abstract double CalcularTaxas();

        public Voo(int total_assentos)
        {
            this.total_assentos = total_assentos;
            Assentos = new bool[total_assentos];
        }


        
    }

    public class VooDomestico : Voo
    {
        public override double CalcularTaxas()
        {
            return taxa_embarque;
        }

        public VooDomestico(int numero_voo, string origem, string destino, DateTime data,
            TimeSpan horario, int total_assentos, string portao_embarque, string nome_aeronave, double taxa_embarque):base(total_assentos)
        {
            this.numero_voo = numero_voo;
            this.origem = origem;
            this.destino = destino;
            this.data = data;
            this.horario = horario;
           
            this.portao_embarque = portao_embarque;
            this.nome_aeronave = nome_aeronave;
            this.taxa_embarque = taxa_embarque;
        }
    }

    public class VooInternacional : Voo
    {
        public override double CalcularTaxas()
        {
            double taxa_composta;
            taxa_composta = taxa_embarque + (taxa_embarque * 0.50);
            return taxa_composta;
        }

        public VooInternacional(int numero_voo, string origem, string destino, DateTime data, 
            TimeSpan horario, int total_assentos, string portao_embarque, string nome_aeronave,double taxa_embarque):base (total_assentos) 
        {
            this.numero_voo = numero_voo;
            this.origem = origem;
            this.destino = destino;
            this.data = data;
            this.horario = horario;
         
            this.portao_embarque = portao_embarque;
            this.nome_aeronave = nome_aeronave;
            this.taxa_embarque = taxa_embarque;

            this.taxa_embarque = CalcularTaxas();
        }
    }
}
