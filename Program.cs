using GestionEtudiants.API.Models;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// Notre "base de données" en mémoire
var etudiants = new List<Etudiant>
{
    new Etudiant { Id = 1, Nom = "Diop", Prenom = "Awa", Email = "awa.diop@exemple.com", Filiere = 
"Informatique", Age = 20 },
    new Etudiant { Id = 2, Nom = "Ndiaye", Prenom = "Moussa", Email = "moussa.ndiaye@exemple.com", 
Filiere = "Gestion", Age = 22 },
    new Etudiant { Id = 3, Nom = "Sow", Prenom = "Fatou", Email = "fatou.sow@exemple.com", Filiere 
= "Informatique", Age = 21 }
};
// Le prochain Id à attribuer
var prochainId = 4;
app.MapGet("/", () => "Bienvenue dans l'API GestionEtudiants !");
// LIRE TOUS les étudiants, avec un filtre facultatif par filière
app.MapGet("/api/etudiants", (string? filiere) =>
{
    var resultat = etudiants;
    if (!string.IsNullOrWhiteSpace(filiere))
    {
        resultat = etudiants
            .Where(e => e.Filiere.Equals(filiere, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    return Results.Ok(new { message = "Étudiants récupérés avec succès", data = resultat });
});



// LIRE UN étudiant par son Id
app.MapGet("/api/etudiants/{id:int}", (int id) =>
{
var etudiant = etudiants.FirstOrDefault(e => e.Id == id);

if (etudiant is null)
{
return Results.NotFound(new { message = $"Aucun étudiant avec l'Id {id}" });
}
return Results.Ok(new { message = "Étudiant trouvé", data = etudiant });
});


// VÉRIFIER les données d'un étudiant : renvoie la liste des erreurs
List<string> Valider(Etudiant e)
{
var erreurs = new List<string>();

if (string.IsNullOrWhiteSpace(e.Nom)) erreurs.Add("Le nom est obligatoire.");
if (string.IsNullOrWhiteSpace(e.Prenom)) erreurs.Add("Le prénom est obligatoire.");
if (string.IsNullOrWhiteSpace(e.Filiere)) erreurs.Add("La filière est obligatoire.");
if (string.IsNullOrWhiteSpace(e.Email) || !e.Email.Contains('@')) erreurs.Add("L'email n'est pas valide.");
if (e.Age < 16 || e.Age > 100) erreurs.Add("L'âge doit être compris entre 16 et 100.");
    return erreurs;
}


// AJOUTER un étudiant
app.MapPost("/api/etudiants", (Etudiant nouveau) =>
{
var erreurs = Valider(nouveau);
if (erreurs.Count > 0)
{
return Results.BadRequest(new { message = "Données invalides", erreurs });
}
nouveau.Id = prochainId;
prochainId++;
etudiants.Add(nouveau);
return Results.Created($"/api/etudiants/{nouveau.Id}", new { message = "Étudiant ajouté avec succès", data = nouveau });
});

// MODIFIER un étudiant
app.MapPut("/api/etudiants/{id:int}", (int id, Etudiant modifie) =>
{
    var etudiant = etudiants.FirstOrDefault(e => e.Id == id);
    if (etudiant is null)
    {
        return Results.NotFound(new { message = $"Aucun étudiant avec l'Id {id}" });
    }
    var erreurs = Valider(modifie);
    if (erreurs.Count > 0)
    {
        return Results.BadRequest(new { message = "Données invalides", erreurs });
    }
    etudiant.Nom = modifie.Nom;
    etudiant.Prenom = modifie.Prenom;
    etudiant.Email = modifie.Email;
    etudiant.Filiere = modifie.Filiere;
    etudiant.Age = modifie.Age;
    return Results.Ok(new { message = "Étudiant modifié avec succès", data = etudiant });
});


// SUPPRIMER un étudiant
app.MapDelete("/api/etudiants/{id:int}", (int id) =>
{
    var etudiant = etudiants.FirstOrDefault(e => e.Id == id);
    if (etudiant is null)
    {
        return Results.NotFound(new { message = $"Aucun étudiant avec l'Id {id}" });
    }
    etudiants.Remove(etudiant);
    return Results.Ok(new { message = "Étudiant supprimé avec succès" });
});
app.Run();