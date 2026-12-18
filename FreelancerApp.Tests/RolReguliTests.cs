using FreelancerApp.Server.Reguli;
using Xunit;

namespace FreelancerApp.Tests
{
    public class RolReguliTests
    {
        [Theory]
        [InlineData("Client", "\"CLIENT\"")]
        [InlineData("Freelancer", "\"FREELANCER\"")]
        [InlineData("Expert_Legal", "\"EXPERT_LEGAL\"")]
        [InlineData("Admin", "\"ADMIN\"")]
        public void TabelPentruRol_RolCunoscut_ReturneazaTabelul(string rol, string tabelAsteptat)
        {
            Assert.Equal(tabelAsteptat, RolReguli.TabelPentruRol(rol));
        }

        [Theory]
        [InlineData("client")]
        [InlineData("SuperAdmin")]
        [InlineData("")]
        [InlineData(null)]
        public void TabelPentruRol_RolNecunoscut_ReturneazaNull(string? rol)
        {
            Assert.Null(RolReguli.TabelPentruRol(rol));
        }
    }
}