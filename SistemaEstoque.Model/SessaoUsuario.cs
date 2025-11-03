using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstoque.Model
{
    internal class SessaoUsuario
    {
    }
}

public static class SessaoUsuario
{
    public static int Id { get; private set; }
    public static string Login { get; private set; }
    public static bool IsAdmin { get; private set; }

    public static void IniciarSessao(int id, string nome, bool isAdmin)
    {
        Id = id;
        Login = Login;
        IsAdmin = isAdmin;
    }

    public static void EncerrarSessao()
    {
        Id = 0;
        Login = null;
        IsAdmin = false;
    }
}