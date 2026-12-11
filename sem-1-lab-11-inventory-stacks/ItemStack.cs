using System;

public class ItemStack
{
    public string Item { get; }

    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (item == null || item.Trim() == "")
        {
            throw new ArgumentException("Название предмета не может быть пустым.");
        }

        if (count < 0)
        {
            throw new ArgumentException("Количество не может быть отрицательным.");
        }

        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединить " + first.Item + " и " + second.Item + ".");
        }

        return new ItemStack(first.Item, first.Count + second.Count);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество не может быть отрицательным.");
        }

        if (amount > stack.Count)
        {
            throw new InvalidOperationException("В стопке только " + stack.Count + " предметов.");
        }

        return new ItemStack(stack.Item, stack.Count - amount);
    }

    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
        {
            return false;
        }

        return first.Item == second.Item && first.Count == second.Count;
    }

    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override bool Equals(object obj)
    {
        ItemStack other = obj as ItemStack;

        if (other == null)
        {
            return false;
        }

        return this == other;
    }

    public override int GetHashCode()
    {
        return Item.GetHashCode() + Count;
    }

    public override string ToString()
    {
        return Item + " x" + Count;
    }

    public ItemStack[] Split(int parts)
    {
        if (parts <= 0)
        {
            throw new ArgumentException("Количество частей должно быть больше нуля.");
        }

        if (parts > Count)
        {
            throw new InvalidOperationException("Нельзя разделить " + Count + " предметов на " + parts + " частей.");
        }

        ItemStack[] result = new ItemStack[parts];

        int baseCount = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int count = baseCount;

            if (i == 0)
            {
                count += remainder;
            }

            result[i] = new ItemStack(Item, count);
        }

        return result;
    }
}
