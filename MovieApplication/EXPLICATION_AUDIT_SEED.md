# Explication du Code - Intercepteur et Seed Data

## 1. Seed Data depuis JSON

### Pourquoi utiliser le seed data ?
Le seed data (données d'amorçage) permet d'initialiser la base de données avec des données de test ou des données de base nécessaires au fonctionnement de l'application.

### Fichier Movies.Json
```json
[
  {
    "Id": 1,
    "Name": "Movie 1",
    "GenreId": "14468504-d7d1-4be9-a946-129142cdd4bd"
  },
  {
    "Id": 2,
    "Name": "Movie 2",
    "GenreId": "14468504-d7d1-4be9-a946-129142cdd4bd"
  }
]
```

Ce fichier JSON contient une liste de films avec leurs propriétés :
- **Id** : L'identifiant unique du film (int)
- **Name** : Le nom du film (string)
- **GenreId** : L'identifiant du genre associé (Guid)

### Méthode SeedMoviesFromJsonIfEmpty

```csharp
public static void SeedMoviesFromJsonIfEmpty(MovieApplicationContext context)
{
    if (!context.Movie.Any())
    {
        string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Movies.Json");
        if (File.Exists(jsonPath))
        {
            string movJson = File.ReadAllText(jsonPath);
            List<Movie> movies = JsonSerializer.Deserialize<List<Movie>>(movJson);
            if (movies != null)
            {
                context.Movie.AddRange(movies);
                context.SaveChanges();
            }
        }
    }
}
```

**Explication ligne par ligne :**

1. `if (!context.Movie.Any())` : Vérifie si la table Movie est vide
   - Si la table contient déjà des données, le seed ne s'exécute pas
   - Cela évite les doublons et les erreurs de clés primaires

2. `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Movies.Json")` : 
   - Construit le chemin complet vers le fichier JSON
   - `AppDomain.CurrentDomain.BaseDirectory` donne le dossier de l'application
   - Combine ce chemin avec le nom du fichier "Movies.Json"

3. `File.ReadAllText(jsonPath)` : Lit tout le contenu du fichier JSON en tant que chaîne de caractères

4. `JsonSerializer.Deserialize<List<Movie>>(movJson)` :
   - Désérialise la chaîne JSON en une liste d'objets Movie
   - Convertit le texte JSON en objets C# utilisables

5. `context.Movie.AddRange(movies)` : Ajoute tous les films à la fois au contexte EF Core

6. `context.SaveChanges()` : Enregistre les changements dans la base de données

### Appel dans Program.cs

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MovieApplicationContext>();
    db.Database.Migrate();  // Applique les migrations
    
    // Seed movies from JSON if the Movie table is empty
    MovieApplicationContext.SeedMoviesFromJsonIfEmpty(db);
}
```

**Explication :**
- Cette section s'exécute au démarrage de l'application
- `db.Database.Migrate()` applique toutes les migrations en attente
- `SeedMoviesFromJsonIfEmpty(db)` ajoute les données de seed si la table est vide

**Avantages de cette approche :**
- ? Pas de conflit avec les migrations existantes
- ? Vérifie si les données existent déjà avant d'insérer
- ? Facile à modifier (il suffit d'éditer le fichier JSON)
- ? S'exécute à chaque démarrage mais n'insère que si nécessaire

---

## 2. Intercepteur EF Core pour Audit Log

### Qu'est-ce qu'un intercepteur ?

Un **intercepteur** (interceptor) est un mécanisme qui permet d'intercepter une action avant ou après qu'elle se produise, afin d'exécuter du code supplémentaire sans modifier le code d'origine.

Dans notre cas, l'intercepteur intercepte les opérations de sauvegarde (`SaveChanges`) pour enregistrer automatiquement un journal d'audit.

### Modèle AuditLog

```csharp
public class AuditLog
{
    public int Id { get; set; }
    public string TableName { get; set; }
    public string Action { get; set; } // "Added", "Modified", "Deleted"
    public string EntityKey { get; set; }
    public string? Changes { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
}
```

**Propriétés :**
- **Id** : Identifiant unique du log (auto-incrémenté)
- **TableName** : Nom de la table/entité modifiée (ex: "Customer", "Movie")
- **Action** : Type d'opération ("Added", "Modified", "Deleted")
- **EntityKey** : Clé primaire de l'entité modifiée
- **Changes** : Détails des modifications (seulement pour "Modified")
- **Date** : Date et heure de la modification (UTC)

### Classe AuditLogInterceptor

```csharp
public class AuditLogInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        var context = eventData.Context;
        var auditLogs = new List<AuditLog>();

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
            {
                auditLogs.Add(new AuditLog
                {
                    TableName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString(),
                    EntityKey = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString(),
                    Changes = entry.State == EntityState.Modified ? string.Join(", ", entry.Properties.Where(p => p.IsModified).Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")) : null,
                    Date = DateTime.UtcNow
                });
            }
        }

        if (auditLogs.Count > 0)
        {
            context.Set<AuditLog>().AddRange(auditLogs);
        }

        return base.SavingChanges(eventData, result);
    }
}
```

**Explication détaillée :**

1. **Héritage de SaveChangesInterceptor** :
   - Cette classe de base d'EF Core permet d'intercepter les opérations de sauvegarde
   - On override la méthode `SavingChanges` pour ajouter notre logique

2. **`var context = eventData.Context`** :
   - Récupère le contexte de base de données à partir des données de l'événement

3. **`context.ChangeTracker.Entries()`** :
   - Le ChangeTracker garde une trace de toutes les entités chargées et de leur état
   - `.Entries()` retourne toutes les entités suivies par le contexte

4. **États des entités** :
   - `EntityState.Added` : Nouvelle entité à insérer
   - `EntityState.Modified` : Entité existante modifiée
   - `EntityState.Deleted` : Entité à supprimer
   - On ignore `Unchanged` et `Detached`

5. **Construction de l'AuditLog** :
   ```csharp
   TableName = entry.Entity.GetType().Name
   ```
   - Obtient le nom de la classe de l'entité (ex: "Customer", "Movie")

   ```csharp
   Action = entry.State.ToString()
   ```
   - Convertit l'état en chaîne ("Added", "Modified", "Deleted")

   ```csharp
   EntityKey = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString()
   ```
   - Trouve la propriété qui est la clé primaire
   - Récupère sa valeur actuelle
   - Convertit en string (ex: "123" pour un Customer avec Id=123)

   ```csharp
   Changes = entry.State == EntityState.Modified ? 
       string.Join(", ", entry.Properties.Where(p => p.IsModified)
           .Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")) 
       : null
   ```
   - Seulement pour les modifications (pas pour ajout ou suppression)
   - Liste toutes les propriétés modifiées
   - Crée une chaîne de format : "Name: John -> Jane, Age: 25 -> 26"

6. **Ajout des logs au contexte** :
   ```csharp
   context.Set<AuditLog>().AddRange(auditLogs);
   ```
   - Ajoute tous les logs d'audit au contexte
   - Ils seront sauvegardés avec les autres changements

7. **`return base.SavingChanges(eventData, result)`** :
   - Appelle la méthode de base pour continuer le processus de sauvegarde normal
   - Les changements originaux ET les AuditLogs sont sauvegardés ensemble

### Enregistrement de l'intercepteur

#### Dans Program.cs :
```csharp
builder.Services.AddSingleton<AuditLogInterceptor>();
```
- Enregistre l'intercepteur comme un singleton (une seule instance pour toute l'application)

#### Dans MovieApplicationContext :
```csharp
private readonly AuditLogInterceptor _auditInterceptor;

public MovieApplicationContext(DbContextOptions<MovieApplicationContext> options, AuditLogInterceptor auditInterceptor = null)
    : base(options)
{
    _auditInterceptor = auditInterceptor ?? new AuditLogInterceptor();
}

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.AddInterceptors(_auditInterceptor);
}
```

**Explication :**
- Le constructeur reçoit l'intercepteur par injection de dépendances
- Si aucun intercepteur n'est fourni, un nouveau est créé (pour les migrations)
- `OnConfiguring` enregistre l'intercepteur auprès d'EF Core

### Exemple d'utilisation

Quand vous faites :
```csharp
var customer = new Customer { Name = "John Doe", MembershipTypeId = 1 };
context.Customer.Add(customer);
context.SaveChanges();
```

Un enregistrement est automatiquement créé dans AuditLog :
```
TableName: "Customer"
Action: "Added"
EntityKey: "5"
Changes: null
Date: 2024-11-13 14:30:00
```

Si vous modifiez ensuite :
```csharp
customer.Name = "Jane Doe";
context.SaveChanges();
```

Un autre enregistrement est créé :
```
TableName: "Customer"
Action: "Modified"
EntityKey: "5"
Changes: "Name: John Doe -> Jane Doe"
Date: 2024-11-13 14:35:00
```

### Avantages de cette approche

? **Automatique** : Pas besoin de modifier le code métier
? **Transparent** : Fonctionne pour toutes les entités
? **Traçabilité** : Historique complet de tous les changements
? **Sécurité** : Audit trail pour la conformité et le débogage
? **Centralisé** : Toute la logique d'audit en un seul endroit

### Limitations et considérations

?? **Performance** : Chaque sauvegarde crée des logs supplémentaires
?? **Stockage** : La table AuditLog peut devenir très grande
?? **Récursion** : L'intercepteur doit éviter de déclencher lui-même des sauvegardes infinies

---

## Conclusion

Ce système combine deux mécanismes puissants :

1. **Seed Data** : Initialisation contrôlée de la base de données
2. **Intercepteur d'Audit** : Traçabilité automatique de toutes les modifications

Ces deux fonctionnalités améliorent la maintenabilité, la traçabilité et la fiabilité de votre application ASP.NET Core.
