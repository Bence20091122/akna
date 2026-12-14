namespace akna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok = 0;
            while (oszlopok < 5 || oszlopok > 70)
            {
                Console.Write("Add meg az oszlopok szamat (5-70): ");
                oszlopok = int.Parse(Console.ReadLine()!);
            }

            int sorok = 0;
            while (sorok < 5 || sorok > 20)
            {
                Console.Write("Add meg a sorok szamat (5-20): ");
                sorok = int.Parse(Console.ReadLine()!);
            }

            int osszMezo = oszlopok * sorok;
            int maxAkna = (int)Math.Floor(osszMezo * 0.1);
            if (maxAkna < 1) maxAkna = 1;

            int aknaSzam = 0;
            while (aknaSzam < 1 || aknaSzam > maxAkna)
            {
                Console.Write($"Add meg az aknak szamat (1-{maxAkna}): ");
                aknaSzam = int.Parse(Console.ReadLine()!);
            }

            int[,] palya = new int[sorok, oszlopok];
            Random rnd = new Random();
            int lerakott = 0;

            while (lerakott < aknaSzam)
            {
                int r = rnd.Next(0, sorok);
                int c = rnd.Next(0, oszlopok);

                if (palya[r, c] == 0)
                {
                    palya[r, c] = 1;
                    lerakott++;
                }
            }
        }
    }
}
