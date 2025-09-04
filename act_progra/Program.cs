// See https://aka.ms/new-console-template for more information
using act_progra.Domain;
using act_progra.Services;

ProductsService service = new ProductsService();
List<Products> products = service.GetProducts();
foreach (Products products1 in products)
{
    Console.WriteLine($"{products1.Id} - {products1.Name} - {products1.Price}");
}