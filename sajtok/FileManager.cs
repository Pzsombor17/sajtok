using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace sajtok
{
    public class FileManager
    {
        public static huto ReadFile(string fileName)
        {
            try
            {
                int counter = 0;
                var hutoLista = new huto();
                var sajtLista = new List<Sajtok>();
                foreach (var line in File.ReadLines(fileName, Encoding.UTF8))
                {
                    if (counter != 1 && counter != 2)
                    {
                        var data = line.Split(';', ':');
                        if (data.Length == 4)
                        {
                            sajtLista.Add(new Sajtok(data));
                        }
                        if (data.Length == 6)
                        {
                            bool bekapcsolva = false;
                            if (data[5].Trim().ToLower() == "igen")
                            {
                                bekapcsolva = true;
                            }
                            data[3] = data[3].Trim().Replace("kg", "");
                            hutoLista = new huto(data[1].Trim(), double.Parse(data[3]), bekapcsolva, sajtLista);
                        }
                    }
                    counter++;
                }
                return hutoLista;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
