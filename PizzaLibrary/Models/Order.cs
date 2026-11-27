using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;

namespace PizzaLibrary.Models
{
    public class Order
    {
        private List<IMenuItem> _orderItems;
        public Order(ICustomer customer)
        {
            _orderItems = new List<IMenuItem>();
            Customer = customer;
            Commentary = "";
        }


        public ICustomer Customer { get; set; }

        public void AddOrderItemAndAmount(IMenuItem menuitem,int amount)
        {

            for (int i = 0; i < amount; i++)
            {
                _orderItems.Add(menuitem);
            }

        }

        public void AddCommentary(string commentary)
        {
            Commentary = commentary;
        }

        public string Commentary { get; set; }


        public List<IMenuItem> OrderItems
        {
            get { return _orderItems; }
            set { _orderItems = value; }
        }

        public int ItemCount
        {
            get { return _orderItems.Count; }
        }

        private string WriteItems()
        {
            string itemsString = "";
            foreach (IMenuItem item in _orderItems)
            {
                itemsString = itemsString + item.Name + " ";
            }
            return itemsString;
        }

        private string CustomerNameOrNoName()
        {
            if (Customer != null)
            {
                return Customer.Name;
            }
            return "Ingen tilknyttet person";
        }
        public override string ToString()
        {
            return $"Customer name : {CustomerNameOrNoName()}, Items : {WriteItems()}";
        }

    }
}
