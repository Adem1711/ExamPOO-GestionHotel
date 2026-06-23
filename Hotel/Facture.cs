namespace GestionHotel;

public class Facture
{
    private double montantTotal;
    private Reservation reservation;

    public Facture(Reservation reservation)
    {
        this.reservation = reservation;
    }

    public void Generer()
    {
        montantTotal = reservation.GetChambre().CalculerPrix(reservation.GetDureeJour());
    }

    public void Afficher()
    {
        if (montantTotal == 0)
            throw new InvalidOperationException("La facture n'a pas encore été générée. Appelez Generer() d'abord.");

        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║            FACTURE               ║");
        Console.WriteLine("╠══════════════════════════════════╣");
        Console.WriteLine($"║ Client  : {reservation.GetClient(),-23}║");
        Console.WriteLine($"║ Chambre : {reservation.GetChambre().GetNum(),-23}║");
        Console.WriteLine($"║ Arrivée : {reservation.GetDateArrive():dd/MM/yyyy}               ║");
        Console.WriteLine($"║ Départ  : {reservation.GetDateDepart():dd/MM/yyyy}               ║");
        Console.WriteLine($"║ Durée   : {reservation.GetDureeJour()} nuit(s)                  ║");
        Console.WriteLine("╠══════════════════════════════════╣");
        Console.WriteLine($"║ TOTAL   : {montantTotal,8:F2} €              ║");
        Console.WriteLine("╚══════════════════════════════════╝");
    }

    public double GetMontant() => montantTotal;
}
