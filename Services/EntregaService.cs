using LogisticaAPI.Models;

namespace LogisticaAPI.Services
{
    public class ServicoEntrega
    {

        private readonly List<Veiculo> _frota = new();

        public void AdicionarVeiculo(Veiculo veiculo) => _frota.Add(veiculo);

        public List<string> ProcessarEntregasDoDia()
        {
            var registros = new List<string>();

            foreach (var v in _frota)
            {
                registros.Add(v.RealizarEntrega());
            }

            return registros;
        }
    }
}