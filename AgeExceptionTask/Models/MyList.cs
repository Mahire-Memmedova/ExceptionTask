namespace ExceptionTask.Models;

public class MyList<T>
{
    public T[] numbers = new T[0];
   

    public void Add(T num)
    {
        Array.Resize(ref numbers, numbers.Length + 1);
        numbers[numbers.Length - 1] = num;
    }
    public bool Remove(T num)
    {
        int index = -1;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (Equals(numbers[i], num))
                {
                index = i;
                break;
                }
        }
        if (index == -1)
            return false;
        for (int i = index; i < numbers.Length-1; i++)
        {
            numbers[i] = numbers[i + 1];
        }
        Array.Resize(ref numbers, numbers.Length - 1);
        return true;

    }

    public void Clear()
    {
        numbers = new T[0];

    }
    public bool Contains(T num)
    {
        foreach (T element in numbers)
        {
            if (Equals(element, num))
            {
                return true;
            }
        }
        return false;
    }
    public int Count
    {
        get { return numbers.Length; }
    }
}