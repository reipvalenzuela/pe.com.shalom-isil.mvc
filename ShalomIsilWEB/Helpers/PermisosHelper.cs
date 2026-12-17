using Microsoft.AspNetCore.Http;

namespace ShalomIsilWEB.Helpers
{
    public static class PermisosHelper
    {
        private const string SessionKeyPantallas = "pantallas_permitidas";

        public static void GuardarPantallasEnSesion(ISession session, IEnumerable<string> clavesPantalla)
        {
            var limpias = clavesPantalla
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase);

            session.SetString(SessionKeyPantallas, string.Join(",", limpias));
        }

        public static HashSet<string> ObtenerPantallas(ISession session)
        {
            var raw = session.GetString(SessionKeyPantallas);
            if (string.IsNullOrWhiteSpace(raw))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        public static bool TienePantalla(ISession session, string clavePantalla)
        {
            if (string.IsNullOrWhiteSpace(clavePantalla))
                return false;

            return ObtenerPantallas(session).Contains(clavePantalla.Trim());
        }
    }
}