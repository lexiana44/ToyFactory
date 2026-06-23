using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyFactory
{
    public class Muneca : Juguete
    {
        public string MaterialCabello { get; set; }

        public Muneca(string numeroSerie, string materialCabello)
            : base(numeroSerie)
        {
            MaterialCabello = materialCabello;
        }

        public override string ProbarJuguete()
        {
            return $"La muñeca {NumeroSerie} superó la prueba de calidad del cabello de {MaterialCabello}.";
        }
    }
}