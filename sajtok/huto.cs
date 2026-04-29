using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sajtok
{
    public class huto
    {
        public string tipus {  get; set; }
        public double kapacitas {  get; set; }
        public bool bekapcsolva{  get; set; }
        public List<Sajtok> sajtLista {  get; set; }

        public huto(string tipus, double kapacitas, bool bekapcsolva, List<Sajtok> sajtLista)
        {
            this.tipus = tipus;
            this.kapacitas = kapacitas;
            this.bekapcsolva = bekapcsolva;
            this.sajtLista = sajtLista;

        }
        public huto()
        {
            this.tipus = null;
            this.kapacitas = 0;
            this.bekapcsolva = false;
            this.sajtLista = new List<Sajtok>();

        }
        public override string ToString()
        {
            return $"A huto tipusa: {tipus}, kapacitasa: {kapacitas}, bevan e kapcsolva: {bekapcsolva}, sajtok: \n{String.Join(",",sajtLista)}";
        }
    }
}
