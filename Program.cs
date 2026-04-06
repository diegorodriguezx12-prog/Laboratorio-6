using System;

class Program
{
    void Main()
    {
        int totalIngresados = 0;
        int especiales = 0;
        int noEspeciales = 0;
        char continuar = 's';

        while (continuar == 's')
        {
            Console.Write("Ingrese número: ");
            int numero;
            bool esValido = int.TryParse(Console.ReadLine(), out numero);

            while (!esValido || numero <= 0)
            {
                Console.Write("Entrada no válida. Ingrese un número entero positivo: ");
                esValido = int.TryParse(Console.ReadLine(), out numero);
            }

            totalIngresados++;

            if (EsEspecial(numero))
            {
                Console.WriteLine("Resultado: Número especial");
                especiales++;
            }
            else
            {
                Console.WriteLine("Resultado: Número no especial");
                noEspeciales++;
            }

            Console.Write("¿Desea continuar? (s/n): ");
            string respuesta = Console.ReadLine().ToLower();

            while (respuesta != "s" && respuesta != "n")
            {
                Console.Write("Opción no válida. ¿Desea continuar? (s/n): ");
                respuesta = Console.ReadLine().ToLower();
            }

            if (respuesta == "n")
            {
                continuar = 'n';
            }
        }

        Console.WriteLine("--- Resumen Final ---");
        Console.WriteLine("Total de números ingresados: " + totalIngresados);
        Console.WriteLine("Cantidad de números especiales: " + especiales);
        Console.WriteLine("Cantidad de números no especiales: " + noEspeciales);
    }

    int SumarDigitos(int n)
    {
        int suma = 0;
        while (n > 0)
        {
            suma += n % 10;
            n /= 10;
        }
        return suma;
    }

    int ContarDigitos(int n)
    {
        int contador = 0;
        if (n == 0) return 1;
        while (n > 0)
        {
            n /= 10;
            contador++;
        }
        return contador;
    }

    bool EsEspecial(int n)
    {
        int suma = SumarDigitos(n);
        int cantidad = ContarDigitos(n);

        if (suma % 2 == 0 && cantidad % 2 == 0)
        {
            return true;
        }
        return false;
    }
}