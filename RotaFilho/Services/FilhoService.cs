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

            filho.CodigoAtivacao = UtilGenerate.GerarCodigo();

            _context.Filhos.Add(filho);
            await _context.SaveChangesAsync();


            return filho;
        }

        public async Task<Filho> UpdateFilho(Filho filho )
        {
            var existingFilho = await _context.Filhos.FindAsync(filho.Id);
            if (existingFilho == null)
            {
                throw new Exception("Filho não encontrado");
            }

            existingFilho.CodigoAtivacao =  UtilGenerate.GerarCodigo();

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
                throw new Exception("Filho não encontrado");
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
    }
}
