using System.Security.Cryptography;
using System.Text;

namespace RotaFilho.Util
{
    public class UtilGenerate
    {
        private static Random random = new Random();


        public static string GerarCodigo()
        {
           int codigo = random.Next(100000, 999999); // Gera um número aleatório de 6 dígitos
            return codigo.ToString(); // resulta em um código de ativação de 6 dígitos
        }

        public static string GeraraSenhaTemporaria()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";

            var bytes = new byte[8];// 
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            var senha = new StringBuilder(8);

            foreach (var b in bytes)
            {
                senha.Append(chars[b % chars.Length]);
            }

            return senha.ToString();
        }
    }
}
