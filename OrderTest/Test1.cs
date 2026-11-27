using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;


namespace OrderTest


{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Add_Two_Same_Pizzas()
        {
            ICustomer c1 = new Customer("Test", "23232", "awdawda");
            Order o1 = new Order(c1);
            IMenuItem i1 = new MenuItem("Test", 29, "testetset", MenuType.PIZZECLASSSICHE);

            int amount = 2;

            o1.AddOrderItemAndAmount(i1, amount);

            Assert.AreEqual(amount, o1.ItemCount);
            
        }
    }
}
