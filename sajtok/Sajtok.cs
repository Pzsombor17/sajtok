using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sajtok
{
    public class Sajtok
    {
        public string sajtTipus { get; set; }
        public string sajtSzin { get; set; }
        public string sajtAllag { get; set; }
        public double sajtsuly { get; set; }

        public Sajtok(string[] data)
        {
            sajtTipus = data[0];
            sajtSzin = data[1];
            sajtAllag = data[2];
            sajtsuly = double.Parse(data[3]);
        }

        public override string ToString()
        {
            return $"A sajt tipusa: {sajtTipus}, szine: {sajtSzin}, allaga: {sajtAllag}, sulya: {sajtsuly}";
        }

    }
}
