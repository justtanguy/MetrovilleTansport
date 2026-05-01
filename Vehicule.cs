using System;

public abstract class Vehicule
{
    private int    numero;
    private int    vitesse;
    private int    capaciteMax;
    private Moteur moteur;

    // Propriété Numero : lecture seule
    public int Numero => numero;

    // Propriété Vitesse : lecture publique, écriture privée avec validation
    public int Vitesse
    {
        get { return vitesse; }
        private set
        {
            if (value < 0 || value > 120)
                throw new ArgumentOutOfRangeException(nameof(value),
                    $"La vitesse {value} km/h est hors de [0 ; 120].");
            vitesse = value;
        }
    }

    public Vehicule(int numero, int capaciteMax, int puissanceMoteur)
    {
        this.numero      = numero;
        this.capaciteMax = capaciteMax;
        this.vitesse     = 0;
        this.moteur      = new Moteur(puissanceMoteur);
    }

    // Accesseur protégé pour que les sous-classes puissent démarrer le moteur
    protected Moteur GetMoteur() { return moteur; }

    public void Accelerer(int increment)
    {
        int cible = vitesse + increment;
        if (cible > 120) cible = 120;
        Vitesse = cible;
    }

    public void Freiner(int decrement)
    {
        int cible = vitesse - decrement;
        if (cible < 0) cible = 0;
        Vitesse = cible;
    }

    // Méthodes abstraites — implémentées dans chaque sous-classe
    public abstract void   Demarrer();
    public abstract string GetTypeVehicule();

    public void AfficherEtat()
    {
        string moteurEtat = moteur.EstAllume() ? "allumé" : "éteint";
        Console.WriteLine($"  [{GetTypeVehicule()}] n°{numero} | " +
                          $"{vitesse} km/h | Moteur : {moteurEtat}");
    }
}
