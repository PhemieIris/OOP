using System;
using System.Collections.Generic;
using System.Linq;

public class MenuItem
{
    public string Name { get; set; }
    public string Id { get; set; }
    public decimal Price { get; set; }
    public MenuItem(string name, string id, decimal price)
    {
        Name = name;
        Id = id;
        Price = price;
    }
    public virtual void Input()
    {
        Console.WriteLine("Nhap ten cua mat hang: ");
        Name = Console.ReadLine();
        Console.WriteLine("Nhap so thu tu cua mat hang tren: ");
        Id = Console.ReadLine();
        Console.WriteLine("Nhap gia cua mat hang tren: ");
        Price = Convert.ToDecimal(Console.ReadLine());
    }
    public virtual void Output()
    {
        Console.WriteLine($"So thu tu: {Id}, Mat hang: {Name},Gia ca: {Price}");
    }
}

public class FoodItem : MenuItem
{
    public int PrepareTime { get; set; }
    public FoodItem(string name, string id, decimal price, int prepareTime) : base(name, id, price)
    {
        PrepareTime = prepareTime;
    }
    public override void Input()
    {
        base.Input();
        Console.WriteLine("Nhap thoi gian chuan bi: ");
        PrepareTime = Convert.ToInt32(Console.ReadLine());
    }
    public override void Output()
    {
        base.Output();
        Console.WriteLine($"Thoi gian chuan bi: {PrepareTime}");
    }
}

public class DrinkItem : MenuItem
{
    public string Size { get; set; }
    public bool IsHot { get; set; }
    public bool IsCold { get; set; }
    public DrinkItem(string name, string id, decimal price, string size, bool isHot, bool isCold) : base(name, id, price)
    {
        Size = size;
        IsHot = isHot;
        IsCold = isCold;
    }
    public override void Input()
    {
        base.Input();
        Console.WriteLine("Nhap size: ");
        Size = Console.ReadLine();
        Console.WriteLine("Do uong nong ? (true/false): ");
        if (bool.TryParse(Console.ReadLine(), out bool hot))
        {
            IsHot = hot;
        }
        else
        {
            IsHot = false;
        }
        Console.WriteLine("Do uonh lanh? (true/false): ");
        if (bool.TryParse(Console.ReadLine(), out bool cold))
        {
            IsCold = cold;
        }
        else
        {
            IsCold = false;
        }
    }
    public override void Output()
    {
        base.Output();
        Console.WriteLine($"Size: {Size}, Do uong nong: {IsHot}, Do uong lanh: {IsCold}");
    }
}


public class Customer
{
    public string Name { get; set; }
    public string Id { get; set; }
    public string Phone { get; set; }
    public Customer(string name, string id, string phone)
    {
        Name = name;
        Id = id;
        Phone = phone;
    }
    public void Output()
    {

    }
}

public class OrderedItem
{
    public MenuItem Item { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get => Item.Price * Quantity; }
    public OrderedItem(MenuItem item, int quantity)
    {
        Item = item;
        Quantity = quantity;
    }
}

public class Order
{
    public string OrderId { get; set; }
    public Customer Customer { get; set; }
    public List<OrderedItem> Items { get; set; }
    public decimal Total { get => Items.Sum(item => item.SubTotal); }
    public Order(string orderId, Customer customer)
    {
        OrderId = orderId;
        Customer = customer;
        Items = new List<OrderedItem>();
    }
    public void AddItem()
    {

    }
    public void Output()
    {

    }
}

public class FoodStallSystem
{
    public string StallName { get; set; }
    public List<MenuItem> Menu { get; set; }
    public List<Customer> Customers { get; set; }
    public List<Order> Orders { get; set; }
    public decimal DailyRevenue { get => Orders.Sum(order => order.Total); }
    public FoodStallSystem(string stallName)
    {
        StallName = stallName;
        Menu = new List<MenuItem>();
        Customers = new List<Customer>();
        Orders = new List<Order>();
    }
    public void AddMenuItem()
    {

    }
    public void AddCustomer()
    {

    }
    public void CreateOrder()
    {

    }
    public void AddToOrder()
    {

    }
    public void OutputOrder()
    {

    }
    public void CalculateDailyRevenue()
    {

    }
}
public class Program
{
    static void Main(string[] arg)
    {

    }
}