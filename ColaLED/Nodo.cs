using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaLED
{
    internal class Nodo
    {
        public int valor;
        public Nodo siguiente;
        public Nodo anterior;
        public Nodo(int valor)
        {
            this.valor = valor;
            this.siguiente = null;
            this.anterior = null;
        }
    }
}
