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
                oszlopok = int.Parse(Console.ReadLine());
            }

            int sorok = 0;
            while (sorok < 5 || sorok > 20)
            {
                Console.Write("Add meg a sorok szamat (5-20): ");
                sorok = int.Parse(Console.ReadLine());
            }

            int mezokSzama = oszlopok * sorok;
            int maxAknak = (int)Math.Floor(mezokSzama * 0.1);
            if (maxAknak < 1)
            {
                maxAknak = 1;
            }

            int aknakSzama = 0;
            while (aknakSzama < 1 || aknakSzama > maxAknak)
            {
                Console.Write("Add meg az aknak szamat (1-" + maxAknak + "): ");
                aknakSzama = int.Parse(Console.ReadLine());
            }

            // 0 = ures / meg nem lottunk ra
            int[,] palya = new int[sorok, oszlopok];

            Console.WriteLine("Palya elkeszult (" + oszlopok + "x" + sorok + "), aknak: " + aknakSzama);

            // --- 2. commit: aknak veletlenszeru lehelyezese ---
            // 1 = aktiv akna
            Random rnd = new Random();
            int lerakottAknak = 0;

            while (lerakottAknak < aknakSzama)
            {
                int r = rnd.Next(0, sorok);
                int c = rnd.Next(0, oszlopok);

                if (palya[r, c] == 0)
                {
                    palya[r, c] = 1;
                    lerakottAknak++;
                }
            }
        }
    } 
}