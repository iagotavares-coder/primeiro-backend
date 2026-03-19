namespace LogisticaAPI.Models
{

    public abstract class Veiculo
    {
        public string? Identificador { get; set; }
        public double CapacidadeCarga { get; set; }

        public abstract string RealizarEntrega();
    }

    public class Drone : Veiculo
    {
        public double AltitudeMaxima { get; set; }
        public override string RealizarEntrega() => 
            $"[AÉREO] Drone {Identificador} voando a {AltitudeMaxima}m para entrega!";
    }

    public class VanEletrica : Veiculo
    {
        public int AutonomiaBateria { get; set; }
        public override string RealizarEntrega() => 
            $"[TERRESTRE] Van {Identificador} em rota (Bateria: {AutonomiaBateria}km)!";
    }
}