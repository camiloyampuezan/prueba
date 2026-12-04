using System.Collections.Concurrent;
using KataryApi.Models;

namespace KataryApi.Data;

// Almacén en memoria: se reinicia cada vez que corres la API.
// Reto para casa: reemplázalo por una base de datos con Entity Framework Core.
public class ItemStore
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId;

    public ItemStore()
    {
        // 👉 PASO .NET: reemplaza estos datos de ejemplo por los de TU idea.
        Seed(new Item(0, "Cien años de soledad", "La saga de la familia Buendía en Macondo; una obra cumbre del realismo mágico.", "Novela", 65000m, 4.8));
        Seed(new Item(0, "El principito", "Un piloto perdido en el desierto conoce a un pequeño príncipe que le enseña a mirar con el corazón.", "Fábula", 42000m, 4.7));
        Seed(new Item(0, "Sapiens: de animales a dioses", "Un recorrido por la historia de la humanidad, desde la piedra hasta la ciencia moderna.", "Divulgación", 89000m, 4.5));
        Seed(new Item(0, "La casa de los espíritus", "Cuatro generaciones de una familia chilena entre secretos, amores y política.", "Novela", 58000m, 4.4));
        Seed(new Item(0, "El hobbit", "Bilbo Bolsón abandona su cómoda vida para acompañar a trece enanos en busca de un tesoro.", "Fantasía", 72000m, 4.6));
    }

    public IEnumerable<Item> GetAll() => _items.Values.OrderBy(i => i.Id);

    public Item? Get(int id) => _items.GetValueOrDefault(id);

    public Item Add(Item item)
    {
        var created = item with { Id = Interlocked.Increment(ref _nextId) };
        _items[created.Id] = created;
        return created;
    }

    public bool Remove(int id) => _items.TryRemove(id, out _);

    private void Seed(Item item) => Add(item);
}
