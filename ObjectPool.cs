// AI-generated
using System;
using System.Collections.Generic;

namespace TheAdventure;

public class ObjectPool<T> where T : class
{
    private readonly Func<T> _factory;
    private readonly Action<T>? _reset;
    private readonly Queue<T> _pool = new();

    public ObjectPool(Func<T> factory, Action<T>? reset = null, int initialCapacity = 0)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _reset = reset;

        for (int i = 0; i < initialCapacity; i++)
        {
            _pool.Enqueue(_factory());
        }
    }

    public T Get()
    {
        if (_pool.Count > 0)
        {
            var item = _pool.Dequeue();
            return item;
        }
        return _factory();
    }

    public void Return(T item)
    {
        _reset?.Invoke(item);
        _pool.Enqueue(item);
    }
}
// end AI-generated
