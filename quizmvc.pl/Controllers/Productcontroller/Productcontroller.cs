using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using quizmvc.bl.Dtos;
using quizmvc.bl.Service;
using quizmvc.dl.Context;
using quizmvc.pl.viewmodels;

namespace quizmvc.pl.Controllers.ProductController
{
    public class ProductController : Controller
    {
        private readonly iproductservice _d;
        private readonly ILogger<ProductController> logger;
        private readonly IWebHostEnvironment webHost;
        private readonly DBcontextquiz _context;

        public ProductController(
            iproductservice _d,
            ILogger<ProductController> logger,
            IWebHostEnvironment webHost,
            DBcontextquiz _context)
        {
            this._d = _d;
            this.logger = logger;
            this.webHost = webHost;
            this._context = _context;
        }

        public IActionResult Index()
        {
            var res = _d.getallservice();
            return View(res);
        }

    
        [HttpGet]
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(addprod dep)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(dep);
            }

            try
            {
                var res = _d.addprod(dep);
                if (res > 0)
                    return RedirectToAction("Index");

                ModelState.AddModelError("", "Can't create product");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while creating product");
                ModelState.AddModelError("", "An error occurred while creating product");
            }

            LoadCategories();
            return View(dep);
        }

        
        public IActionResult Details(int? id)
        {
            if (id is null) return BadRequest();

            var res = _d.getdetails(id.Value);
            if (res is null) return NotFound();

            var ret = new Updatevm
            {
                id = res.id,
                name = res.name,
                catid = res.catid,
                price = res.price,
                Quantity = res.Quantity,
                catname = res.catname
            };

            return View(ret);
        }

        
        [HttpGet]
        public IActionResult Edit([FromRoute]int? id)
        {
            if (id is null) return BadRequest();

            var dep = _d.getdetails(id.Value);
            if (dep is null) return NotFound();

            var ret = new Updatevm
            {
                id = id.Value,
                name = dep.name,
                catid = dep.catid,
                price = dep.price,
                Quantity = dep.Quantity,
                catname = dep.catname
            };

            LoadCategories(dep.catid);
            return View(ret);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, Updatevm dep)
        {
            if (!ModelState.IsValid)
            {
             
                LoadCategories(dep.catid);
                return View(dep);
            }

            try
            {
                var ret = new editprod()
                {
                    id = id,
                    name = dep.name,
                    catid = dep.catid,
                    price = dep.price,
                    Quantity = dep.Quantity
                };

                var res2 = _d.updateprod(ret);

                if (res2 > 0)
                    return RedirectToAction("Index");

                ModelState.AddModelError("", "Can't update product");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while updating product");
                ModelState.AddModelError("", "An error occurred while updating product");
            }

        
            LoadCategories(dep.catid);
            return View(dep);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null) return BadRequest();

            var dep = _d.getdetails(id.Value);
            if (dep is null) return NotFound();

            return View(dep);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var res = _d.deleteprodt(id);
            if (res > 0)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Can't delete product");
            return View();
        }

        private void LoadCategories(int? selectedId = null)
        {
            ViewBag.Categories = _context.categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.name,
                    Selected = (selectedId != null && c.Id == selectedId)
                })
                .ToList();
        }
    }
}
