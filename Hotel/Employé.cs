namespace GestionHotel;

public class Employé
{
    private string nom;
    private string poste;

    public Employé(string nom, string poste)
    {
        this.nom = nom;
        this.poste = poste;
    }

    public void GererReservation()
    {
        Console.WriteLine($"[{poste}] {nom} prend en charge la réservation.");
    }

    public string GetNom() => nom;
    public string GetPoste() => poste;

    public override string ToString() => $"{nom} - {poste}";
}
