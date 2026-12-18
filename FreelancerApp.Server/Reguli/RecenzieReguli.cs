namespace FreelancerApp.Server.Reguli
{
    public static class RecenzieReguli
    {
        public static bool NotaEsteValida(int nota)
        {
            return nota >= 1 && nota <= 5;
        }

        public static bool TipAutorEsteValid(string? tipAutor)
        {
            return tipAutor == "Freelancer" || tipAutor == "Client";
        }
    }
}