using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaLED
{
    internal class Cola
    {
        private Nodo primero = null;
        private Nodo ultimo = null;
        private int cant = 0;
        public void Enqueue(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                ultimo = nuevo;
            }
            cant++;
        }
        public int Dequeue()
        {

            int valor = primero.valor;
            primero = primero.siguiente;
            if (primero != null)
            {
                primero.anterior = null;
            }
            else
            {
                ultimo = null;
            }
            cant--;
            return valor;
        }
        public int Count()
        {
            return cant;
        }
        public int Peek()
        {
            return primero.valor;
        }
        public bool Empty()
        {
            return cant == 0;
        }
        public override string? ToString()
        {
            string str = "";
            Nodo actual = primero;
            while (actual != null)
            {
                str += actual.valor.ToString() + ",";
                actual = actual.siguiente;
            }
            return str;
        }
    }
}

