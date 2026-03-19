using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RotaFilho.Entity;
using RotaFilho.Services;
using System.Buffers.Text;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RotaFilho.Controllers
{
    [Route("filho")]
    [Authorize]
    public class FilhoController : Controller
    {
        private readonly FilhoService _filhoService;
        private readonly EmailService _emailService;

        public FilhoController(FilhoService filhoService, EmailService emailService)
        {
            _filhoService = filhoService;
            _emailService = emailService;
        }

        // GET: /filho/new-filho
        [HttpGet("new-filho")]
        public IActionResult CreateFilho()
        {
            return View(new Filho()); // inicializa o model vazio
        }

        // POST: /filho/create-filho
        [HttpPost("create-filho")]
        public async Task<IActionResult> CreateFilho(Filho filho)
        {

            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                filho.ResponsavelId = int.Parse(userId);
                if (filho.FotoUpload != null && filho.FotoUpload.Length > 0)
                {
                    using var memoryStream = new MemoryStream();
                    await filho.FotoUpload.CopyToAsync(memoryStream);
                    string  fotoBase64 = Convert.ToBase64String(memoryStream.ToArray());

                    filho.Foto = $"data:{filho.FotoUpload.ContentType};base64,{fotoBase64}";


                }
                // Cria filho de forma assíncrona
                var newFilho = await _filhoService.CreateFilho(filho);

                // Enviar e-mail de ativação
                _ = Task.Run(() => _emailService.EnviarCodigoAsync(newFilho.Email, newFilho.CodigoAtivacao));

                ViewBag.SuccessMessage = "🎉 Cadastro realizado com sucesso! Código de ativação enviado por e-mail. Verifique sua caixa de spam.";
                return View(new Filho()); // retorna formulário limpo
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ocorreu um erro ao criar o filho. Por favor, tente novamente: " + ex.Message;
                return View(filho); // mantém os dados preenchidos
            }
        }

        // GET: /filho/lista-filhos
        [HttpGet("lista-filhos")]
        public async Task<IActionResult> ListaFilhos()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var filhos = await _filhoService.GetFilhosByResponsavelId(int.Parse(userId));
            return View(filhos);
        }
    }
}