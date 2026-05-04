namespace VenditaVideogiochi
{
    internal class Program
    {
        static void Punto1(string file)
        {
            file = "videogiochi.txt";

            using (StreamReader sr = new StreamReader(file))
            {
                sr.ReadLine();
            }
        }
        static void Punto2(double incasso)
        {
            double incassoMax = 0;
            double incassoMom = 0;            
            string[] arraySplittato;
            string file = "videogiochi.txt";
            using (StreamReader sr = new StreamReader(file))
            {
                string riga = sr.ReadLine();
                while (riga != null)
                {
                    arraySplittato = riga.Split('|');
                    incassoMom = Convert.ToDouble(arraySplittato[4]);//primo punto compl
                    if (incassoMom > incassoMax)
                    {
                        incassoMax = incassoMom;
                    }
                    
                    riga = sr.ReadLine();
                }
            }
            Console.WriteLine(incassoMax);//output primo punto
        }
        static void Punto3(double incassoTot, string file)
        {
            double incassoMom = 0;
            incassoTot = 0;
            string[] arraySplittato;
            using (StreamReader sr = new StreamReader(file))
            {
                string riga = sr.ReadLine();
                arraySplittato = riga.Split('|');
                incassoMom = Convert.ToDouble(arraySplittato[4]);
                while (riga != null)
                {
                    incassoTot += incassoMom;
                    riga = sr.ReadLine();
                }
            }
            Console.WriteLine(incassoTot);
                
        }
        static void Main(string[] args)
        {
            double incassoMax = 0;            
            double incassoTot = 0;
            string file = "videogiochi.txt";
            string[] arraySplittato;

            using (StreamReader sr = new StreamReader(file))
            {
                Punto1(file);
                string riga = sr.ReadLine();
                while (riga != null)
                {                    
                    riga = sr.ReadLine();
                }
            }
            Punto2(incassoMax);
            Punto3(incassoTot, file);

        }
    }
}
