using ColaLED;
Cola cola = new Cola();
Console.WriteLine("Insertando elementos (10, 20, 30)...");
cola.Enqueue(10);
cola.Enqueue(20);
cola.Enqueue(30);

Console.WriteLine("Elementod en la cola: " + cola.ToString());
Console.WriteLine("Primero en salir: " + cola.Peek());

Console.WriteLine("\nAtendiendo al primero...");
cola.Dequeue(); 

Console.WriteLine("Nueva Cola: " + cola.ToString());
Console.WriteLine("Siguiente en salir: " + cola.Peek());