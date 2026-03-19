using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RotaFilho.Entity;
using RotaFilho.Services;
using System.Diagnostics;
using System.Security.Claims;

namespace RotaFilho.Controllers
{

    [Route("home")]
    [Authorize] // Permite acesso anônimo a esta ação
    public class HomeController : Controller
    {
        private readonly FilhoService filhoService;

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, FilhoService filhoService)
        {
            _logger = logger;
            this.filhoService = filhoService;
        }


        [HttpGet("inicio")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var filhos = await filhoService
                .GetFilhosByResponsavelId(int.Parse(userId));

            return View(filhos);
        }


    }
}
