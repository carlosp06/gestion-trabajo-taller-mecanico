public class ColaNodos<T>
{
    private Nodo<T> frente;
    private Nodo<T> fin;

    public bool EstaVacia()
    {
        return frente == null;
    }

    public void Encolar(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);

        if (EstaVacia())
        {
            frente = fin = nuevo;
        }
        else
        {
            fin.Siguiente = nuevo;
            fin = nuevo;
        }
    }

    public T Desencolar()
    {
        if (EstaVacia())
            throw new Exception("Cola vacía");

        T dato = frente.Dato;
        frente = frente.Siguiente;

        if (frente == null)
            fin = null;

        return dato;
    }

    public T VerPrimero()
    {
        if (EstaVacia())
            throw new Exception("Cola vacía");

        return frente.Dato;
    }

    public List<T> ObtenerElementos()
    {
        List<T> lista = new List<T>();
        Nodo<T> actual = frente;

        while (actual != null)
        {
            lista.Add(actual.Dato);
            actual = actual.Siguiente;
        }

        return lista;
    }
}