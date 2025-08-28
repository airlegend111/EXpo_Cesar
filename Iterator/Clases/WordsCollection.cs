using System.Collections;
using System.Collections.Generic;
using RefactoringGuru.DesignPatterns.Iterator.Conceptual.Interfaces;
using RefactoringGuru.DesignPatterns.Iterator.Conceptual.ConcreteIterators;

namespace RefactoringGuru.DesignPatterns.Iterator.Conceptual.ConcreteCollections
{
    // Concrete 
    
    public class WordsCollection : IteratorAggregate
    {
        private List<string> _collection = new List<string>();
        
        private bool _direction = false;
        
        public void ReverseDirection()
        {
            _direction = !_direction;
        }
        
        public List<string> GetItems()
        {
            return _collection;
        }
        
        public void AddItem(string item)
        {
            this._collection.Add(item);
        }
        
        public override IEnumerator GetEnumerator()
        {
            return new AlphabeticalOrderIterator(this, _direction);
        }
    }
}