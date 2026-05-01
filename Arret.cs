using System;

public class Arret
{
    private string nom;
    private int    passagersEnAttente;

    // Propriété automatique en lecture seule
    public string Nom => nom;

    public Arret(string nom)
    {
        this.nom               = nom;
        this.passagersEnAttente = 0;
    }

    public void AjouterPassagers(int nb)
    {
        if (nb < 0)
            throw new ArgumentException(
                $"Impossible d'ajouter un nombre négatif de passagers ({nb}).");
        passagersEnAttente += nb;
    }

    // Retourne le nombre effectivement monté
    public int FaireMonter(int nb)
    {
        int montes = Math.Min(nb, passagersEnAttente);
        passagersEnAttente -= montes;
        return montes;
    }

    public int GetPassagersEnAttente() { return passagersEnAttente; }
}
