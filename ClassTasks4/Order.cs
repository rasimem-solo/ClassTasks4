namespace ClassTasks4;

public class Order
{
    public int Id { get; private set; }
    public string ProductName { get; private set; }
    public int Count { get; private set; }
    public int Price { get; private set; }

    public Order(int id, string productName, int price) : this(id, productName, 1, price)
    {
    }

    public Order(int id, string productName, int count, int price)
    {
        Id = id;
        ProductName = productName;
        Count = count;
        Price = price;
    }

    public int GetTotalPrice()
    {
        return Count * Price;
    }

    public void IncreaseCount(int n = 1)
    {
        Count += n;
    }

    public void ChangePrice(int newPrice, out int diff)
    {
        diff = newPrice - Price;
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"Sifariş ID: {Id}\n" +
               $"Məhsul: {ProductName}\n" +
               $"Sayı: {Count}\n" +
               $"Qiymət: {Price} AZN\n" +
               $"Ümumi Məbləğ: {GetTotalPrice()} AZN";
    }
}
