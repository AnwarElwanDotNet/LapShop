using LapShop;
using LapShop.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    public class HomeController : Controller
    {
        private readonly IItems _clsItems;
        private readonly ISettings _ClsSettings;
        private readonly LapShopDbContext _context;
        public HomeController(LapShopDbContext context, IItems items, ISettings settings)
        {
            _context = context;
            _clsItems = items;
            _ClsSettings = settings;
        }
        // GET: HomeController
        public ActionResult Index()
        {

            var Vm = new VmHomePage();
            Vm.listAllItems = _clsItems.GetAllItemsInHomePage().Skip(20).Take(20).ToList();
            Vm.listRecommendedItems = _clsItems.GetAllItemsInHomePage().Skip(60).Take(10).ToList();
            Vm.listNewItems = _clsItems.GetAllItemsInHomePage().Skip(90).Take(10).ToList();
            Vm.listFreeDevivry = _clsItems.GetAllItemsInHomePage().Skip(200).Take(10).ToList();
            Vm.Settings = _ClsSettings.GetSettings();
            return View(Vm);
        }

    }
}
