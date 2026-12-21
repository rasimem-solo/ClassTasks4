using System.Text;

namespace ClassTasks4;

public class OnlineOrder : Order
{
    public int Distance { get; private set; }

    public OnlineOrder(int id, string productName, int price, int distance) : base(id, productName, price)
    {
        Distance = distance;
    }

    public OnlineOrder(int id, string productName, int count, int price, int distance) : base(id, productName, count, price)
    {
        Distance = distance;
    }

    public int GetDeliveryPrice()
    {
        return Distance / 5 * 2;
    }

    public string GetDetails()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(ToString());
        sb.AppendLine($"Məsafə: {Distance} Km");
        sb.AppendLine($"Çatdırılma: {GetDeliveryPrice()} AZN");
        sb.Append($"Ümumi Məbləğ Çatdırılma ilə: {GetTotalPrice() + GetDeliveryPrice()} AZN");
        return sb.ToString();
    }
}
