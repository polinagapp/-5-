using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КТ5 ГАПОНОВА ПОЛИНА
{
    internal class Program
    {
        static void Main(string[] args)
        { //создаем продукты, корзину. добавляем продукты в корзину, показываем корзину. потом считаем сумму и выводим в консоль
            Product product1 = new Product("мандарин", 2000);
            Product product2 = new Product("дикий огурец", 50000);
            Product product3 = new Product("лимон", 1000);
            Cart myCart = new Cart();
            myCart.AddProduct(product1);
            myCart.AddProduct(product2);
            myCart.AddProduct(product3);
            myCart.ShowCart();
            int total = myCart.GetTotal();
            Console.WriteLine($"\nобщая сумма на {total} рублей");
        }

    }
    //1
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public Product(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }
    //2
    public class Cart
        {
        private List<Product> products = new List<Product>();
        
         //3
    public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine($"товар'{product.Name}'добавлен в корзину");
        }
        //4
        public int GetTotal()
        {
            int total = 0;
            //немножно приколы питона в помощь :))
            //i как номер товара в списке
            //счет начинается с 0
            //
            for (int i = 0; i < products.Count; i++)
                //что делаем с каждым товаром,шаг1 шаг2 и тд
                //работает пока не .....затем переходим к след. товару (i++)
            {
                total += products[i].Price; //товар под номером
            }
            return total;
        }
        //5
        public void ShowCart()
        {
            Console.WriteLine("корзина : ");
            for (int i = 0; i < products.Count; i++) //работает пока номер товара меньше, чем общее кол-во товаров. не выходит за пределы списка
            {
                Console.WriteLine($"{i + i}.{products[i].Name} - {products[i].Price} рублей");
            }
        }
    }

}
