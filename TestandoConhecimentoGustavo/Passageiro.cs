using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestandoConhecimentoGustavo
{
    public class Passageiro
    {
        public int id_passageiro;
        public string nome;
        
        public DateTime data_nascimento;
        public string email;
        public string telefone;


        private string cpf;
        public string CPF
        {
            get {  return cpf; }
            set {
                string cpfLimpo = value.Replace("-", "").Replace(".", "");

            if(cpfLimpo.Length != 11)
                {
                    throw new Exception("CPF INVÁLIDO, VERIFIQUE A QUANTIDADE DE DIGITOS.");
                }
                cpf = cpfLimpo;
            }
        }

        public Passageiro()
        {

        }

        public Passageiro( string nome, string cpf, DateTime data_nascimento, string email, string telefone)
        {
          
            this.nome = nome;
            this.CPF = cpf;
            this.data_nascimento = data_nascimento;
            this.email = email;
            this.telefone = telefone;
        }
    }
}
