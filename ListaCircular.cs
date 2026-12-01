using System;

public class NodoCircular
{
    public string Momento;
    public NodoCircular Siguiente;

    public NodoCircular(string momento)
    {
        Momento = momento;
        Siguiente = null!;
    }
}

public class ListaCircular
{
    private NodoCircular cabeza = null!;

    public void Inicializar()
    {
        Agregar("Mañana");
        Agregar("Tarde");
        Agregar("Noche");
        Agregar("Madrugada");
    }

    public void Agregar(string momento)
    {
        NodoCircular nuevo = new NodoCircular(momento);

        if (cabeza == null)
        {
            cabeza = nuevo;
            nuevo.Siguiente = cabeza;
            return;
        }

        NodoCircular temp = cabeza;

        while (temp.Siguiente != cabeza)
        {
            temp = temp.Siguiente;
        }

        temp.Siguiente = nuevo;
        nuevo.Siguiente = cabeza;
    }

    public void Mostrar()
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista circular está vacía.");
            return;
        }

        NodoCircular temp = cabeza;

        do
        {
            Console.Write(temp.Momento + " -> ");
            temp = temp.Siguiente;
        }
        while (temp != cabeza);

        Console.WriteLine("Inicio");
    }

    public void Avanzar()
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista circular está vacía.");
            return;
        }

        Console.WriteLine("Actual: " + cabeza.Momento);

        cabeza = cabeza.Siguiente;

        Console.WriteLine("Nuevo: " + cabeza.Momento);
    }

    public void Buscar(string momento)
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista circular está vacía.");
            return;
        }

        NodoCircular temp = cabeza;

        do
        {
            if (temp.Momento == momento)
            {
                Console.WriteLine("Encontrado");
                return;
            }

            temp = temp.Siguiente;

        } while (temp != cabeza);

        Console.WriteLine("No encontrado");
    }
}