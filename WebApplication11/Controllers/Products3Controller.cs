using Microsoft.AspNetCore.Mvc;
using WebApplication11.Data;
using WebApplication11.Models;
using ClosedXML.Excel;
using System.IO;

namespace WebApplication11.Controllers
{
    public class Products3Controller : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public Products3Controller(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }


        // ================= INDEX =================
        public IActionResult Index()
        {
            var data = _context.Products3.ToList();
            return View(data);
        }


        // ================= CREATE GET =================
        public IActionResult Create()
        {
            return View();
        }

        // Return partial view for modal load
        public IActionResult CreateModal()
        {
            var model = new Products3();
            return PartialView("_CreatePartial", new Products3());
        }


        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Products3 product)
        {
            ModelState.Remove("ProductImage");
            if (ModelState.IsValid)
            {
                // Image Upload
                if (product.ImageFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "Image");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(product.ImageFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    product.ProductImage = product.ImageFile.FileName;
                }

                product.CreatedDate = DateTime.Now;

                _context.Products3.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // ================= EDIT GET =================
        public IActionResult EditModal(int id)
        {
            var product = _context.Products3.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return PartialView("_EditPartial", product);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Products3 product)
        {
            var data = _context.Products3.Find(product.Id);

            if (data == null)
            {
                return NotFound();
            }

            // UPDATE FIELDS
            data.ProductName = product.ProductName;
            data.Category = product.Category;
            data.Price = product.Price;
            data.Stock = product.Stock;
            data.Status = product.Status;
            data.Brand = product.Brand;
            data.Description = product.Description;

            // IMAGE UPDATE
            if (product.ImageFile != null)
            {
                string folder = Path.Combine(_webHostEnvironment.WebRootPath, "Image");

                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(product.ImageFile.FileName);

                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                data.ProductImage = product.ImageFile.FileName;
            }

            _context.Update(data);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE GET =================
        public IActionResult Delete(int id)
        {
            var product = _context.Products3.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // ================= DELETE POST =================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products3.Find(id);

            if (product != null)
            {
                _context.Products3.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult ExportExcel()
        {
            var products = _context.Products3.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Products");

                // Header
                worksheet.Cell(1, 1).Value = "#";
                worksheet.Cell(1, 2).Value = "Product Name";
                worksheet.Cell(1, 3).Value = "Category";
                worksheet.Cell(1, 4).Value = "Brand";
                worksheet.Cell(1, 5).Value = "Price";
                worksheet.Cell(1, 6).Value = "Stock";
                worksheet.Cell(1, 7).Value = "Status";
                worksheet.Cell(1, 8).Value = "Created Date";

                int row = 2;
                int sno = 1;

                foreach (var item in products)
                {
                    worksheet.Cell(row, 1).Value = sno++;
                    worksheet.Cell(row, 2).Value = item.ProductName;
                    worksheet.Cell(row, 3).Value = item.Category;
                    worksheet.Cell(row, 4).Value = item.Brand;
                    worksheet.Cell(row, 5).Value = item.Price;
                    worksheet.Cell(row, 6).Value = item.Stock;
                    worksheet.Cell(row, 7).Value = item.Status;
                    worksheet.Cell(row, 8).Value = item.CreatedDate.ToString("dd MMM yyyy");

                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Products.xlsx");
                }
            }
        }
    }
}


