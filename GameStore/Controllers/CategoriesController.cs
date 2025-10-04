using GameStore.Models;
using GameStore.Services;
using Microsoft.AspNetCore.Mvc;

public class CategoriesController : Controller
{
    private readonly ICategory _categories;

    public CategoriesController(ICategory categories)
    {
        _categories = categories;
    }

    public IActionResult Index()
    {
        return View(_categories.GetAllCategories());
    }

    [HttpPost]
    public IActionResult AddCategory(Category category)
    {
        _categories.AddCategory(category);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult EditCategory(int id)
    {
        ViewBag.EditId = id;
        return View(nameof(Index), _categories.GetAllCategories());
    }

    [HttpPost]
    public IActionResult UpdateCategory(Category category)
    {
        _categories.UpdateCategory(category);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeleteCategory(int id)
    {
        var category = new Category { Id = id };
        _categories.DeleteCategory(category);
        return RedirectToAction(nameof(Index));
    }
}