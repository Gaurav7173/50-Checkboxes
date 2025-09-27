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

    // public IActionResult Index()
    // {
    //     var model = new ViewModel
    //     {
    //         AcceptTerms = false,
    //         Text="I accept the terms"

    //     };
    //     return View(model);
    // }

     public IActionResult Index()
    {
        var model = new ViewModel
        {
            checkBoxes = new List<CheckBoxOption>
            {
                new CheckBoxOption()
                {
                    IsChecked=true,
                    Text="cricket",
                    Value="cricket"
                },
                new CheckBoxOption()
                {
                    IsChecked=false,
                    Text="football",
                    Value="football"
                },
                new CheckBoxOption()
                {
                    IsChecked=false,
                    Text="hockey",
                    Value="hockey"
                }
                
            }

        };
        return View(model);
    }


   [HttpPost]
public IActionResult Index(ViewModel data)
{
    // 'sports' will contain the values of selected checkboxes
    var selected = data.sports ?? new List<string>();

    // Rebuild the model to redisplay checkboxes and preserve checked state
    var allOptions = new List<CheckBoxOption>
    {
        new CheckBoxOption { Text = "cricket", Value = "cricket", IsChecked = selected.Contains("cricket") },
        new CheckBoxOption { Text = "football", Value = "football", IsChecked = selected.Contains("football") },
        new CheckBoxOption { Text = "hockey", Value = "hockey", IsChecked = selected.Contains("hockey") }
    };

    var model = new ViewModel
    {
        checkBoxes = allOptions,
        sports = selected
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
