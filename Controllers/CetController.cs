using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FundacionRamseyer.Models;
namespace FundacionRamseyer.Controllers;
public class CetController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}