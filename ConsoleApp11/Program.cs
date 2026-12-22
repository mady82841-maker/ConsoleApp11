using System;
using System.Collections.Generic;

// Q1: What is a generic class? Why use generics?
// A generic class works with different data types.
// Generics provide code reuse, type safety, and reduce casting.

// Q2: Write a generic class Container<T> with Add and Get methods.
public class Container<T>
{
    private T item;

    public void Add(T value)
    {
        item = value;
    }

    public T Get()
    {
        return item;
    }
}

// Q3: What are multiple type parameters? Write Pair<TKey, TValue>.
// Multiple type parameters allow a class to use different data types.
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q4: What is a generic method? Write Swap<T> method.
// A generic method works with different data types.
public static class GenericMethods
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
    }

    // Q5: Write a generic method FindMax<T> that finds maximum value.
    public static T FindMax<T>(params T[] values)
        where T : IComparable<T>
    {
        if (values == null || values.Length == 0)
            throw new ArgumentException("Values cannot be empty.");

        T max = values[0];

        foreach (T value in values)
        {
            if (value.CompareTo(max) > 0)
                max = value;
        }

        return max;
    }
}

// Q6: What is a generic interface? Write IRepository<T>.
// A generic interface uses a type parameter.
public interface IRepository<T>
{
    void Add(T item);
    T Get(int index);
}

// Q7: What is the struct constraint? Write an example.
// It allows only value types.
public class StructExample<T> where T : struct
{
    public T Value { get; set; }
}

// Q8: What is the class constraint? Write an example.
// It allows only reference types.
public class ClassExample<T> where T : class
{
    public T Value { get; set; }
}

// Q9: What is the new() constraint? Write an example.
// It requires a public parameterless constructor.
public class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

// Q10: What is the interface constraint? Write an example.
// It requires T to implement the specified interface.
public class ComparableExample<T>
    where T : IComparable<T>
{
    public bool IsGreater(T first, T second)
    {
        return first.CompareTo(second) > 0;
    }
}

// Q11: What is the base class constraint? Write an example.
// It requires T to inherit from a specified base class.
public class BaseEntity
{
}

public class BaseClassExample<T> where T : BaseEntity
{
    public T Value { get; set; }
}

// Q12: How do you apply multiple constraints? Write an example.
// Multiple constraints are separated by commas.
public class MultipleConstraints<T>
    where T : BaseEntity, IComparable<T>, new()
{
    public T Create()
    {
        return new T();
    }
}

// Q13: What does the default keyword do in generics?
// It returns the default value of a type.
// Examples: 0 for int, false for bool, and null for reference types.
public class DefaultExample
{
    public T GetDefault<T>()
    {
        return default(T);
    }
}

// Q14: Write a SafeList<T> that returns default when the index is invalid.
public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            return default(T);

        return items[index];
    }
}

// Q15: What is covariance? Explain the out keyword.
// It allows a more derived type to be used
// where a less derived type is expected.
public interface IProducer<out T>
{
    T Produce();
}
// Q16: What is contravariance? Explain the in keyword.
// It allows a less derived type to be used
// where a more derived type is expected.
public interface IConsumer<in T>
{
    void Consume(T item);
}

// Q17: What is the difference between covariance and contravariance?
// Covariance uses out and is used for output values.
// Contravariance uses in and is used for input values.

// Q18: How do static members work in generic types?
// Static members are separate for each generic type.
public class GenericCounter<T>
{
    public static int Count = 0;
}

// Q19: How can you inherit from a generic class?
// A class can inherit from a generic class by specifying its type.
public class SpecialContainer<T> : Container<T>
{
}

// Q20: Create a generic Cache<TKey, TValue> with Add, Get,
// Remove, Contains, and expiration support.
public class Cache<TKey, TValue> where TKey : notnull
{
    private class CacheItem
    {
        public TValue Value { get; set; }
        public DateTime ExpirationTime { get; set; }

        public CacheItem(TValue value, DateTime expirationTime)
        {
            Value = value;
            ExpirationTime = expirationTime;
        }
    }

    private Dictionary<TKey, CacheItem> items =
        new Dictionary<TKey, CacheItem>();

    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        items[key] = new CacheItem(
            value,
            DateTime.UtcNow.Add(expiration)
        );
    }

    public TValue Get(TKey key)
    {
        if (!Contains(key))
            throw new KeyNotFoundException("Key not found or expired.");

        return items[key].Value;
    }

    public bool Remove(TKey key)
    {
        return items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.UtcNow >= items[key].ExpirationTime)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

// Required entry point for the Console App.
public class Program
{
    public static void Main()
    {
    }
}