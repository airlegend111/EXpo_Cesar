using System;
using RefactoringGuru.DesignPatterns.Iterator.Conceptual.ConcreteCollections;
using RefactoringGuru.DesignPatterns.Mediator.Conceptual.Components;
using RefactoringGuru.DesignPatterns.Mediator.Conceptual.Mediators;

namespace RefactoringGuru.DesignPatterns.Iterator.Conceptual
{
    class Program
    {
        static void Main(string[] args)
        {
            // The client code may or may not know about the Concrete Iterator
            // or Collection classes, depending on the level of indirection you
            // want to keep in your program.
            var collection = new WordsCollection();
            collection.AddItem("First");
            collection.AddItem("Second");
            collection.AddItem("Third");

            Console.WriteLine("Straight traversal:");

            foreach (var element in collection)
            {
                Console.WriteLine(element);
            }

            Console.WriteLine("\nReverse traversal:");

            collection.ReverseDirection();

            foreach (var element in collection)
            {
                Console.WriteLine(element);
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Patron Mediator");
            // The client code.
            Component1 component1 = new Component1();
            Component2 component2 = new Component2();
            new ConcreteMediator(component1, component2);

            Console.WriteLine("Client triggers operation A.");
            component1.DoA();

            Console.WriteLine();

            Console.WriteLine("Client triggers operation D.");
            component2.DoD();

            Console.ReadKey(); // Para mantener la consola abierta
        
        }
    }
}