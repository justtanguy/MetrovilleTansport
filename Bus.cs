using System;

public class Bus : Vehicule, ILocalisable
{
    private bool   estEnZonePayante;
    private double latitude;
    private double longitude;

    // Implémentation de ILocalisable
    public double Latitude  => latitude;
    public double Longitude => longitude;

    public void ActualiserPosition(double lat, double lon)
    {
        latitude  = lat;
        longitude = lon;
    }

    public Bus(int numero, int capacite, int puissance, bool zonePayante)
        : base(numero, capacite, puissance)
    {
        estEnZonePayante = zonePayante;
    }

    public override void Demarrer()
    {
        GetMoteur().Demarrer();
        string zone = estEnZonePayante ? "payante" : "gratuite";
        Console.WriteLine($"Bus {Numero} prêt - zone {zone}");
    }

    public override string GetTypeVehicule() { return "Bus"; }
}
