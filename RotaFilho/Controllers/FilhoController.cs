using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RotaFilho.Entity;
using RotaFilho.Services;
using System.Security.Claims;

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

        // =========================
        // CREATE (GET)
        // =========================
        [HttpGet("new-filho")]
        public IActionResult Create()
        {
            return View("CreateFilho", new Filho());
        }

        // =========================
        // EDIT (GET)
        // =========================
        [HttpGet("edit-filho/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var filho = await _filhoService.GetFilhoById(id);
            if (filho == null)
                return NotFound();

            return View("CreateFilho", filho); // reutiliza a mesma view
        }

        // =========================
        // SAVE (CREATE + UPDATE)
        // =========================
        [HttpPost("save-filho")]
        public async Task<IActionResult> Save(Filho filho)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!ModelState.IsValid)
                return View("CreateFilho", filho);

            try
            {
                filho.ResponsavelId = int.Parse(userId);

                // 📸 Trata imagem (reutilizável)
                filho.Foto = await ProcessarFoto(filho);

                if (filho.Id == 0)
                {
                    var novo = await _filhoService.CreateFilho(filho);

                    _ = Task.Run(() =>
                        _emailService.EnviarCodigoAsync(novo.Email, novo.CodigoAtivacao));

                    ViewBag.SuccessMessage = "🎉 Cadastro realizado com sucesso! O código de ativação foi enviado para o e-mail informado. Verifique sua caixa de entrada ou pasta de spam."; return View("CreateFilho", novo);
                }
                else
                {
                    var existente = await _filhoService.GetFilhoById(filho.Id);
                    bool emailAlterado = existente.Email != filho.Email;

                    // mantém foto antiga se não enviar nova
                    if (filho.Foto == null)
                        filho.Foto = existente.Foto;




                    var atualizado = await _filhoService.UpdateFilho(filho);

                    if (emailAlterado)
                    {
                        _ = Task.Run(async () => await _emailService.EnviarCodigoAsync(atualizado.Email, atualizado.CodigoAtivacao));
                    }

                    ViewBag.SuccessMessage = "✅ Filho atualizado com sucesso! 📩 O e-mail foi alterado e um novo código de ativação foi enviado. Verifique a caixa de entrada ou spam.";
                    return View("CreateFilho", atualizado);
                }
            }
            catch (DbUpdateException err)
            {
                ViewBag.ErrorMessage = "Email ⚠️ Este email já está cadastrado." + err.Message;
                return View("CreateFilho", filho);

            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Erro: " + ex.Message;
                return View("CreateFilho", filho);
            }


        }

        // =========================
        // LISTA
        // =========================
        [HttpGet("lista-filhos")]
        public async Task<IActionResult> Lista()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var filhos = await _filhoService.GetFilhosByResponsavelId(int.Parse(userId));
            return View("ListaFilhos", filhos);
        }

        // =========================
        // DELETE
        // =========================
        [HttpPost("delete-filho/{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                bool deletou = await _filhoService.DeleteFilhoById(id);

                if (!deletou)
                {
                    return NotFound(new
                    {
                        sucesso = false,
                        mensagem = "Filho não encontrado"
                    });
                }

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Filho deletado com sucesso"
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    sucesso = false,
                    mensagem = "Falha e deletar esse registro"
                });
            }
        }

        // =========================
        // MÉTODO AUXILIAR (FOTO)
        // =========================
        private async Task<string?> ProcessarFoto(Filho filho)
        {
            if (filho.FotoUpload == null || filho.FotoUpload.Length == 0)
                return null;

            using var memoryStream = new MemoryStream();
            await filho.FotoUpload.CopyToAsync(memoryStream);

            var base64 = Convert.ToBase64String(memoryStream.ToArray());
            return $"data:{filho.FotoUpload.ContentType};base64,{base64}";
        }
    }
}