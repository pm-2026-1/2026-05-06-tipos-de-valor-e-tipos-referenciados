// não é como Node/JS -> import e export
// visibilidade (público, privado, interno)
// Java,C#,..., encapsular os métodos
// static => não gera objetos
static class Cambio
{
    // contrato estrito, melhor que: 
    // public static int Converte(int valor, string moeda)
    public static Dinheiro Converte(Dinheiro pila)
    {
        if (pila.moeda == Moeda.USD) return new Dinheiro {
            valor = pila.valor * 4.9M,
            moeda = Moeda.BRL
        };

        return pila;
    }
}

