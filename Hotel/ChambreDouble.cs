namespace GestionHotel;

public class ChambreDouble : Chambre
{
    public ChambreDouble(int numero, double prixParNuit) : base(numero, prixParNuit, 2) { }

    // Réduction de 10% pour les séjours de plus de 3 nuits
    public override double CalculerPrix(int jours)
    {
        if (jours <= 0)
            throw new ArgumentException("Le nombre de jours doit être positif.", nameof(jours));
        double prix = GetPrixParNuit() * jours;
        if (jours > 3) prix *= 0.90;
        return prix;
    }
}
