namespace GestionHotel;

public abstract class Chambre : IFacturable
{
    private int numero;
    private double prixParNuit;
    private bool disponible;
    private int capacite;

    public Chambre(int numero, double prixParNuit, int capacite)
    {
        if (numero <= 0)
            throw new ArgumentException("Le numéro de chambre doit être positif.", nameof(numero));
        if (prixParNuit <= 0)
            throw new ArgumentException("Le prix par nuit doit être positif.", nameof(prixParNuit));

        this.numero = numero;
        this.prixParNuit = prixParNuit;
        this.disponible = true;
        this.capacite = capacite;
    }

    protected double GetPrixParNuit() => prixParNuit;

    public bool EstDisponible() => disponible;

    public void Reserver() => disponible = false;

    public void Liberer() => disponible = true;

    public virtual double CalculerPrix(int jours)
    {
        if (jours <= 0)
            throw new ArgumentException("Le nombre de jours doit être positif.", nameof(jours));
        return prixParNuit * jours;
    }

    public int GetNum() => numero;

    public int GetCapacité() => capacite;

    public override string ToString() =>
        $"Chambre {numero,3} [{GetType().Name,-13}] - {prixParNuit,7:F0}€/nuit - Capacité: {capacite} - {(disponible ? "Disponible" : "Occupée")}";
}
