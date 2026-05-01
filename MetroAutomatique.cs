using System;

public class MetroAutomatique : Vehicule
{
    private bool modeAutonome; // toujours true

    public MetroAutomatique(int numero, int capacite, int puissance)
        : base(numero, capacite, puissance)
    {
        modeAutonome = true;
    }

    public override void Demarrer()
    {
        // Pas d'appel à GetMoteur().Demarrer() : mode autonome, pas de conducteur
        Console.WriteLine($"Metro {Numero} - activation du pilote automatique");
    }

    public override string GetTypeVehicule() { return "Metro Automatique"; }

    public void SignalerIncident(string description)
    {
        Console.WriteLine($"[INCIDENT Metro {Numero}] : {description}");
    }
}
