class Program
{
    static void Main()
    {
        Console.Write("Setiri daxil edin: ");
        string setir = Console.ReadLine();

        string enUzunPalindrom = "";
        for (int bas = 0; bas < setir.Length; bas++)
        {
            for (int son = bas; son < setir.Length; son++)
            {
                bool palindromdur = true;
                int sol = bas, sag = son;
                while (sol < sag)
                {
                    if (setir[sol] != setir[sag])
                    {
                        palindromdur = false;
                        break;
                    }
                    sol++;
                    sag--;
                }
                if (palindromdur && (son - bas + 1) > enUzunPalindrom.Length)
                {
                    enUzunPalindrom = "";
                    for (int k = bas; k <= son; k++)
                        enUzunPalindrom += setir[k];
                }
            }
        }

        Console.WriteLine("En uzun palindrom alt-setir: " + enUzunPalindrom);
    }
}
