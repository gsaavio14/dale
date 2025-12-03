using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestandoConhecimentoGustavo
{
    public class Reserva
    {
        public Passageiro passageiro;
        public Voo voo;

        public int numero_assento;



        private double valor_pssgem;
        public double valor_passagem
        {
            get { return valor_pssgem; }
            set
            {
                if (value < 1)
                {
                    throw new Exception("Valor de passagem invalido!");
                }
               valor_pssgem = value;
            }
        }



        public string status;
        public string classe;

        public double CalcularValorPassagem()
        {
            double valor_base;
            valor_base = valor_passagem + voo.CalcularTaxas();
            return valor_base;
        }
        public Reserva()
        {

        }
        public Reserva(Passageiro passageiro, Voo voo, int numero_assento, double valor_passagem, string status, string classe)
        {
            if(numero_assento<0 || numero_assento >voo.total_assentos)
            {
                throw new Exception("Número de assento inválido!"); 
            }
            if (voo.Assentos[numero_assento] == true)
            {
                throw new Exception("Assento ocupado!");
            }
            voo.Assentos[numero_assento] = true;

            this.passageiro = passageiro;
            this.voo = voo;
            this.numero_assento = numero_assento;
            this.valor_passagem = valor_passagem;
            this.status = status;
            this.classe = classe;

            this.valor_passagem=CalcularValorPassagem();


        }
    }
}
