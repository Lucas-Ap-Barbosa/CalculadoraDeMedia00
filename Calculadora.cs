using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraDeMediasEE
{
    public class Calculadora
    {
        public double NP1 { get; set; }
        public double NP2 { get; set; }
        public double PIM { get; set; }
        public double Exame { get; set; }

        public double MediaSemestral()
        {
            double ms = (NP1 * 4 + NP2 * 4 + PIM * 2) / 10;
            return Math.Round(ms, 1, MidpointRounding.AwayFromZero);

        }
        public string StatusSemestral()
        {
            double ms = MediaSemestral();

            if (ms >= 7)
                return "Aprovado";
            else if (ms <= 7)
                return "Exame";
            else
                return "Reprovado";
        }

        public double MediaFinal()
        {
            double ms = MediaSemestral();
            double mf = (ms + Exame) / 2;

            return Math.Round(mf, 1, MidpointRounding.AwayFromZero);
        }

        public string StatusFinal()
        {
            double mf = MediaFinal();

            if (mf >= 5)
                return "Aprovado";
            else
                return "Reprovado";
        }
    }
}