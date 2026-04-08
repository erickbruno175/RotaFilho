using Microsoft.EntityFrameworkCore;
using RotaFilho.ApiExeptions;
using RotaFilho.ApiRequest;
using RotaFilho.Data.DbContext;
using RotaFilho.DTO;
using RotaFilho.Entity;
using RotaFilho.Util;

namespace RotaFilho.Services
{
    public class FilhoService
    {
        private readonly DbContextRotaFilho _context;
        private readonly EmailService _emailService;
        public FilhoService(DbContextRotaFilho dbContextRotaFilho, EmailService emailService)
        {
            this._context = dbContextRotaFilho;
            this._emailService = _emailService;
        }


        public async Task<Filho> CreateFilho(Entity.Filho filho)
        {

            filho.CodigoAtivacao = UtilGenerate.GerarCodigo();

            _context.Filhos.Add(filho);
            await _context.SaveChangesAsync();


            return filho;
        }

        public async Task<Filho> UpdateFilho(Filho filho)
        {
            var existingFilho = await _context.Filhos.FindAsync(filho.Id);
            if (existingFilho == null)
            {
                throw new NotFoundException("Filho não encontrado");
            }

            existingFilho.CodigoAtivacao = UtilGenerate.GerarCodigo();

            existingFilho.Nome = filho.Nome;
            existingFilho.DataNascimento = filho.DataNascimento;
            existingFilho.Email = filho.Email;
            existingFilho.Foto = filho.Foto;

            await _context.SaveChangesAsync();
            return existingFilho;
        }

        public async Task<Filho> GetFilhoById(int id)
        {
            var filho = await _context.Filhos.FindAsync(id);
            if (filho == null)
            {
                throw new NotFoundException("Filho não encontrado");
            }
            return filho;
        }

        public async Task<List<Filho>> GetFilhosByResponsavelId(int responsavelId)
        {
            return await _context.Filhos
                      .Where(f => f.ResponsavelId == responsavelId)
                      .ToListAsync();

        }

        public async Task<bool> DeleteFilhoById(int id)
        {
            var filhoParaDelete = await this.GetFilhoById(id);

            if (filhoParaDelete == null)
            {
                throw new Exception("Filho Não Encontrado");
            }

            _context.Filhos.Remove(filhoParaDelete);

            await _context.SaveChangesAsync();

            return true;
        }



        public async Task<FilhoIdDTO?> GetByActivationCode(string activationCode)
        {
            var filho = await _context.Filhos
                 .FirstOrDefaultAsync(c => c.CodigoAtivacao == activationCode);
            if (filho == null)
                throw new  NotFoundException("Código de ativação não encontrado");
            return new FilhoIdDTO
            {
                IdFilho = filho.Id
            };
        }



        public async Task<DispositivoIdDTO> ActivateDevice(DispositivoRequest request)
        {
            var filhoDb = await _context.Filhos
                .FirstOrDefaultAsync(f => f.Id == request.FilhoId);

            if (filhoDb == null)
                throw new NotFoundException("Filho não encontrado");

            var dispositivo = await _context.Dispositivos
                .FirstOrDefaultAsync(d => d.FilhoId == request.FilhoId);

            if (dispositivo == null)
            {
                dispositivo = new Dispositivo
                {
                    NomeDispositivo = request.NomeDispositivo,
                    Modelo = request.Modelo,
                    FilhoId = request.FilhoId
                };

                _context.Dispositivos.Add(dispositivo);
            }
            else
            {
                dispositivo.NomeDispositivo = request.NomeDispositivo;
                dispositivo.Modelo = request.Modelo;
            }

            await _context.SaveChangesAsync();

            return new DispositivoIdDTO
            {
                IdDispositivo = dispositivo.Id,
            };
        }

        public async Task<DispositivoDetalheDTO> FindDevice(int idDevice)
        {
            var dispositivo = await _context.Dispositivos
                .Include(d => d.Filho)
                .FirstOrDefaultAsync(d => d.Id == idDevice);
           
                if (dispositivo == null)
                    throw new NotFoundException("Dispositivo não encontrado");

            return new DispositivoDetalheDTO
            {
                
                NomeDispositivo = dispositivo.NomeDispositivo,
                Modelo = dispositivo.Modelo,
                Ativo = dispositivo.Ativo,
                DataCadastro = dispositivo.DataCadastro,
                NomeFilho = dispositivo.Filho.Nome

            };

        }
    }
}
