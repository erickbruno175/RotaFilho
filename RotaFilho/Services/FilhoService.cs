using Microsoft.EntityFrameworkCore;
using RotaFilho.Data.DbContext;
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

            filho.CodigoAtivacao = GerarCodigoAtivacao.GerarCodigo();

            _context.Filhos.Add(filho);
            await _context.SaveChangesAsync();


            return filho;
        }


        public async Task<Filho> UpdateFilho(Filho filho)
        {
            var existingFilho = await _context.Filhos.FindAsync(filho.Id);
            if (existingFilho == null)
            {
                throw new Exception("Filho não encontrado");
            }
            existingFilho.Nome = filho.Nome;
            existingFilho.DataNascimento = filho.DataNascimento;
            existingFilho.Email = filho.Email;
            existingFilho.Foto = filho.Foto;
            _context.Filhos.Update(existingFilho);
            await _context.SaveChangesAsync();
            return existingFilho;


        }


        public async Task<List<Filho>> GetFilhosByResponsavelId(int responsavelId)
        {
            return await _context.Filhos
                      .Where(f => f.ResponsavelId == responsavelId)
                      .ToListAsync();

        }
    }
}
