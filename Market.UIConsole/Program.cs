using Market.BusinesLogicLayer.Dtos;
using Market.BusinesLogicLayer.Services;
using Market.DataAccessLayer.DataContext;
using Market.DataAccessLayer.Repositories;
using Market.DataAccessLayer.Repositories.Contracts;
using System;

namespace Market.ConsoleUI
{
    internal class Program
    {
        static IProductRepository productRepository = new ProductRepository();
        static ICategoryRepository categoryRepository = new CategoryRepository();

        static ProductManager productManager = new ProductManager(productRepository, categoryRepository);
        static CategoryManager categoryManager = new CategoryManager(categoryRepository);
        static void Main(string[] args)
        {
            var db = new MarketDataBase();
            Dictionary<string, Action> mainMenuCommands = new()
            {
                { "1", ProductMenu },
                { "2", CategoryMenu },
                { "0", ExitMenu }
            };

            while (true)
            {
                try
                {
                    ShowMainMenu();
                    Console.Write("Select an option: ");
                    string choice = Console.ReadLine();

                    if (!mainMenuCommands.ContainsKey(choice))
                        throw new Exception("Invalid option!");

                    if (choice == "0")
                    {
                        mainMenuCommands["0"]();
                        return;
                    }

                    mainMenuCommands[choice]();

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ Error: {ex.Message}");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
        static void ShowMainMenu()
        {
            Console.WriteLine("===== MARKET SYSTEM =====");
            Console.WriteLine("1. Products");
            Console.WriteLine("2. Categories");
            Console.WriteLine("0. Exit");
        }

        static void ProductMenu()
        {
            Dictionary<string, Action> productMenu = new()
            {
                { "1", () => ListProducts() },
                { "2", () => AddProduct() },
                { "3", () => UpdateProduct() },
                { "4", () => DeleteProduct() },
                { "0", () => { } }
            };

            while (true)
            {
                Console.WriteLine("===== PRODUCT MENU =====");
                Console.WriteLine("1. List products");
                Console.WriteLine("2. Add product");
                Console.WriteLine("3. Update product");
                Console.WriteLine("4. Delete product");
                Console.WriteLine("0. Back");

                Console.Write("Select: ");
                string choice = Console.ReadLine();

                if (choice == "0") return;

                if (!productMenu.ContainsKey(choice))
                    throw new Exception("Invalid product option!");

                productMenu[choice]();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

            }
        }

        static void CategoryMenu()
        {
            Dictionary<string, Action> categoryMenu = new()
            {
                { "1", () => ListCategories() },
                { "2", () => AddCategory() },
                { "3", () => UpdateCategory() },
                { "4", () => DeleteCategory() },
                { "0", () => { } }
            };

            while (true)
            {
                Console.WriteLine("===== CATEGORY MENU =====");
                Console.WriteLine("1. List categories");
                Console.WriteLine("2. Add category");
                Console.WriteLine("3. Update category");
                Console.WriteLine("4. Delete category");
                Console.WriteLine("0. Back");

                Console.Write("Select: ");
                string choice = Console.ReadLine();

                if (choice == "0") return;

                if (!categoryMenu.ContainsKey(choice))
                    throw new Exception("Invalid category option!");

                categoryMenu[choice]();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

            }
        }
        static void ListProducts()
        {
            var products = productManager.GetProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in products)
                Console.WriteLine($"Id:{p.Id} | {p.Name} | {p.Price} | {p.CategoryName}");
        }

        static void AddProduct()
        {
            var categories = categoryManager.GetCategories();
            if (categories.Count == 0)
                throw new Exception("No categories exist!");

            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Category name: ");
            string catName = Console.ReadLine();

            var category = categories
                .FirstOrDefault(c => c.Name.Equals(catName, StringComparison.OrdinalIgnoreCase));

            if (category == null)
                throw new Exception("Category not found!");

            productManager.AddProduct(new CreateProductDto
            {
                Id = id,
                Name = name,
                Price = price,
                CategoryId = category.Id
            });

            Console.WriteLine("✓ Product added");
        }

        static void UpdateProduct()
        {
            Console.Write("Product id: ");
            int id = int.Parse(Console.ReadLine());

            var product = productManager.GetProductById(id);
            if (product == null)
                throw new Exception("Product not found!");

            Console.Write("New name: ");
            string name = Console.ReadLine();

            Console.Write("New price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("New category name: ");
            string catName = Console.ReadLine();

            var category = categoryManager.GetCategories()
                .FirstOrDefault(c => c.Name.Equals(catName, StringComparison.OrdinalIgnoreCase));

            if (category == null)
                throw new Exception("Category not found!");

            productManager.UpdateProduct(
                 id,
                 price,
                 new UpdateProductDto
                 {
                     Name = name,
                     Price = price,
                     CategoryId = category.Id
                 }
             );


            Console.WriteLine("✓ Product updated");
        }

        static void DeleteProduct()
        {
            Console.Write("Product id: ");
            int id = int.Parse(Console.ReadLine());

            var product = productManager.GetProductById(id);
            if (product == null)
                throw new Exception("Product not found!");

            productManager.DeleteProduct(id);
            Console.WriteLine("✓ Product deleted");
        }
        static void ListCategories()
        {
            var categories = categoryManager.GetCategories();
            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found.");
                return;
            }

            foreach (var c in categories)
                Console.WriteLine($"Id:{c.Id} | {c.Name}");
        }

        static void AddCategory()
        {
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            categoryManager.AddCategory(new CreateCategoryDto
            {
                Id = id,
                Name = name
            });

            Console.WriteLine("✓ Category added");
        }

        static void UpdateCategory()
        {
            Console.Write("Category id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("New name: ");
            string name = Console.ReadLine();

            categoryManager.UpdateCategory(id, new UpdateCategoryDto
            {
                Name = name
            });

            Console.WriteLine("✓ Category updated");
        }

        static void DeleteCategory()
        {
            Console.Write("Category id: ");
            int id = int.Parse(Console.ReadLine());

            categoryManager.DeleteCategory(id);
            Console.WriteLine("✓ Category deleted");
        }

        static void ExitMenu()
        {
            Console.WriteLine("Goodbye 👋");
        }
    }
}
