namespace GestionHotel;

public class Hotel
{
    private string nom;
    private List<Chambre> chambres = new();
    private List<Employé> employes = new();
    private List<Reservation> reservations = new();

    public Hotel(string nom)
    {
        this.nom = nom;
    }

    public void AjouterChambre(Chambre c) => chambres.Add(c);
    public void AjouterEmploye(Employé e) => employes.Add(e);

    public Reservation? Reserver(Client client, Chambre chambre, DateTime arrivee, DateTime depart)
    {
        try
        {
            if (!chambre.EstDisponible())
            {
                Console.WriteLine($"La chambre {chambre.GetNum()} n'est pas disponible.");
                return null;
            }
            var res = new Reservation(client, chambre, arrivee, depart);
            chambre.Reserver();
            reservations.Add(res);
            Console.WriteLine($"Réservation confirmée : {res}");
            return res;
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Erreur réservation - paramètre manquant : {ex.ParamName}");
            return null;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erreur réservation - {ex.Message}");
            return null;
        }
    }

    public void AnnulerReservation(Reservation reservation)
    {
        if (reservation == null)
            throw new ArgumentNullException(nameof(reservation), "La réservation ne peut pas être null.");
        if (!reservations.Contains(reservation))
            throw new InvalidOperationException("Cette réservation n'existe pas dans l'hôtel.");

        reservation.GetChambre().Liberer();
        reservation.Annuler();
        reservations.Remove(reservation);
        Console.WriteLine($"Réservation annulée pour {reservation.GetClient()} (chambre {reservation.GetChambre().GetNum()}).");
    }

    public void ChambreDispo()
    {
        var dispos = chambres.FindAll(c => c.EstDisponible());
        Console.WriteLine($"\n--- Chambres disponibles à {nom} ({dispos.Count}/{chambres.Count}) ---");
        if (dispos.Count == 0)
            Console.WriteLine("  Aucune chambre disponible.");
        else
            foreach (var c in dispos) Console.WriteLine($"  {c}");
    }

    public Facture? GenererFacture(Reservation reservation)
    {
        if (!reservations.Contains(reservation))
        {
            Console.WriteLine("Réservation introuvable.");
            return null;
        }
        var facture = new Facture(reservation);
        facture.Generer();
        reservation.SetFacture(facture);
        return facture;
    }

    public void AfficherToutesLesChambres()
    {
        Console.WriteLine($"\n=== Chambres de l'hôtel {nom} ===");
        foreach (var c in chambres) Console.WriteLine($"  {c}");
    }

    public void AfficherEmployes()
    {
        Console.WriteLine($"\n=== Personnel de {nom} ===");
        foreach (var e in employes) Console.WriteLine($"  {e}");
    }

    public void AfficherReservations()
    {
        Console.WriteLine($"\n=== Réservations en cours ({reservations.Count}) ===");
        if (reservations.Count == 0)
            Console.WriteLine("  Aucune réservation.");
        else
            foreach (var r in reservations) Console.WriteLine($"  {r}");
    }
}
