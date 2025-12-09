namespace ECLISSI_GALATTICA_L_ULTIMO_RANGER
{
    internal class Program
    {
        // ---------- FUNZIONI ----------

        static void MostraIstruzioni()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("        ECLISSI GALATTICA: L'ULTIMO RANGER");
            Console.WriteLine("==============================================");
            Console.WriteLine("Regole del gioco:");
            Console.WriteLine("- Scegli il tuo personaggio: A-47, Kael o Nyra.");
            Console.WriteLine("- La mappa ha 20 caselle spaziali.");
            Console.WriteLine("- Alcune caselle hanno combattimenti, altre oggetti o eventi casuali.");
            Console.WriteLine("- Ogni turno lanci un dado (1-6) per muoverti.");
            Console.WriteLine("- Hai uno zaino con massimo 10 oggetti.");
            Console.WriteLine("- Obiettivo: arrivare alla stazione ARK-01 senza morire!");
            Console.WriteLine("Oggetti possibili:");
            Console.WriteLine("• Nanokit Medico (+10 vita)");
            Console.WriteLine("• Stim di Rigenerazione (+20 vita)");
            Console.WriteLine("• Granata Nebula (fuga garantita)");
            Console.WriteLine("• Campo di Forza Portatile (riduce danni per 3 turni)");
            Console.WriteLine("• Pistola a Ioni (+1 danno)");
            Console.WriteLine("• Spada Magnetica (+2 danno)");
            Console.WriteLine("• Motore Sub-Luce Danneggiato (cavalcatura +1 casella)");
            Console.WriteLine("==============================================");
            Console.ReadLine();
        }

        static void MostraStatus(int numeroCasella, int puntiVita, int danno, int probabilitaFuga, string[] zaino)
        {
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine($"Casella attuale: {numeroCasella}/20");
            Console.WriteLine($"Vita: {puntiVita} | Danno: {danno} | Probabilità di fuga: {probabilitaFuga}");
            Console.WriteLine("Zaino:");
            bool zainoVuoto = true;
            for (int i = 0; i < zaino.Length; i++)
            {
                if (zaino[i] != "")
                {
                    Console.WriteLine(" - " + zaino[i]);
                    zainoVuoto = false;
                }
            }
            if (zainoVuoto) Console.WriteLine(" (vuoto)");
            Console.WriteLine("----------------------------------------\n");
        }

        static string TrovaOggettoCasuale(Random rnd)
        {
            string[] oggetti = { "Nanokit Medico", "Stim di Rigenerazione", "Granata Nebula", "Campo di Forza Portatile", "Pistola a Ioni", "Spada Magnetica", "Motore Sub-Luce Danneggiato" };
            int indice = rnd.Next(oggetti.Length);
            return oggetti[indice];
        }

        static void AggiungiOggettoNelloZaino(string[] zaino, string oggetto)
        {
            for (int i = 0; i < zaino.Length; i++)
            {
                if (zaino[i] == "")
                {
                    zaino[i] = oggetto;
                    return;
                }
            }
            Console.WriteLine("Lo zaino è pieno! Non puoi raccogliere questo oggetto.");
        }

        static void UsaOggetto(string oggetto, ref int puntiVita, ref bool cavalcatura, ref int danno)
        {
            if (oggetto == "Nanokit Medico")
            {

                Console.WriteLine("+10 vita!"); puntiVita += 10;
            }

            else if (oggetto == "Stim di Rigenerazione")
            { Console.WriteLine("+20 vita!"); puntiVita += 20; }

            else if (oggetto == "Granata Nebula")
                Console.WriteLine("Fuga garantita nel prossimo combattimento!");

            else if (oggetto == "Campo di Forza Portatile")
                Console.WriteLine("Riduce danni per 3 turni!");

            else if (oggetto == "Pistola a Ioni")
            { Console.WriteLine("+1 danno!"); danno += 1; }

            else if (oggetto == "Spada Magnetica")
            {
                Console.WriteLine("+2 danno!"); danno += 2;
            }

            else if (oggetto == "Motore Sub-Luce Danneggiato")
            {
                Console.WriteLine("Ora hai una cavalcatura! +1 casella");
                cavalcatura = true;
            }

            else Console.WriteLine("Oggetto non utilizzabile ora.");
        }

        static void RimuoviOggettoDalloZaino(string[] zaino, string oggetto)
        {
            for (int i = 0; i < zaino.Length; i++)
            {
                if (zaino[i] == oggetto)
                {
                    zaino[i] = "";
                    return;
                }
            }
        }

        static void Combattimento();

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
