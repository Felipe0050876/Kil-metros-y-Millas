

namespace Kilómetros_y_Millas.Class
{
    public class Kilometros
    {
        public double Valor {  get; set; }

         public Kilometros(double valor)
        {
            Valor = valor;
        }

        public static double KmAMillas(double kilometros)
        {
           
            return kilometros / 1.60934;
        }

    }
}
