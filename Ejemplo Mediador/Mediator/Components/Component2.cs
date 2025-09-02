using System;
using RefactoringGuru.DesignPatterns.Mediator.Conceptual.Interfaces;

namespace RefactoringGuru.DesignPatterns.Mediator.Conceptual.Components
{
    /// <summary>
    /// Concrete Components implement various functionality. They don't depend on
    /// other components. They also don't depend on any concrete mediator classes.
    /// </summary>
    public class Component2 : BaseComponent
    {
        public Component2(IMediator mediator = null) : base(mediator)
        {
        }

        public void DoC()
        {
            Console.WriteLine("Component 2 does C.");
            this._mediator?.Notify(this, "C");
        }

        public void DoD()
        {
            Console.WriteLine("Component 2 does D.");
            this._mediator?.Notify(this, "D");
        }
    }
}