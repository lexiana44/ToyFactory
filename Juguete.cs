using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyFactory
{
    public class Juguete
    {
        private string _numeroSerie;

        public string NumeroSerie
        {
            get { return _numeroSerie; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _numeroSerie = "SERIE-000";
                }
                else
                {
                    _numeroSerie = value;
                }
            }
        }

        public Juguete(string numeroSerie)
        {
            NumeroSerie = numeroSerie;
        }

        public virtual string ProbarJuguete()
        {
            return $"Se realizó una prueba general al juguete {NumeroSerie}.";
        }
    }
}