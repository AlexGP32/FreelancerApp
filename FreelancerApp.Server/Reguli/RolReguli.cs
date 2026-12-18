namespace FreelancerApp.Server.Reguli
{
    public static class RolReguli
    {
        public static string? TabelPentruRol(string? rol)
        {
            if (rol == "Client") return "\"CLIENT\"";
            if (rol == "Freelancer") return "\"FREELANCER\"";
            if (rol == "Expert_Legal") return "\"EXPERT_LEGAL\"";
            if (rol == "Admin") return "\"ADMIN\"";
            return null;
        }
    }
}