using System;

public class Ligne
{
    private int        numeroLigne;
    private Arret[]    arrets;
    private Vehicule[] vehicules;

    public Ligne(int numero, Arret[] arrets, Vehicule[] vehicules)
    {
        this.numeroLigne = numero;
        this.arrets      = arrets;
        this.vehicules   = vehicules;
    }

    // Démarrage polymorphique : ne connaît que Vehicule
    public void LancerService()
    {
        Console.WriteLine($"\n=== Lancement de la ligne {numeroLigne} ===");
        foreach (Vehicule v in vehicules)
            v.Demarrer();
    }

    // Chaque véhicule passe à chaque arrêt, 5 passagers tentent de monter
    public void SimulerTour()
    {
        Console.WriteLine($"\n=== Simulation du tour — ligne {numeroLigne} ===");
        foreach (Vehicule v in vehicules)
        {
            Console.WriteLine($"\n-- Véhicule n°{v.Numero} ({v.GetTypeVehicule()}) --");
            foreach (Arret a in arrets)
            {
                int montes = a.FaireMonter(5);
                Console.WriteLine($"   Arrêt '{a.Nom}' : {montes} passager(s) monté(s)" +
                                  $" | En attente : {a.GetPassagersEnAttente()}");
                v.AfficherEtat();
            }
        }
    }
}
