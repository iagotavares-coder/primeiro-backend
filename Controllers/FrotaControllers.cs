using Microsoft.AspNetCore.Mvc;
using LogisticaAPI.Models;
using LogisticaAPI.Services;

namespace LogisticaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FrotaController : ControllerBase
    {
        private readonly ServicoEntrega _servico;

        public FrotaController(ServicoEntrega servico)
        {
            _servico = servico;
        }

        [HttpPost("preparar-frota")]
        public IActionResult IniciarFrota()
        {

            var meuDrone = new Drone { Identificador = "DRONE-01", AltitudeMaxima = 120 };
            var minhaVan = new VanEletrica { Identificador = "VAN-E-10", AutonomiaBateria = 350 };

            _servico.AdicionarVeiculo(meuDrone);
            _servico.AdicionarVeiculo(minhaVan);

            return Ok("Objetos Drone e Van criados e adicionados à frota!");
        }

        [HttpGet("executar-entregas")]
        public IActionResult GetEntregas()
        {
            var resultados = _servico.ProcessarEntregasDoDia();
            return Ok(resultados);
        }
    }
}