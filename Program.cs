using System.ComponentModel.Design;
using System.Diagnostics;
using System.Threading.Tasks.Dataflow;
using System.Transactions;

namespace e.shoping
{
    internal class Program
    {   
        static Stack<string> actions = new Stack<string>();
        static public List<string> cartItems = new List<string>();
        static public Dictionary<string, double> itemPrices = new Dictionary<string, double>()
        
        {
            {"camara",1500 },
            {"laptop",3000 },
            {"TV",2500}
        }
        ;
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("welcome to the shopping system ");
                Console.WriteLine("===================================");
                Console.WriteLine(" 1) Add item to cart");
                Console.WriteLine(" 2) Remove item from cart");
                Console.WriteLine(" 3) View cart items ");
                Console.WriteLine(" 4) Checkout");
                Console.WriteLine(" 5) Undo last action");
                Console.WriteLine(" 6) Exit");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        Add_item();
                        break;

                    case 2:

                        Remove_item();
                        break;

                    case 3:
                        view_cart_items();
                        break;

                    case 4:
                        Checkout();
                        break;
                    case 5:
                        Undo_last_action();
                        break;
                    case 6:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine(" Please try again ");
                        break;



                }
            }
        }

        private static void Add_item()
        {
            Console.WriteLine(" avaiable itams ");
            foreach(var item in itemPrices)
            {
                Console.WriteLine($"Itam :{item.Key} price :{item.Value}");
            }
            Console.WriteLine("please enter the product name ");
            string  cartItem=Console.ReadLine();

            if (itemPrices.ContainsKey(cartItem)){
                cartItems.Add(cartItem);
                actions.Push($"item {cartItem} is added to your cart ");
                Console.WriteLine($" item {cartItem} is added to your cart");
            }
            else
            {
                Console.WriteLine(" item is out of stock or not avalable");  
            }
        }

        private static void Remove_item()
        {
            view_cart_items();
            if (cartItems.Any())
            {

                Console.WriteLine("please rnter item to remove :");
                string itemtoRemove = Console.ReadLine();
                if (cartItems.Contains(itemtoRemove))
                {
                    cartItems.Remove(itemtoRemove);
                    actions.Push($"item {itemtoRemove} removed from cart");
                    Console.WriteLine($"item {itemtoRemove} removed");
                }
                else
                {
                    Console.WriteLine("item does not exist in shopping cart ");
                }

            }
        }
        private static void view_cart_items()
        {
            Console.WriteLine("your cart item");
            if (cartItems.Any())
            {
                var itemPriceCollection =GetCartPrices();
                foreach (var item in itemPriceCollection)
                {
                    Console.WriteLine($"item {item.Item1} ,price: {item.Item2}");
                }
            }
            else
            {
                Console.WriteLine("cart is empty");
            }
        }


        private static IEnumerable<Tuple<string, double>> GetCartPrices() {

            var cartprices = new List<Tuple<string, double>>();
            foreach (var item in cartItems) {
                double price=0;
                bool founditem = itemPrices.TryGetValue(item,out price);
                if (founditem) { 
                    Tuple<string,double> itamprice =new Tuple<string,double>(item, price);
                    cartprices.Add(itamprice);
                }
            };

            return cartprices;  
        }

       private static void Checkout()
        {
            if (cartItems.Any()) {

                double totalPrice = 0;
                Console.WriteLine("tour cart item are :");
                var itemincart=GetCartPrices();
                foreach (var item in itemincart)
                {
                    totalPrice += item.Item2;
                    Console.WriteLine(item.Item1+"  "+item.Item2);
                        
                }
                Console.WriteLine($"total price to pay {totalPrice}");
                Console.WriteLine(" thank you ");
                cartItems.Clear();
            }
            else
            {
                Console.WriteLine(" your cart is empty ");
            }
                  
         }

        private static void Undo_last_action()
        {

            if (actions.Any()) {
                string lastaction = actions.Pop();
                Console.WriteLine($"your last item is {lastaction}");
                
                var actonArray = lastaction.Split();

                if (lastaction.Contains("added")){
                    cartItems.Remove(actonArray[1]);
                }
                else if (lastaction.Contains("removed"))
                {
                    cartItems.Add(actonArray[1]);
                }
            }
            
        }

        
      
    }
}
