using System;

namespace EstructurasEstaticas
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- PRUEBA DE LA PILA ESTÁTICA ---
            Console.WriteLine("=== PRUEBA DE PILA ESTÁTICA (ARRAY) ===");
            PilaEstatica miPila = new PilaEstatica(5); // Tamaño fijo de 5

            miPila.Push("Plato 1");
            miPila.Push("Plato 2");
            miPila.Push("Plato 3");

            Console.WriteLine($"Tope actual: {miPila.Peek()}");

            Console.WriteLine($"Sacando: {miPila.Pop()}");
            Console.WriteLine($"Sacando: {miPila.Pop()}");

            // Prueba de error (Sacar de más)
            // miPila.Pop(); 
            // miPila.Pop(); 
            // miPila.Pop(); // Esto daría error de "Pila Vacía"

            // --- PRUEBA DE LA COLA ESTÁTICA ---
            Console.WriteLine("\n=== PRUEBA DE COLA ESTÁTICA (ARRAY) ===");
            ColaEstatica miCola = new ColaEstatica(5); // Tamaño fijo de 5

            miCola.Enqueue("Cliente A");
            miCola.Enqueue("Cliente B");
            miCola.Enqueue("Cliente C");

            Console.WriteLine($"Frente actual: {miCola.Peek()}");

            Console.WriteLine($"Atendiendo a: {miCola.Dequeue()}");
            Console.WriteLine($"Atendiendo a: {miCola.Dequeue()}");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }

    // ==========================================
    // CLASE 1: PILA ESTÁTICA (STACK)
    // ==========================================
    public class PilaEstatica
    {
        private string[] arreglo;
        private int tope;
        private int capacidadMaxima;

        public PilaEstatica(int tamaño)
        {
            capacidadMaxima = tamaño;
            arreglo = new string[tamaño];
            tope = -1; // -1 indica que la pila está vacía
        }

        // Método Push (Insertar)
        public void Push(string dato)
        {
            if (tope < capacidadMaxima - 1)
            {
                tope++;
                arreglo[tope] = dato;
                Console.WriteLine($"[PILA] Se insertó: {dato}");
            }
            else
            {
                Console.WriteLine("❌ ERROR: Desbordamiento de Pila (Stack Overflow). No cabe más.");
            }
        }

        // Método Pop (Eliminar)
        public string Pop()
        {
            if (tope >= 0)
            {
                string dato = arreglo[tope];
                tope--;
                return dato;
            }
            else
            {
                Console.WriteLine("❌ ERROR: Subdesbordamiento (Stack Underflow). Pila vacía.");
                return null;
            }
        }

        // Método Peek (Ver el de arriba)
        public string Peek()
        {
            if (tope >= 0)
            {
                return arreglo[tope];
            }
            return "Pila Vacía";
        }
    }

    // ==========================================
    // CLASE 2: COLA ESTÁTICA (QUEUE)
    // ==========================================
    public class ColaEstatica
    {
        private string[] arreglo;
        private int frente;
        private int final;
        private int capacidadMaxima;

        public ColaEstatica(int tamaño)
        {
            capacidadMaxima = tamaño;
            arreglo = new string[tamaño];
            frente = 0;
            final = -1;
        }

        // Método Enqueue (Formar/Insertar)
        public void Enqueue(string dato)
        {
            if (final < capacidadMaxima - 1)
            {
                final++;
                arreglo[final] = dato;
                Console.WriteLine($"[COLA] Se formó: {dato}");
            }
            else
            {
                Console.WriteLine("❌ ERROR: La cola está llena (Overflow).");
            }
        }

        // Método Dequeue (Atender/Eliminar)
        public string Dequeue()
        {
            if (frente <= final)
            {
                string dato = arreglo[frente];
                frente++; // Movemos el puntero del frente
                return dato;
            }
            else
            {
                // Resetear punteros si la cola se vació para reutilizar espacio
                // (Opcional, pero recomendado en colas simples)
                frente = 0;
                final = -1;

                Console.WriteLine("❌ ERROR: La cola está vacía (Underflow).");
                return null;
            }
        }

        // Método Peek (Ver quién sigue)
        public string Peek()
        {
            if (frente <= final)
            {
                return arreglo[frente];
            }
            return "Cola Vacía";
        }
    }
}