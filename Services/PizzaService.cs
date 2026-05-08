using PizzaStore.Models;

namespace PizzaStore.Services;

public static class PizzaService
{
    static List<Pizza> Pizzas { get; }
    static int nextId = 1;

    static PizzaService()
    {
        Pizzas = new List<Pizza>
        {
            new Pizza { Id = nextId++, Name = "Classic Italian",  IsGlutenFree = false },
            new Pizza { Id = nextId++, Name = "Veggie",           IsGlutenFree = true  },
            new Pizza { Id = nextId++, Name = "BBQ Chicken",      IsGlutenFree = false },
            new Pizza { Id = nextId++, Name = "Spicy Hawaiian",   IsGlutenFree = false },
        };
    }

    public static List<Pizza> GetAll() => Pizzas;
    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

    public static Pizza Create(Pizza newPizza)
    {
        newPizza.Id = nextId++;
        Pizzas.Add(newPizza);
        return newPizza;
    }

    public static void Update(Pizza updatedPizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == updatedPizza.Id);
        if (index == -1) return;
        Pizzas[index] = updatedPizza;
    }

    public static void Delete(int id)
    {
        var pizza = Get(id);
        if (pizza is null) return;
        Pizzas.Remove(pizza);
    }
}