namespace esercizi
{


    internal class Program
    {
       
        // es1
       

        static bool nS(int n)
        {
           
            if (n % 2 == 0)
            {
                return true;
            }

            else
            {
                return false;
            }
                
        }

        static int somNs()
        {
            int somma = 0;
            int i = 1;
            while (i <= 50)
            {
                if (nS(i) == true)
                {
                    somma = somma + i;
                }
                i++;
            }
            return somma;
        }

       
        //es2
      

        static int fatt(int n)
        {
            int molt = 1;
            int i = 1;
            while (i <= n)
            {
                molt = molt * i;
                i++;
            }
            return molt;
        }

        static int sFattP()
        {
            int somma = 0;
            int i = 1;
            while (i <= 10)
            {
                if (i % 2 == 0)
                {
                    somma = somma + fatt(i);
                }
                i = i + 1;
            }
            return somma;
        }

        static int sQuadD()
        {
            int somma = 0;
            int i = 1;
            while (i <= 10)
            {
                if (i % 2 != 0)
                {
                    somma = somma + (i * i);
                }
                i++;
            }
            return somma;
        }

        static int diffS()
        {
            int somma1 = sFattP();
            int somma2 = sQuadD();
            int diff = somma1 - somma2;
            return diff;
        }

        //es5
       

        static double calcSc(double prezzo, string cat)
        {
            if (cat == "ele" && prezzo > 100)
            {
                return prezzo *0.10;
            }
              
            else if (cat == "abb" && prezzo > 50)
            {
                return prezzo * 0.05;
            }

            else
            {
                return 0;
            }
               
        }

        static double appSconto(double prezzo, double sconto)
        {
            double pFin1 = prezzo - sconto;
            return pFin1;
        }

        static double prezzoF(double prezzo, string categoria)
        {
            double sconto = calcSc(prezzo, categoria);
            double pFin2 = appSconto(prezzo, sconto);
            return pFin2;
        }

      

        static void Main(string[] args)
        {
            Console.WriteLine("es1");
            Console.WriteLine("la somma dei numeri specali e " + somNs());

            Console.WriteLine("\nes2");
            Console.WriteLine("la diff tra le 2 som e " + diffS());

            Console.WriteLine("\nes5");
            Console.Write("quanto costa prodotto ");
            double prezzo = Convert.ToDouble(Console.ReadLine());
            Console.Write("metti la categoria (ele, abb): ");
            string cat = Convert.ToString(Console.ReadLine());

            double finale = prezzoF(prezzo, cat);
            Console.WriteLine("il prezzo finale e di " + finale + "€");

        
        }
    }
}
