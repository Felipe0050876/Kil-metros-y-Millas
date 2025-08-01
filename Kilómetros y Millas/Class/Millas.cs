

namespace Kilómetros_y_Millas.Class
{
    public  class Millas
    {
        public double Valor { get; set; }

        public Millas(double valor) 
        {
            Valor = valor;
        }

        public static double MillasAKm(double Millas)
        {

            return Millas * 1.60934;
        }

    }
}
