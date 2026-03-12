public class PilaNodos<T>
{
    private Nodo<T> tope;

    public bool EstaVacia()
    {
        return tope == null;
    }

    public void Apilar(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);
        nuevo.Siguiente = tope;
        tope = nuevo;
    }

    public T Desapilar()
    {
        if (EstaVacia())
            throw new Exception("Pila vacía");

        T dato = tope.Dato;
        tope = tope.Siguiente;
        return dato;
    }

    public T VerTope()
    {
        if (EstaVacia())
            throw new Exception("Pila vacía");

        return tope.Dato;
    }

    public List<T> ObtenerElementos()
    {
        List<T> lista = new List<T>();
        Nodo<T> actual = tope;

        while (actual != null)
        {
            lista.Add(actual.Dato);
            actual = actual.Siguiente;
        }

        return lista;
    }
}