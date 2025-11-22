using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestwebDel.Data;
using TestwebDel.Models;

namespace TestwebDel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;   
        }

        public IActionResult Index()
        {
              
            ICollection<ToDo> todo_co = _db.ToDos.ToList();    
            IList<ToDo> todo_il = _db.ToDos.ToList();
            IEnumerable<ToDo> todo_En = _db.ToDos;




            //_logger.Log(LogLevel.Information, "Collection - ICollection");
            //foreach (ToDo todo in todo_co)
            //{ _logger.Log(LogLevel.Information, "Collection - " + todo.Item); }

            //_logger.Log(LogLevel.Information, "Collection - IList");
            //foreach (ToDo todo in todo_il)
            //{ _logger.Log(LogLevel.Information, "Collection - " + todo.Item); }

            _logger.Log(LogLevel.Information, "-------- with IEnumerable");
            foreach (ToDo todo in todo_En)
            { _logger.Log(LogLevel.Information, "Collection - " + todo.Item); }

            return View();

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
