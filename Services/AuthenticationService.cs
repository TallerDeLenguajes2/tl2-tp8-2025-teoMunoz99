public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthenticationService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public bool Login(string username, string password)
    {
        var context = _httpContextAccessor.HttpContext;

        // 1. Autenticación: Verifica si existe el usuario
        var user = _userRepository.GetUser(username, password);

        if (user != null)
        {
            //si el usuario es válido, guardo la sesión

            // Indico que está logueado
            context.Session.SetString("IsAuthenticated", "true");

            //guardo datos clave para la autorización y la interfaz
            context.Session.SetString("User", user.User);
            context.Session.SetString("UserNombre", user.Nombre);
            context.Session.SetString("Rol", user.Rol); // CLAVE: El nivel de acceso

            return true; // Éxito en la autenticación
        }

        // Si llegamos aquí, las credenciales son incorrectas
        return false;
    }

    public void Logout()
    {
        var context = _httpContextAccessor.HttpContext;
        context.Session.Clear(); // Esto borra "IsAuthenticated", "Rol", "User", etc.
    }

    public bool IsAuthenticated()
    {
        var context = _httpContextAccessor.HttpContext;
        //devuelvo null si la clave no existe
        var isAuthenticated = context.Session.GetString("IsAuthenticated");

        // Compruebo que no sea null Y que su valor sea "true"
        return isAuthenticated != null && isAuthenticated.Equals("true", StringComparison.OrdinalIgnoreCase);
    }

    public bool HasAccessLevel(string requiredAccessLevel)
    {
        var context = _httpContextAccessor.HttpContext;
        // Leo el rol guardado en la sesión
        var userRole = context.Session.GetString("Rol");

        // Compruebo que el usuario esté logueado (tenga un rol) Y que el rol coincida
        return userRole != null && userRole.Equals(requiredAccessLevel, StringComparison.OrdinalIgnoreCase);
    }
}