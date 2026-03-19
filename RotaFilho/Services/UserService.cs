using Microsoft.EntityFrameworkCore;
using RotaFilho.Data.DbContext;
using RotaFilho.DTO;
using RotaFilho.Entity;

namespace RotaFilho.Services
{
    public class UserService
    {
        private readonly DbContextRotaFilho _dbContextRotaFilho;
        public UserService(DbContextRotaFilho dbContextRotaFilho)
        {
            this._dbContextRotaFilho = dbContextRotaFilho;

        }


        public async Task CreateUser(Usuario usuario)
        {


            await _dbContextRotaFilho.Usuarios.AddAsync(usuario);
            await _dbContextRotaFilho.SaveChangesAsync();


        }

        public async Task<Usuario> GetUserByEmail(string email)
        {

            return await _dbContextRotaFilho.Usuarios.FirstOrDefaultAsync(u => u.Email == email);



        }

        public async Task<Usuario> GetUserById(int id)
        {

            return await _dbContextRotaFilho.Usuarios.FindAsync(id);
        }

        public async Task UpdateUser(Usuario usuario)
        {

            _dbContextRotaFilho.Usuarios.Update(usuario);
            await _dbContextRotaFilho.SaveChangesAsync();


        }


        public Usuario Autentication(LoginDTO loginDTO)
        {
            var usuario = _dbContextRotaFilho.Usuarios.FirstOrDefault(u => u.Email == loginDTO.Email);

            if (usuario == null)
            {
                return null; // usuário não encontrado
            } return usuario;
        }

    }
}