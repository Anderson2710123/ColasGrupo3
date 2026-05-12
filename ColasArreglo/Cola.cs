using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColasLED
{
    internal class Cola
    {
        Nodo primero = null;
        Nodo ultimo = null;
        public void Enqueue(int val)
        {
            Nodo nuevo = new Nodo(val);
            nuevo.valor = val;
            if (primero == null)
            {
                primero = nuevo;
                primero.siguiente = null;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                nuevo.siguiente = null;
                ultimo = nuevo;
            }
            
        }
    }
}
