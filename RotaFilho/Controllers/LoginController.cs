using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RotaFilho.DTO;
using RotaFilho.Entity;
using RotaFilho.Services;
using RotaFilho.Util;
using System.Security.Claims;

namespace RotaFilho.Controllers
{
    [Route("acesso")]
    public class LoginController : Controller
    {

        private readonly Services.UserService _userService;
        private readonly EmailService _emailService;

        public LoginController(Services.UserService userService, EmailService emailServices)
        {
            this._userService = userService;
            this._emailService = emailServices;
        }

        [HttpGet("")]
        [AllowAnonymous]
        public IActionResult LiberarAcesso()
        {
            return View();
        }



        [HttpPost("autenticar")]
        [AllowAnonymous]
        public async Task<IActionResult> LiberarAcesso(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Por favor, preencha todos os campos corretamente.";
                return View();
            }

            try
            {
                var usuario = await _userService.Autentication(loginDTO);
                if (usuario == null)
                {
                    ViewBag.ErrorMessage = "Email ou senha inválidos.";
                    return View();
                }

                var claims = new List<System.Security.Claims.Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), // Armazena o ID do usuário como um claim
                    new Claim(ClaimTypes.Name, usuario.Nome), // Armazena o nome do usuário como um claim
                    new Claim(ClaimTypes.Email, usuario.Email), // Armazena o email do usuário como um claim
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme); // Cria uma identidade com os claims e o esquema de autenticação
                var principal = new ClaimsPrincipal(identity); // Cria um principal com a identidade
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal); // Realiza o login do usuário usando cookies
                return RedirectToAction("Index", "Home"); // Redireciona para a página inicial após o login

            }
            catch (Exception ex)
            {
                // Log do erro (ex) pode ser adicionado aqui
                ViewBag.ErrorMessage = "Ocorreu um erro ao autenticar. Por favor, tente novamente." + ex.Message;
                return View();
            }
            return View();
        }

        [HttpGet("logout")]
        [Authorize] // Garante que apenas usuários autenticados possam acessar esta ação
        public async Task<IActionResult> Sair()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); // Realiza o logout do usuário
            return Redirect("/acesso"); // Redireciona para a página de login após o logout
        }

        [HttpPost("recuperar-senha")]
        [AllowAnonymous]
        public async Task<JsonResult> RecuperarSenha([FromBody] EmailRequestDTO emailRequestDTO)
        {

            try
            {
                var emailExiste = await _userService.GetUserByEmail(emailRequestDTO.Email);

                if (emailExiste == null)
                {
                    return Json(new { sucesso = false, mensagem = "E-mail  não encontrado." });

                }
                string senhaTemporaria = UtilGenerate.GeraraSenhaTemporaria(); // senha gerada de forma randomica
                emailExiste.Senha = senhaTemporaria;
                var senhaAtualizadaUser =await _userService.UpdateUser(emailExiste);

                _ = Task.Run(() => _emailService.EnviarSenhaTemporariaAsync(emailExiste.Email, senhaAtualizadaUser.Senha));

                return Json(new
                {

                    sucesso = true,
                    mensagem = "Sua senha foi definida com sucesso! Verifique seu e-mail 📧."
                });
            }
            catch (Exception ex)
            {

                return Json(new
                {

                    sucesso = false,
                    mensagem = "Erro" + ex.Message
                });
            }
        }
    }
}