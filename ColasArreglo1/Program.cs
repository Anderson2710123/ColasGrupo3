using ColasArreglo1;
using System;
Cola c = new Cola();

c.Enqueue(10);
c.Enqueue(20);
c.Enqueue(30);

Console.WriteLine("Primer elemento es: " + c.Peek()); 
Console.WriteLine("Elementos en la cola: " + c.ToString());

int eliminado = c.Dequeue();
Console.WriteLine("Elemento eliminado: " + eliminado);

Console.WriteLine("Nuevo primer valor: " + c.Peek()); 
