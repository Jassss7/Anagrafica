using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anagrafica
{
   class Persona
    {
        public Guid Id { get; private set; }
        public string Nome { get;  set; }
        public string Cognome { get; set; }

        public DateTime DataNascita { get; set; }
        
        public int Eta
        {
            get
            {
                int eta = DateTime.Now.Year - DataNascita.Year;
                if(DateTime.Now.DayOfYear < DataNascita.DayOfYear)
                {
                    eta--;
                }
                return eta;
            }
        }
        public Persona(string nome,string cognome,DateTime dataNascita)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Cognome = cognome;  
            DataNascita = dataNascita;
        }
        public override string ToString()
        {
            string dataFormattata = DataNascita.ToString("d");//dd/yyymm
            return $"{Cognome} , {Nome} (nato il : {dataFormattata} , Eta : {Eta})";
        }
    }
}
