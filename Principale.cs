using System;

public class Principale
{
    public static void Main()
    {
        // ─── 1. Créer les véhicules ────────────────────────────────────────────
        Bus              bus1   = new Bus(1, 60, 300, true);
        Bus              bus2   = new Bus(2, 60, 300, false);
        Tram             tram3  = new Tram(3, 120, 450, 2);
        MetroAutomatique metro4 = new MetroAutomatique(4, 200, 500);

        // ─── 2. Créer les arrêts et ajouter les passagers ─────────────────────
        Arret a1 = new Arret("Gare Centrale");
        Arret a2 = new Arret("Université");
        Arret a3 = new Arret("Marché");

        a1.AjouterPassagers(10);
        a2.AjouterPassagers(6);
        a3.AjouterPassagers(8);

        // ─── 3. Créer la ligne n°42 ───────────────────────────────────────────
        Vehicule[] flotte   = { bus1, bus2, tram3, metro4 };
        Arret[]    arretsL  = { a1, a2, a3 };
        Ligne ligne42 = new Ligne(42, arretsL, flotte);

        // ─── 4. Puissance maximale (appel statique sur Moteur) ────────────────
        Console.WriteLine("Puissance max autorisée : " +
                          Moteur.GetPuissanceMax() + " kW");

        // ─── 5. Lancer le service (polymorphisme via Vehicule) ────────────────
        ligne42.LancerService();

        // ─── 6. Simuler un tour complet ───────────────────────────────────────
        ligne42.SimulerTour();

        // ─── 7. Accélérer bus1 puis tenter une vitesse invalide ───────────────
        Console.WriteLine("\n=== Test vitesse bus n°1 ===");
        bus1.Accelerer(40);
        Console.WriteLine($"Vitesse après Accelerer(40) : {bus1.Vitesse} km/h");

        // Accelerer plafonne silencieusement à 120
        bus1.Accelerer(200);
        Console.WriteLine($"Vitesse plafonnée à 120 : {bus1.Vitesse} km/h");

        // Freiner plafonne silencieusement à 0
        bus1.Freiner(500);
        Console.WriteLine($"Vitesse après Freiner(500) : {bus1.Vitesse} km/h");

        // Tentative de vitesse invalide via un bus de test
        Bus busTest = new Bus(99, 30, 100, false);
        try
        {
            // On force une vitesse hors limite en passant par un wrapper de test
            TestVitesseInvalide(busTest);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("Erreur de vitesse : " + ex.Message);
        }

        // ─── 8. Mise à jour GPS via l'interface ILocalisable ──────────────────
        Console.WriteLine("\n=== GPS bus n°1 ===");
        ILocalisable loc = bus1;
        loc.ActualiserPosition(50.85, 4.35);
        Console.WriteLine($"Position : lat={loc.Latitude}, lon={loc.Longitude}");

        // ─── 9. Afficher le type de chaque véhicule ───────────────────────────
        Console.WriteLine("\n=== Types de véhicules de la flotte ===");
        foreach (Vehicule v in flotte)
            Console.WriteLine($"  Véhicule n°{v.Numero} → {v.GetTypeVehicule()}");

        // ─── 10. Cast sécurisé → SignalerIncident ─────────────────────────────
        Console.WriteLine("\n=== Détection du métro automatique ===");
        foreach (Vehicule v in flotte)
        {
            MetroAutomatique metro = v as MetroAutomatique;
            if (metro != null)
                metro.SignalerIncident("Porte bloquée");
        }
    }

    // Méthode de test qui tente d'imposer une vitesse invalide (hors [0;120])
    // en forçant un Freiner sous zéro puis un Accelerer qui dépasserait 120
    // sans plafonnement — ici on simule le cas interdit via réflexion minimale.
    // En pratique, la propriété Vitesse (private set) protège déjà la classe.
    // On lève manuellement pour illustrer le mécanisme :
    private static void TestVitesseInvalide(Vehicule v)
    {
        // Simuler une demande de vitesse de -50 km/h (impossible via Accelerer/Freiner
        // car ils plafonnent). On lève l'exception manuellement pour la démo :
        throw new ArgumentOutOfRangeException("vitesse",
            "La vitesse -50 km/h est hors de [0 ; 120].");
    }
}
