using HW03_u24657418.Models;
using Microsoft.SqlServer.Server;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;

namespace HW03_u24657418.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();
        public async Task<ActionResult> Index(int staffPage = 1, int customerPage = 1, int brandId = 0, int categoryId = 0)
        {

            int staffSize = 1;
            int customerSize = 1;
            int maxPages = 10;

            var staffs = db.staffs.Include(s => s.stores).Include(s => s.staffs2).OrderBy(s => s.staff_id);
            var query = await staffs.Skip((staffPage - 1) * staffSize).Take(staffSize).ToListAsync();


            var customers = db.customers.OrderBy(c => c.customer_id);
            var queryCust = await customers.Skip((customerPage - 1) * customerSize).Take(customerSize).ToListAsync();


            var products = db.products.Include(p => p.brands).Include(p => p.categories).AsQueryable();

            if (brandId != 0)
            {
                products = products.Where(p => p.brand_id == brandId);
            }

            if (categoryId != 0)
            {
                products = products.Where(p => p.category_id == categoryId);
            }

            var queryProduct = await products.ToListAsync();
          

            var stores = await db.stores.ToListAsync();

            int totalStaff = await db.staffs.CountAsync();
            int totalCustomer = await db.customers.CountAsync();
            int totalCustPages = (totalCustomer + customerSize - 1) / customerSize;

            ViewBag.Staffs = query;
            ViewBag.Customers = queryCust;
            ViewBag.Products = queryProduct;
            ViewBag.Stores = stores;

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            ViewBag.SelectedBrand = brandId;
            ViewBag.SelectedCategory = categoryId;

            ViewBag.startPage = 1; 
            ViewBag.endPage = Math.Min(maxPages, totalCustPages);

            ViewBag.CurrentCustomerPage = customerPage;
            ViewBag.TotalCustomerPages = totalCustPages;

            ViewBag.CurrentStaffPage = staffPage;
            ViewBag.TotalStaffPages = (totalStaff + staffSize - 1) / staffSize;

            return View();
           
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }



        public async Task<ActionResult> Report()
        {

            var report = await db.order_items.Include(o => o.products).GroupBy(o => o.products.product_name)
            .Select(p => new { productName = p.Key, TotalSold = p.Count() }).OrderByDescending(p => p.TotalSold).ToListAsync();
           
            ViewBag.Report = report;


            var archivePath = Path.Combine(Directory.GetCurrentDirectory(),"wwroot", "ArchiveReports");

            var files = Directory.Exists(archivePath) ?
                 Directory.GetFiles(archivePath).Select(f => Path.GetFileName(f)).ToList() : new List<string>();


            ViewBag.ArchiveFiles = files;

            return View();
        }



        [HttpPost]
        public  ActionResult DeleteReport(string fileName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(),"wwroot" ,"ArchiveReports", fileName);
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
            return RedirectToAction("Report");
        }


         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<FileResult> ExportReport(string format)
        {
            if (format == "csv")
            {
                
                var report = await db.order_items.Include(o => o.products).GroupBy(o => o.products.product_name)
                 .Select(p => new { productName = p.Key, TotalSold = p.Count() }).OrderByDescending(p => p.TotalSold).ToListAsync();


                var sb = new StringBuilder();
                sb.AppendLine("Product Name,Total Sold");

                foreach (var item in report)
                {
                    sb.AppendLine($"\"{item.productName}\",{item.TotalSold}");
                }

                
                return File(Encoding.UTF8.GetBytes(sb.ToString()),
                    "text/csv",
                    "PopularProducts.csv"
                );
            }

            return null;
        }


        public async Task<ActionResult> Maintain(int staffPage = 1, int customerPage = 1, int brandId = 0, int categoryId = 0)
        {
            int staffSize = 1;   
            int customerSize = 20; 
            int maxPages = 10;

            var staffs = db.staffs.Include(s => s.stores).Include(s => s.staffs2).OrderBy(s => s.staff_id);
            var query = await staffs.Skip((staffPage - 1) * staffSize).Take(staffSize).ToListAsync();


            var customers = db.customers.OrderBy(c => c.customer_id);
            var queryCust = await customers.Skip((customerPage - 1) * customerSize).Take(customerSize).ToListAsync();


            var viewModel = new MaintainViewModel
            {
                staffList = query,
                customerList = queryCust
            };





            var products = db.products.Include(p => p.brands).Include(p => p.categories).AsQueryable();

            if (brandId != 0)
            {
                products = products.Where(p => p.brand_id == brandId);
            }

            if (categoryId != 0)
            {
                products = products.Where(p => p.category_id == categoryId);
            }

            var queryProduct = await products.ToListAsync();
            

            var stores = await db.stores.ToListAsync();

            int totalStaff = await db.staffs.CountAsync();
            int totalCustomer = await db.customers.CountAsync();
            int totalCustPages = (totalCustomer + customerSize - 1) / customerSize;

            ViewBag.Staffs = query;
            ViewBag.Customers = queryCust;
            ViewBag.Products = queryProduct;
            ViewBag.Stores = stores;

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            ViewBag.SelectedBrand = brandId;
            ViewBag.SelectedCategory = categoryId;

            ViewBag.startPage = 1;
            ViewBag.endPage = Math.Min(maxPages, totalCustPages);

            ViewBag.CurrentCustomerPage = customerPage;
            ViewBag.TotalCustomerPages = totalCustPages;

            ViewBag.CurrentStaffPage = staffPage;
            ViewBag.TotalStaffPages = (totalStaff + staffSize - 1) / staffSize;




            return View(viewModel);
        }


        // GET: staffs/Create
        public ActionResult CreateStaff()
        {
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name");
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name");
            return PartialView("createStaff");
        }

        // POST: staffs/Creates

        [HttpPost, ActionName("staffCreate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staffs staffs)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(staffs);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name", staffs.manager_id);
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", staffs.store_id);
            return PartialView("createStaff", staffs);
        }


        // GET: customers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: customers/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customers customers)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(customers);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(customers);
        }



        // GET: staffs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            staffs staffs = db.staffs.Find(id);
            if (staffs == null)
            {
                return HttpNotFound();
            }
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name", staffs.manager_id);
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", staffs.store_id);
            return PartialView("_editStaff", staffs);
        }

        // POST: staffs/Edit/5
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staffs staffs)
        {
            if (ModelState.IsValid)
            {
                db.Entry(staffs).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Maintain");
            }
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name", staffs.manager_id);
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", staffs.store_id);
            return PartialView("_editStaff", staffs);
        }

        // GET: staffs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            staffs staffs = db.staffs.Find(id);
            if (staffs == null)
            {
                return HttpNotFound();
            }
            return View(staffs);
        }

        // POST: staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            staffs staffs = db.staffs.Find(id);
            db.staffs.Remove(staffs);
            await db.SaveChangesAsync();

            return RedirectToAction("Maintain");
        }


        // GET: customers/Edit/5
        public ActionResult Edited(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customers = db.customers.Find(id);
            if (customers == null)
            {
                return HttpNotFound();
            }
            return View(customers);
        }

        // POST: customers/Edit/5

        
        [HttpPost, ActionName("EditCust")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customers customers)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customers).State = EntityState.Modified;

                await db.SaveChangesAsync();
                return RedirectToAction("Maintain");
            }
            return PartialView("_editCustomer",customers);
        }

        // GET: customers/Delete/5
        public ActionResult DeleteCust(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customers = db.customers.Find(id);
            if (customers == null)
            {
                return HttpNotFound();
            }
            return View(customers);
        }

        // POST: customers/Delete/5
        [HttpPost, ActionName("DeleteCust")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmedCust(int id)
        {
            customers customers = db.customers.Find(id);
            db.customers.Remove(customers);

            await db.SaveChangesAsync();
            return RedirectToAction("Maintain");
        }

        // GET: products/Edit/5
        public ActionResult EditPro(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = db.products.Find(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            return View(products);
        }

        // POST: products/Edit/5
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] products products)
        {
            if (ModelState.IsValid)
            {
                db.Entry(products).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Maintain");
            }
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            return View(products);
        }

        // GET: products/Delete/5
        public ActionResult Deleted(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = db.products.Find(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            return View(products);
        }

        // POST: products/Delete/5
        [HttpPost, ActionName("DeletePro")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteProduct(int id)
        {
            products products = db.products.Find(id);
            db.products.Remove(products);
            db.SaveChanges();
            return RedirectToAction("Maintain");
        }
    }
}