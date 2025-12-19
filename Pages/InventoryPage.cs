using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs_N2N_Testing.Pages
{
    public class InventoryPage : BasePage
    {
        private By _inventoryItems = By.ClassName("inventory_item");
        private By _itemNames = By.ClassName("inventory_item_name");
        private By _itemPrices = By.ClassName("inventory_item_price");
        private By _sortDropdown = By.ClassName("product_sort_container");
        private By _addToCartButtons = By.CssSelector("button[id^='add-to-cart']");
        private By _removeButtons = By.CssSelector("button[id^='remove']");
        private By _itemImages = By.CssSelector("img.inventory_item_img");
        private By _cartBadge = By.ClassName("shopping_cart_badge");
        private By _itemLinks = By.CssSelector(".inventory_item_name");

        public InventoryPage(IWebDriver driver) : base(driver) { }

        public int GetInventoryItemCount()
        {
            return _driver.FindElements(_inventoryItems).Count;
        }
        public List<string> GetItemNames()
        {
            return _driver.FindElements(_itemNames).Select(e => e.Text).ToList();
        }

        public List<decimal> GetItemPrices()
        {
            return _driver.FindElements(_itemPrices)
                          .Select(e => Decimal.Parse(e.Text.Replace("$", "")))
                          .ToList();
        }

        public void SelectSortOption(string value)
        {
            var selectedElement = new SelectElement(_driver.FindElement(_sortDropdown));
            selectedElement.SelectByValue(value);
        }

        public void ClickFirstAddToCart()
        {
            _driver.FindElements(_addToCartButtons).First().Click();
        }

        public bool IsFirstButtonRemove()
        {
            return (_driver.FindElements(_removeButtons).Count > 0);
        }

        public IList<String> GetImageSources()
        {
            return _driver.FindElements(_itemImages)
                          .Select(e => e.GetAttribute("src"))
                          .ToList()!;
        }

        public int GetCartBadgeCount()
        {
            try
            {
                string count = _driver.FindElement(_cartBadge).Text;
                return int.Parse(count);
            }
            catch (NoSuchElementException)
            {
                return 0;
            }
        }

        public void ClickRemoveButton()
        {
            _driver.FindElements(_removeButtons).First().Click();
        }

        public bool IsFirstButtonAddToCart()
        {
            return _driver.FindElements(_addToCartButtons).Count > 0;
        }

        public void ClickItemName(int index)
        {
            _driver.FindElements(_itemLinks)[index].Click();
        }
        public void RefreshPage()
        {
            _driver.Navigate().Refresh();
        }

        internal void ClickAddToCartByIndex(int v)
        {
            _driver.FindElements(_addToCartButtons)[v].Click();
        }

        //TODO: Add the logout and the sidebar to test it in the future
    }
}
