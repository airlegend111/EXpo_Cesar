using RefactoringGuru.DesignPatterns.Mediator.Conceptual.Interfaces;

namespace RefactoringGuru.DesignPatterns.Mediator.Conceptual.Components
{
    /// <summary>
    /// The Base Component provides the basic functionality of storing a
    /// mediator's instance inside component objects.
    /// </summary>
    public abstract class BaseComponent
    {
        protected IMediator _mediator;

        public BaseComponent(IMediator mediator = null)
        {
            this._mediator = mediator;
        }

        public void SetMediator(IMediator mediator)
        {
            this._mediator = mediator;
        }
    }
}