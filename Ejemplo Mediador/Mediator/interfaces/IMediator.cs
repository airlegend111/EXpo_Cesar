using System;

namespace RefactoringGuru.DesignPatterns.Mediator.Conceptual.Interfaces
{
    public interface IMediator
    {
        void Notify(object sender, string ev);
    }
}