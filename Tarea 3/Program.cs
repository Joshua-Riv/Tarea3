string palabra = "casa";
int puntos = 0;
bool jugar = true;

do
{
    char[] descubierta = new char[palabra.Length];

    for (int i = 0; i < descubierta.Length; i++)
    {
        descubierta[i] = '*';
    }

    bool gano = false;

    while (!gano)
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Palabra: ");

        for (int i = 0; i < descubierta.Length; i++)
        {
            Console.Write($" {descubierta[i]} ");
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;

        Console.Write("Ingrese una letra: ");
        string letra = Console.ReadLine();

        bool acierto = false;

        for (int i = 0; i < palabra.Length; i++)
        {
            if (palabra[i] == letra[0])
            {
                descubierta[i] = letra[0];
                acierto = true;
            }
        }

        if (acierto)
        {
            puntos += 10;
            Console.WriteLine("¡Correcto! +10 puntos");
        }
        else
        {
            puntos -= 5;
            Console.WriteLine("Incorrecto. -5 puntos");
        }

        Console.WriteLine($"Puntos: {puntos}");

        gano = true;

        for (int i = 0; i < descubierta.Length; i++)
        {
            if (descubierta[i] == '*')
            {
                gano = false;
                break;
            }
        }

        Console.WriteLine("Presione Enter para continuar...");
        Console.ReadLine();
    }

    Console.WriteLine($"¡Felicidades! Descubriste la palabra: {palabra}");
    Console.WriteLine($"Puntuación acumulada: {puntos}");

    Console.Write("¿Desea jugar nuevamente? (S/N): ");
    string respuesta = Console.ReadLine().ToUpper();

    if (respuesta != "S")
    {
        jugar = false;
    }

} while (jugar);

Console.WriteLine($"Puntuación final: {puntos}");