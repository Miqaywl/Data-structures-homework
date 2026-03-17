using System.Collections;
using MyCustomLinkedList;
using ConsoleApp1;

public class MyQueue<T> : IEnumerable<T>
{
    private MyLinkedList<T> items;

    public MyQueue()
    {
        items = new MyLinkedList<T>();
    }

    public void Enqueue(T item)
    {
        items.AddLast(new MyLinkedListNode<T>(item));
    }

    public T Dequeue()
    {
        if (items.Count == 0)
            throw new InvalidOperationException();

        T value = items.Head.Value;
        items.RemoveFirst();
        return value;
    }

    public T Peek()
    {
        if (items.Count == 0)
            throw new InvalidOperationException();

        return items.Head.Value;
    }

    public int Count
    {
        get { return items.Count; }
    }

    public IEnumerator<T> GetEnumerator()
    {
        var current = items.Head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}