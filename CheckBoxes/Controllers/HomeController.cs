using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CheckBoxes.Models;

namespace CheckBoxes.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var model = new ViewModel
        {
            AcceptTerms = false,
            Text="I accept the terms"

        };
        return View(model);
    }


   [HttpPost]
public IActionResult Index(ViewModel data)
{
    var value = data.AcceptTerms;

    var model = new ViewModel
    {
        AcceptTerms = data.AcceptTerms,
        Text = "I accept the terms"  // re-populate text for the view
    };

    return View(model);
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
