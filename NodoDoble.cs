using System;

public class NodoDoble
{
    public int Dato;
    public NodoDoble? Siguiente;
    public NodoDoble? Anterior;

    public NodoDoble(int dato)
    {
        Dato = dato;
    }
}

public class ListaDoble
{
    private NodoDoble? primero;
    private NodoDoble? ultimo;

    public void Insertar(int dato)
    {
        NodoDoble nuevo = new NodoDoble(dato);

        if (primero == null)
        {
            primero = ultimo = nuevo;
        }
        else
        {
            nuevo.Anterior = ultimo;
            ultimo!.Siguiente = nuevo;
            ultimo = nuevo;
        }
    }

    public bool Buscar(int dato)
    {
        NodoDoble? actual = primero;

        while (actual != null)
        {
            if (actual.Dato == dato)
                return true;

            actual = actual.Siguiente;
        }

        return false;
    }

    public bool Eliminar(int dato)
    {
        NodoDoble? actual = primero;

        while (actual != null && actual.Dato != dato)
            actual = actual.Siguiente;

        if (actual == null)
            return false;

        if (actual.Anterior != null)
            actual.Anterior.Siguiente = actual.Siguiente;
        else
            primero = actual.Siguiente;

        if (actual.Siguiente != null)
            actual.Siguiente.Anterior = actual.Anterior;
        else
            ultimo = actual.Anterior;

        return true;
    }

    public void Mostrar()
    {
        NodoDoble? actual = primero;

        while (actual != null)
        {
            Console.Write(actual.Dato + " <-> ");
            actual = actual.Siguiente;
        }

        Console.WriteLine("null");
    }
}