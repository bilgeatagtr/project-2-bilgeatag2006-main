using System;
using System.Collections.Generic; // Added for EqualityComparer

/// <summary>
/// A generic circular queue implementation that automatically resizes.
/// </summary>
/// <typeparam name="T">The type of elements stored in the queue.</typeparam>
public class CircularQueue<T>
{
    private T[] array;
    private int front;
    private int rear;
    private int count;
    private int capacity;

    /// <summary>
    /// Initializes a new instance of the CircularQueue class with a specified initial capacity.
    /// </summary>
    /// <param name="initialCapacity">The initial number of elements the queue can hold.</param>
    public CircularQueue(int initialCapacity)
    {
        if (initialCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Capacity must be greater than 0.");
        }
        array = new T[initialCapacity];
        front = 0;
        rear = 0;
        count = 0;
        capacity = initialCapacity;
    }

    /// <summary>
    /// Gets the number of elements contained in the queue.
    /// </summary>
    public int GetCount()
    {
        return count;
    }

    /// <summary>
    /// Gets the total number of elements the queue can hold without resizing.
    /// </summary>
    public int GetCapacity()
    {
        return capacity;
    }

    /// <summary>
    /// Calculates the next index in a circular manner.
    /// </summary>
    private int IncrementIndex(int index)
    {
        return (index + 1) % capacity;
    }

    /// <summary>
    /// Gets a value indicating whether the queue is empty.
    /// </summary>
    public bool IsEmpty()
    {
        return count == 0;
    }

    /// <summary>
    /// Gets a value indicating whether the queue is full.
    /// </summary>
    public bool IsFull()
    {
        return count == capacity;
    }

    /// <summary>
    /// Adds an object to the end of the queue.
    /// </summary>
    /// <param name="item">The object to add to the queue.</param>
    public void Enqueue(T item)
    {
        if (IsFull())
        {
            Resize();
        }

        array[rear] = item;
        rear = IncrementIndex(rear);
        count++;
    }

    /// <summary>
    /// Removes and returns the object at the beginning of the queue.
    /// </summary>
    /// <returns>The object that is removed from the beginning of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Cannot dequeue from an empty queue");
        }

        T item = array[front];
        // Clear the slot to allow the garbage collector to reclaim memory if T is a reference type.
        array[front] = default(T); 
        front = IncrementIndex(front);
        count--;
        return item;
    }

    /// <summary>
    /// Returns the object at the beginning of the queue without removing it.
    /// </summary>
    /// <returns>The object at the beginning of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Cannot peek at an empty queue");
        }

        return array[front];
    }

    /// <summary>
    /// Doubles the capacity of the queue and re-orders the elements.
    /// </summary>
    private void Resize()
    {
        int newCapacity = capacity * 2;
        T[] newArray = new T[newCapacity];

        int currentIndex = front;
        for (int i = 0; i < count; i++)
        {
            newArray[i] = array[currentIndex];
            currentIndex = IncrementIndex(currentIndex);
        }

        array = newArray;
        front = 0;
        rear = count;
        capacity = newCapacity;
    }

    /// <summary>
    /// Returns a string that represents the current elements in the queue.
    /// </summary>
    /// <returns>A string in the format [item1, item2, ...]</returns>
    public string Display()
    {
        if (IsEmpty())
        {
            return "[]";
        }

        System.Text.StringBuilder result = new System.Text.StringBuilder("[");
        int currentIndex = front;
        for (int i = 0; i < count; i++)
        {
            // Use ?.ToString() to handle potential null values gracefully
            result.Append(array[currentIndex]?.ToString() ?? "null");
            if (i < count - 1)
            {
                result.Append(", ");
            }
            currentIndex = IncrementIndex(currentIndex);
        }
        result.Append("]");

        return result.ToString();
    }

    /// <summary>
    /// Determines whether an element is in the queue.
    /// </summary>
    /// <param name="item">The item to locate in the queue.</param>
    /// <returns>True if the item is found; otherwise, false.</returns>
    public bool Contains(T item)
    {
        int currentIndex = front;
        for (int i = 0; i < count; i++)
        {
            // Use EqualityComparer<T>.Default.Equals for robust comparison
            // This handles value types, reference types, and nulls correctly.
            if (EqualityComparer<T>.Default.Equals(array[currentIndex], item))
            {
                return true;
            }
            currentIndex = IncrementIndex(currentIndex);
        }
        return false;
    }

    /// <summary>
    /// Removes all objects from the queue.
    /// </summary>
    public void Clear()
    {
        // If T is a reference type, we should clear the array slots
        // to allow the GC to reclaim the objects.
        if (count > 0)
        {
            if (front < rear)
            {
                // The elements are in a single contiguous block
                Array.Clear(array, front, count);
            }
            else
            {
                // The elements are wrapped around the end of the array
                Array.Clear(array, front, capacity - front);
                Array.Clear(array, 0, rear);
            }
        }
        
        front = 0;
        rear = 0;
        count = 0;
    }


    public void Interleave()
    {
        if (count < 2)
        {
            return;
        }

        Node slow = head;
        Node fast = head;
        Node prev = null;

        while (fast != null && fast.Next != null)
        {
            prev = slow;
            slow = slow.Next;
            fast = fast.Next.Next;
        }

        prev.Next = null;

        Node firstHalf = head;
        Node secondHalf = slow;

        while (firstHalf != null && secondHalf != null)
        {
            Node temp1 = firstHalf.Next;
            Node temp2 = secondHalf.Next;

            firstHalf.Next = secondHalf;
            if (temp1 == null)
            {
                break;
            }
            secondHalf.Next = temp1;

            firstHalf = temp1;
            secondHalf = temp2;
        }

        

    }
}