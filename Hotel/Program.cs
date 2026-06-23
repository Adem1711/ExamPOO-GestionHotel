using GestionHotel;


var hotel = new Hotel("Grand Hôtel Charleroi");

IChambreFactory factorySimple = new ChambreSimpleFactory();
IChambreFactory factoryDouble = new ChambreDoubleFactory();
IChambreFactory factorySuite1 = new ChambreSuiteFactory("Piscine, Spa, Minibar");
IChambreFactory factorySuite2 = new ChambreSuiteFactory("Jacuzzi, Massage, SpaVip");

var chambre101 = (ChambreSimple) factorySimple.Creer(101, 80);          // Simple  - 80 €/nuit
var chambre102 = (ChambreDouble) factoryDouble.Creer(102, 120);         // Double  - 120 €/nuit  (-10% si >3 nuits)
var chambre103 = (ChambreDouble) factoryDouble.Creer(103, 110);         // Double  - 110 €/nuit
var chambre201 = (ChambreSuite)  factorySuite1.Creer(201, 250);         // Suite   - 250 €/nuit (+20% services)
var chambre202 = (ChambreSuite)  factorySuite2.Creer(202, 300);         // Suite   - 300 €/nuit (+20% services)

hotel.AjouterChambre(chambre101);
hotel.AjouterChambre(chambre102);
hotel.AjouterChambre(chambre103);
hotel.AjouterChambre(chambre201);
hotel.AjouterChambre(chambre202);


var employe1 = new Employé("Marie Dupont",  "Réceptionniste");
var employe2 = new Employé("Jean Martin",   "Directeur");
var employe3 = new Employé("Sophie Blanc",  "Femme de chambre");

hotel.AjouterEmploye(employe1);
hotel.AjouterEmploye(employe2);
hotel.AjouterEmploye(employe3);


var client1 = new Client("Durand",  "Alice");
var client2 = new Client("Lemaire", "Bob");
var client3 = new Client("Bernard", "Chloé");


hotel.AfficherToutesLesChambres();
hotel.AfficherEmployes();


Console.WriteLine("\n══════ RÉSERVATIONS ══════");

employe1.GererReservation();
var res1 = hotel.Reserver(client1, chambre102,
    new DateTime(2026, 6, 10),
    new DateTime(2026, 6, 15));   // 5 nuits → réduction 10%

employe1.GererReservation();
var res2 = hotel.Reserver(client2, chambre201,
    new DateTime(2026, 6, 12),
    new DateTime(2026, 6, 14));   // 2 nuits suite

employe2.GererReservation();
var res3 = hotel.Reserver(client3, chambre101,
    new DateTime(2026, 6, 20),
    new DateTime(2026, 6, 22));   // 2 nuits simple

// Tentative sur une chambre déjà occupée
Console.WriteLine("\n-- Tentative de réservation sur une chambre occupée --");
hotel.Reserver(client3, chambre102, new DateTime(2026, 6, 11), new DateTime(2026, 6, 13));

hotel.ChambreDispo();
hotel.AfficherReservations();

Console.WriteLine("\n══════ FACTURES ══════");

if (res1 != null)
{
    var facture1 = hotel.GenererFacture(res1);
    facture1?.Afficher();
    Console.WriteLine($"  Prix de base 5 nuits × 120€ = 600€  |  Avec réduction -10% = {facture1?.GetMontant():F2}€");
}

if (res2 != null)
{
    var facture2 = hotel.GenererFacture(res2);
    facture2?.Afficher();
    Console.WriteLine($"  Prix suite 2 nuits × 250€ × 1.20 = {facture2?.GetMontant():F2}€");
}

Console.WriteLine("\n══════ ANNULATION ══════");
if (res3 != null)
    hotel.AnnulerReservation(res3);

hotel.ChambreDispo();
hotel.AfficherReservations();

Console.WriteLine($"\n-- Détails Suite 201 --");
Console.WriteLine($"  Services   : {chambre201.GetService()}");
Console.WriteLine($"  Capacité   : {chambre201.GetCapacité()} personnes");
Console.WriteLine($"  Prix 3 nuits: {chambre201.CalculerPrix(3):F2}€");

// ══════════════════════════════════════════════
//  Test DES EXCEPTIONS
// ══════════════════════════════════════════════
Console.WriteLine("\n══════ TEST DES EXCEPTIONS ══════");


Console.WriteLine("\n-- Date de départ invalide --");
hotel.Reserver(client1, chambre103,
    new DateTime(2026, 7, 10),
    new DateTime(2026, 7, 5));  // depart < arrivee


Console.WriteLine("\n-- Prix de chambre invalide --");
try
{
    var chambreInvalide = new ChambreSimple(999, -50);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erreur création chambre : {ex.Message}");
}

Console.WriteLine("\n-- Calcul prix avec 0 jour --");
try
{
    double prix = chambre103.CalculerPrix(0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erreur calcul prix : {ex.Message}");
}

Console.WriteLine("\n-- Facture non générée --");
try
{
    var factureVide = new Facture(res1!);
    factureVide.Afficher();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Erreur facture : {ex.Message}");
}
