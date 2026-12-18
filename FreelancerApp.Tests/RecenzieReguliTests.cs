using FreelancerApp.Server.Reguli;
using Xunit;

namespace FreelancerApp.Tests
{
    public class RecenzieReguliTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(5)]
        public void NotaEsteValida_NotaInInterval_ReturneazaTrue(int nota)
        {
            Assert.True(RecenzieReguli.NotaEsteValida(nota));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(-1)]
        public void NotaEsteValida_NotaInAfaraIntervalului_ReturneazaFalse(int nota)
        {
            Assert.False(RecenzieReguli.NotaEsteValida(nota));
        }

        [Theory]
        [InlineData("Freelancer")]
        [InlineData("Client")]
        public void TipAutorEsteValid_TipCunoscut_ReturneazaTrue(string tipAutor)
        {
            Assert.True(RecenzieReguli.TipAutorEsteValid(tipAutor));
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("freelancer")]
        [InlineData("")]
        [InlineData(null)]
        public void TipAutorEsteValid_TipNecunoscut_ReturneazaFalse(string? tipAutor)
        {
            Assert.False(RecenzieReguli.TipAutorEsteValid(tipAutor));
        }
    }
}