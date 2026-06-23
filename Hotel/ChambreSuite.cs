namespace GestionHotel;

public class ChambreSuite : Chambre
{
    private string services;

    public ChambreSuite(int numero, double prixParNuit, string services) : base(numero, prixParNuit, 4)
    {
        this.services = services;
    }

    // 20% pour les services
    public override double CalculerPrix(int jours)
    {
        if (jours <= 0)
            throw new ArgumentException("Le nombre de jours doit être positif.", nameof(jours));
        return GetPrixParNuit() * jours * 1.20;
    }

    public string GetService() => services;
}
