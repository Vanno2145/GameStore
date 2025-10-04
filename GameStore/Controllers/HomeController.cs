using GameStore.Models;
using GameStore.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class HomeController : Controller
{
    private readonly IProduct _products;
    private readonly ICategory _categories;

    public HomeController(IProduct products, ICategory categories)
    {
        _products = products;
        _categories = categories;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.Categories = _categories.GetAllCategories();
        return View(_products.GetAllProducts().ToList());
    }

    [HttpPost]
    public IActionResult AddProduct(Product product)
    {
        _products.AddProduct(product);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult UpdateProduct(int id)
    {
        ViewBag.Categories = _categories.GetAllCategories();
        return View(_products.GetProduct(id));
    }

    [HttpPost]
    public IActionResult UpdateProduct(Product product)
    {
        _products.UpdateProduct(product);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult UpdateAll()
    {
        ViewBag.UpdateAll = true;
        return View(nameof(Index), _products.GetAllProducts());
    }

    [HttpPost]
    public IActionResult UpdateAll(Product[] products)
    {
        _products.UpdateAll(products);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        var product = _products.GetProduct(id);
        _products.DeleteProduct(product);
        return RedirectToAction(nameof(Index));
    }
}