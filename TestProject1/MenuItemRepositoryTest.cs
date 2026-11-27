using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using PizzaLibrary.Services;

namespace TestProject1
{
    [TestClass]
    public sealed class MenuItemRepositoryTest
    {
        [TestMethod]
        public void AddMenuItemTest_OK()
        {
            //arrange
            MenuItemRepository mrepo1 = new MenuItemRepository();
            IMenuItem item2 = new MenuItem("test",20,"test123123",MenuType.TILBEHØR);
            int numbersOfItemsBefore = mrepo1.Count;

            //act
            mrepo1.AddMenuItem(item2);

            int numbersOfItemsAfter = mrepo1.Count;

            //assert
            Assert.AreEqual(numbersOfItemsBefore + 1, numbersOfItemsAfter);
        }



        [TestMethod]
        public void RemoveMenuItem_works()
        {
            MenuItemRepository mrepo1 = new MenuItemRepository();
            IMenuItem item1 = new MenuItem("test1", 20, "test123123", MenuType.TILBEHØR);

            int numbersofitemsbefore = mrepo1.Count;

            mrepo1.AddMenuItem(item1);

            mrepo1.RemoveMenuItem(item1.No);

            int numbersofitemsafter = mrepo1.Count;

            Assert.AreEqual(numbersofitemsbefore, numbersofitemsafter);
        }
    }
}
