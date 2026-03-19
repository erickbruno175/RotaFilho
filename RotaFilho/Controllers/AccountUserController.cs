using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RotaFilho.Entity;
using RotaFilho.Services;

namespace RotaFilho.Controllers
{

    [Route("user")]
    public class AccountUserController : Controller
    {
        private readonly UserService _userService;
        public AccountUserController(UserService userService)
        {
            this._userService = userService;
        }

        [HttpGet("new-user")]
        [AllowAnonymous] // Permite acesso anônimo a esta ação
        public IActionResult Account()
        {
            return View();
        }

        [HttpPost("create-user")]
        [AllowAnonymous] // Permite acesso anônimo a esta ação
        public IActionResult Account(Usuario usuario)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Por favor, preencha todos os campos corretamente.";
                return View();
            }
            try
            {
                _userService.CreateUser(usuario).Wait();
                ViewBag.SuccessMessage = "Conta criada com sucesso!";
                return View("Account" , new Usuario());
            }
            catch (Exception ex)
            {
                // Log do erro (ex) pode ser adicionado aqui
               ViewBag.ErrorMessage =  "Ocorreu um erro ao criar a conta. Por favor, tente novamente." + ex.Message;
                return View();
        }
    }
}}
