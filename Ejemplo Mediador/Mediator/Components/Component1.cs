using System;
using RefactoringGuru.DesignPatterns.Mediator.Conceptual.Interfaces;

namespace RefactoringGuru.DesignPatterns.Mediator.Conceptual.Components
{
    /// <summary>
    /// Concrete Components implement various functionality. They don't depend on
    /// other components. They also don't depend on any concrete mediator classes.
    /// </summary>
    public class Component1 : BaseComponent
    {
        public Component1(IMediator mediator = null) : base(mediator)
        {
        }

        public void DoA()
        {
            Console.WriteLine("Component 1 does A.");
            this._mediator?.Notify(this, "A");
        }

        public void DoB()
        {
            Console.WriteLine("Component 1 does B.");
            this._mediator?.Notify(this, "B");
        }
    }
}