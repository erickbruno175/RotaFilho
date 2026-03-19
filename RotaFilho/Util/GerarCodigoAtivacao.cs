namespace RotaFilho.Util
{
    public class GerarCodigoAtivacao
    {
        private static Random random = new Random();


        public static string GerarCodigo()
        {
           int codigo = random.Next(100000, 999999); // Gera um número aleatório de 6 dígitos
            return codigo.ToString(); // resulta em um código de ativação de 6 dígitos
        }
    }
}
