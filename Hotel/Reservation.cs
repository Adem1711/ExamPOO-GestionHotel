namespace GestionHotel;

public class Reservation
{
    private DateTime dateArrive;
    private DateTime dateDepart;
    private Client client;
    private Chambre chambre;
    private Facture? facture;

    public Reservation(Client client, Chambre chambre, DateTime dateArrive, DateTime dateDepart)
    {
        if (client == null)
            throw new ArgumentNullException(nameof(client), "Le client ne peut pas être null.");
        if (chambre == null)
            throw new ArgumentNullException(nameof(chambre), "La chambre ne peut pas être null.");
        if (dateDepart <= dateArrive)
            throw new ArgumentException("La date de départ doit être après la date d'arrivée.");

        this.client = client;
        this.chambre = chambre;
        this.dateArrive = dateArrive;
        this.dateDepart = dateDepart;
    }

    public int GetDureeJour() => (dateDepart - dateArrive).Days;

    public void Annuler()
    {
        facture = null;
    }

    public DateTime GetDateArrive() => dateArrive;
    public DateTime GetDateDepart() => dateDepart;
    public Client GetClient() => client;
    public Chambre GetChambre() => chambre;
    public Facture? GetFacture() => facture;
    public void SetFacture(Facture f) => facture = f;

    public override string ToString() =>
        $"Réservation: {client} | Chambre {chambre.GetNum()} | {dateArrive:dd/MM/yyyy} → {dateDepart:dd/MM/yyyy} ({GetDureeJour()} nuit(s))";
}
