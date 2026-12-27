namespace GestionEtudiants.API.Models;
public class Etudiant
{
public int Id { get; set; }
public string Nom { get; set; } = "";
public string Prenom { get; set; } = "";
public string Email { get; set; } = "";
public string Filiere { get; set; } = "";
public int Age { get; set; }
}