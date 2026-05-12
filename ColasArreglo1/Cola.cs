using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ColasArreglo1
{
    internal class Cola
    {
        private int[] datos= Array.Empty<int>();
        public void Enqueue(int valor)
        {
           Array.Resize(ref datos, datos.Length + 1);
              datos[datos.Length - 1] = valor;
        }
        public int Dequeue()
        {
           
            int valor = datos[0];
            int[] nuevoDatos = new int[datos.Length - 1];
            for (int i = 1; i < datos.Length; i++)
            {
                nuevoDatos[i - 1] = datos[i];
            }
            datos = nuevoDatos;
            return valor;

        }
        public int Peek()
        {
            
            return datos[0];
        }
        public int Size()
        {
            return datos.Length;
        }
        public bool Empty()
        {
            return datos.Length == 0;
        }
        public override string? ToString()
        {
            string str = "";
            foreach (int i in datos)
            {
                str += i.ToString() + ",";
            }
            return str;
        }
    }
}
