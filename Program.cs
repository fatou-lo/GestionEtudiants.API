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
// LIRE TOUS les étudiants
app.MapGet("/api/etudiants", () =>
{
    return Results.Ok(new { message = "Étudiants récupérés avec succès", data = etudiants });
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
app.Run();