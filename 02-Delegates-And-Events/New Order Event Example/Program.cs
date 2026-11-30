using System;


public class NewOrderEventsArgs : EventArgs
{
    public  int OrderID { get; }
    public decimal OrderTotalPrice { get; }
    public string ClientEmail { get; }
    public NewOrderEventsArgs(int OrderID, decimal OrderTotalPrice, string ClientEmail)
    {
        OrderID = OrderID;
        OrderTotalPrice = OrderTotalPrice;
        ClientEmail = ClientEmail;


    }

}
public class Order
{
  public event EventHandler<NewOrderEventsArgs> NewOrderCreated;

    public void CreateNewOrder(int OrderID, decimal OrderTotalPrice, string ClientEmail)
    {
        Console.WriteLine($"New Order Created with ID: {OrderID}, Total Price: {OrderTotalPrice}, Client Email: {ClientEmail}");

        if(NewOrderCreated != null)
        {
            NewOrderCreated(this, new NewOrderEventsArgs(OrderID, OrderTotalPrice, ClientEmail));
        }
       
    }
}
public class EmailService
{

    public void Subscribe(Order order)
    {
     
        order.NewOrderCreated += HandleNewOrder;


    }
    public void UnSubscribe(Order order)
    {

        order.NewOrderCreated -= HandleNewOrder;

    }
    public void HandleNewOrder(object sender, NewOrderEventsArgs e)
    {
        Console.WriteLine("-----------------Email Service-----------------");
        Console.Write("Email Service recieved a new order event: ");
        Console.WriteLine($"Order ID: {e.OrderID}");
        Console.WriteLine($"Order Total Price: {e.OrderTotalPrice}");
        Console.WriteLine($"Client Email: {e.ClientEmail}");

    }

}
public class  SMSService
{

    public void Subscribe(Order order)
    {

        order.NewOrderCreated += HandleNewOrder;


    }
    public void UnSubscribe(Order order)
    {

        order.NewOrderCreated -= HandleNewOrder;

    }
    public void HandleNewOrder(object sender, NewOrderEventsArgs e)
    {
        Console.WriteLine("-----------------SMS Service-----------------");
        Console.Write("SMS Service recieved a new order event: ");
        Console.WriteLine($"Order ID: {e.OrderID}");
        Console.WriteLine($"Order Total Price: {e.OrderTotalPrice}");
        Console.WriteLine($"Client Email: {e.ClientEmail}");

    }


}

public class Program
{
    static void Main(string[] args)
    {
       
         Order order = new Order();
        order.CreateNewOrder(1,100.50m,"john.doe@example.com");

        EmailService emailService = new EmailService();
        emailService.Subscribe(order);
    

    }
}


