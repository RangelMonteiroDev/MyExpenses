using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Domain.Comon
{   
    //Classe que valida os dados
    public static class Validations
    {
        private static string Letras = "qwertyuiopasdfghjklzxvbnm";
        private static string Numeros = "0123456789";
        private static string CaracteresEspeciais = "!@#$%¨&*()-+'/";

        public static bool CheckContainsLetras(string data)
        {
            for (int i = 0; i < Letras.Length; i++)
            {
                if (data.Contains(Letras[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool CheckContainsNumeros(string data)
        {
            for (int i = 0; i < Numeros.Length; i++)
            {
                if (data.Contains(Numeros[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool CheckContainsCarcteresEspeciais(string data)
        {
            for (int i = 0; i < CaracteresEspeciais.Length; i++)
            {
                if (data.Contains(CaracteresEspeciais[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
