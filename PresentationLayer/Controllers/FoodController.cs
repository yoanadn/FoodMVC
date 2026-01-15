using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    public class FoodController : Controller
    {
        private readonly FoodContext foodContext;

        public FoodController()
        {
            foodContext = new FoodContext();
        }

        public IActionResult Index()
        {
            var foods = foodContext.ReadAll();
            return View(foods);
        }

        public IActionResult Details(int id)
        {
            var food = foodContext.Read(id);
            if (food == null) return NotFound();
            return View(food);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Food food)
        {
            if (!ModelState.IsValid) return View(food);

            foodContext.Create(food);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var food = foodContext.Read(id);
            if (food == null) return NotFound();
            return View(food);
        }

        [HttpPost]
        public IActionResult Edit(Food food)
        {
            if (!ModelState.IsValid) return View(food);

            foodContext.Update(food);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var food = foodContext.Read(id);
            if (food == null) return NotFound();
            return View(food);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            foodContext.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
