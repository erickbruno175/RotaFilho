using Microsoft.EntityFrameworkCore;
using RotaFilho.ApiExeptions;
using RotaFilho.ApiRequest;
using RotaFilho.Data.DbContext;
using RotaFilho.Entity;

namespace RotaFilho.Services
{
    public class GeolocationService
    {
        private readonly DbContextRotaFilho _context;

        public GeolocationService(DbContextRotaFilho context)
        {
            _context = context;
        }


        public async Task SalvarLocalizacao(LocalizacaoAtualRequest request)
        {
            // busca o dispositivo para garantir que ele existe (opcional, mas recomendado)

            var dispositivo = await _context.Dispositivos
                .FirstOrDefaultAsync(d => d.Id == request.DispositivoId);

            if (dispositivo == null)
            {
                throw new NotFoundException("Dispositivo não encontrado");
            }

            // 🔍 Busca no banco (ex: pelo Id do dispositivo)
            var localizacaoExistente = await _context.LocalizacaoAtual
                .FirstOrDefaultAsync(x => x.DispositivoId == dispositivo.Id);

            if (localizacaoExistente == null)
            {
                // 🆕 NÃO EXISTE → CRIA
                var novaLocalizacao = new LocalizacaoAtual
                {
                    DispositivoId = request.DispositivoId,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                };

                _context.LocalizacaoAtual.Add(novaLocalizacao);
            }
            else
            {
                // 🔄 JÁ EXISTE → ATUALIZA
                localizacaoExistente.Latitude = request.Latitude;
                localizacaoExistente.Longitude = request.Longitude;
                localizacaoExistente.DataRegistro = DateTime.UtcNow;

                _context.LocalizacaoAtual.Update(localizacaoExistente);
            }

            // 💾 Salva no banco
            await _context.SaveChangesAsync();
        }
    }
}
