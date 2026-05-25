using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1
{
    public class Order
    {
        public int OrderID { get; set; }
        public string Supplier { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string Supplier { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total
        {
            get
            {
                return Quantity * Price;
            }
        }
    }

    public static class OrderData
    {
        public static List<Order> Orders { get; set; } = new List<Order>();

        public static int GetNextOrderID()
        {
            if (Orders.Count == 0)
            {
                return 1;
            }

            return Orders.Max(order => order.OrderID) + 1;
        }
    }
}