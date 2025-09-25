using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using yuyuyu.Models;

namespace yuyuyu.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ExpensesDbContext context;  

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext context)
        {
            _logger = logger;
            this.context = context;
        }

        public IActionResult Index()
        {
            var allExpenses = this.context.Expenses.ToList();
            return View(allExpenses);
        }
        public IActionResult Expenses() 
        {
            var allExpenses = this.context.Expenses.ToList();
            return View(allExpenses);
        }
        public IActionResult CreateEditExpense(int? id) 
        {
            if (id != null) {var expensesInDb = this.context.Expenses.SingleOrDefault(expense => expense.Id == id);
                return View(expensesInDb);
            }
            
            return View();
        }
        public IActionResult DeleteExpense(int id) 
        {
            var expensesInDb = this.context.Expenses.SingleOrDefault(expense => expense.Id == id);
            this.context.Remove(expensesInDb);
            this.context.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult CreateEditExpenseForm(Expense model) 
        {
            if(model.Id == 0) {this.context.Expenses.Add(model); }
            else { this.context.Expenses.Update(model); }

                this.context.SaveChanges(); 
            return RedirectToAction("Expenses");
        }
 
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
