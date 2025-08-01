using Kilómetros_y_Millas.Class;

Console.WriteLine("Ingresa la distancia a convertir:");
double Distancia =Convert.ToDouble(Console.ReadLine());
Console.WriteLine("ingresa la unidad de temperatura (K para Kilometros, M para Millas):");
string unidad = Console.ReadLine()!;


if (unidad.ToUpper() == "K")
{
    Kilometros km = new Kilometros(Distancia);
    double Resultado_Milla = Kilometros.KmAMillas(km.Valor);
    Console.WriteLine($"Tu distancia en millas es {Resultado_Milla} mi");

}

else if (unidad.ToUpper() == "M")
{
    Millas millas = new Millas(Distancia);
    double Resultado_Km=Millas.MillasAKm(millas.Valor);
    Console.WriteLine($"Tu distancia en km es {Resultado_Km} Km");
    
}

else
{
    Console.WriteLine("Por favor, Preciona k o M");
}

