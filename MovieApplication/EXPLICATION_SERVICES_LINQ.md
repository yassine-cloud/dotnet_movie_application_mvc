# Architecture à base de Services avec LINQ

## ?? Vue d'ensemble

Cette architecture sépare la logique métier des contrôleurs en utilisant des **services**. Les services contiennent les requêtes LINQ pour interroger la base de données.

---

## ??? Architecture implémentée

```
Controllers/
??? ReportsController.cs  ? Utilise IMovieService
?
Services/
??? Services/
    ??? ServiceMovie.cs    ? Implémente IMovieService avec LINQ
?
Models/
??? Movie.cs
??? Customer.cs
??? Genre.cs
??? MembershipType.cs
?
Data/
??? MovieApplicationContext.cs
```

---

## ?? Injection de dépendances

Dans `Program.cs` :
```csharp
builder.Services.AddScoped<IMovieService, ServiceMovie>();
```

**Pourquoi Scoped ?**
- ? Une instance par requête HTTP
- ? Permet le suivi des entités EF Core
- ? Thread-safe pour les applications web

---

## ?? Les 6 requêtes LINQ implémentées

### 1?? Films "Action" avec stock > 0

```csharp
public List<Movie> GetAllMoviesWithStock()
{
    var movies = (from movie in _context.Movie
                 join genre in _context.Genre on movie.GenreId equals genre.Id
                 where movie.Stock > 0 && genre.Name == "Action"
                 select movie).ToList();
    return movies;
}
```

**Explication :**
- `join` : Jointure entre Movie et Genre
- `where` : Filtre sur Stock > 0 ET genre = "Action"
- `ToList()` : Exécute la requête et retourne une liste

**SQL équivalent :**
```sql
SELECT m.* FROM Movie m
INNER JOIN Genre g ON m.GenreId = g.Id
WHERE m.Stock > 0 AND g.Name = 'Action'
```

---

### 2?? Films ordonnés par date puis titre

```csharp
public List<Movie> GetMoviesOrderedByDateAndTitle()
{
    var movies = (from movie in _context.Movie
                 orderby movie.DateAjoutMovie, movie.Name
                 select movie).ToList();
    return movies;
}
```

**Explication :**
- `orderby` avec plusieurs critères : d'abord par date, puis par nom
- Tri croissant par défaut

**SQL équivalent :**
```sql
SELECT * FROM Movie
ORDER BY DateAjoutMovie, Name
```

---

### 3?? Nombre total de films

```csharp
public int GetMovieCount()
{
    var count = (from movie in _context.Movie select movie).Count();
    return count;
}
```

**Explication :**
- `Count()` : Opération d'agrégation
- N'a pas d'équivalent en syntaxe de requête, donc on utilise la syntaxe de méthode

**SQL équivalent :**
```sql
SELECT COUNT(*) FROM Movie
```

**Alternative (syntaxe de méthode pure) :**
```csharp
return _context.Movie.Count();
```

---

### 4?? Clients abonnés avec remise > 10%

```csharp
public List<Customer> GetSubscribedCustomersWithDiscount()
{
    var customers = (from customer in _context.Customer
                    join membershipType in _context.MembershipType 
                        on customer.MembershipTypeId equals membershipType.Id
                    where customer.IsSubsribed && membershipType.DiscountRate > 10
                    select customer).ToList();
    return customers;
}
```

**Explication :**
- Jointure entre Customer et MembershipType
- Double condition : IsSubscribed = true ET DiscountRate > 10

**SQL équivalent :**
```sql
SELECT c.* FROM Customer c
INNER JOIN MembershipType m ON c.MembershipTypeId = m.Id
WHERE c.IsSubsribed = 1 AND m.DiscountRate > 10
```

---

### 5?? Films avec leur genre (DTO)

```csharp
public List<MovieGenreDto> GetMoviesWithGenre()
{
    var moviesWithGenre = (from movie in _context.Movie
                          join genre in _context.Genre on movie.GenreId equals genre.Id
                          select new MovieGenreDto
                          {
                              MovieTitle = movie.Name,
                              GenreName = genre.Name
                          }).ToList();
    return moviesWithGenre;
}
```

**Explication :**
- Projection vers un DTO (Data Transfer Object)
- Ne retourne que les colonnes nécessaires
- Format : Titre du film – Nom du genre

**Résultat attendu :**
```
MovieTitle          | GenreName
--------------------|----------
The Matrix          | Action
Inception           | Sci-Fi
Titanic             | Drama
```

**SQL équivalent :**
```sql
SELECT m.Name AS MovieTitle, g.Name AS GenreName
FROM Movie m
INNER JOIN Genre g ON m.GenreId = g.Id
```

---

### 6?? Top 3 genres les plus populaires

```csharp
public List<GenrePopularityDto> GetTop3PopularGenres()
{
    var topGenres = (from genre in _context.Genre
                    join movie in _context.Movie on genre.Id equals movie.GenreId into movies
                    select new GenrePopularityDto
                    {
                        GenreName = genre.Name,
                        MovieCount = movies.Count()
                    })
                    .OrderByDescending(g => g.MovieCount)
                    .Take(3)
                    .ToList();
    return topGenres;
}
```

**Explication :**
- `join ... into` : Left join (group join)
- Compte le nombre de films par genre
- `OrderByDescending` : Tri décroissant par nombre de films
- `Take(3)` : Ne garde que les 3 premiers

**Résultat attendu :**
```
GenreName  | MovieCount
-----------|------------
Action     | 15
Drama      | 12
Comedy     | 8
```

**SQL équivalent :**
```sql
SELECT g.Name AS GenreName, COUNT(m.Id) AS MovieCount
FROM Genre g
LEFT JOIN Movie m ON g.Id = m.GenreId
GROUP BY g.Id, g.Name
ORDER BY MovieCount DESC
LIMIT 3
```

---

## ?? Comment utiliser les services

### Dans un contrôleur

```csharp
public class ReportsController : Controller
{
    private readonly IMovieService _movieService;

    public ReportsController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IActionResult ActionMovies()
    {
        var movies = _movieService.GetAllMoviesWithStock();
        return View(movies);
    }
}
```

### Dans une vue Razor

```html
@model List<MovieApplication.Models.Movie>

<h1>Films Action en stock</h1>
<table class="table">
    <thead>
        <tr>
            <th>Titre</th>
            <th>Stock</th>
            <th>Date d'ajout</th>
        </tr>
    </thead>
    <tbody>
        @foreach(var movie in Model)
        {
            <tr>
                <td>@movie.Name</td>
                <td>@movie.Stock</td>
                <td>@movie.DateAjoutMovie?.ToShortDateString()</td>
            </tr>
        }
    </tbody>
</table>
```

---

## ?? DTOs (Data Transfer Objects)

### MovieGenreDto
```csharp
public class MovieGenreDto
{
    public string MovieTitle { get; set; }
    public string GenreName { get; set; }
}
```

**Pourquoi utiliser des DTOs ?**
- ? Retourne seulement les données nécessaires
- ? Améliore les performances (moins de colonnes)
- ? Évite la sérialisation circulaire des entités

### GenrePopularityDto
```csharp
public class GenrePopularityDto
{
    public string GenreName { get; set; }
    public int MovieCount { get; set; }
}
```

---

## ?? Syntaxe de requête vs Syntaxe de méthode

### Syntaxe de requête (Query Syntax)
```csharp
var movies = (from m in _context.Movie
             where m.Stock > 0
             orderby m.Name
             select m).ToList();
```

**Avantages :**
- ? Plus lisible (similaire à SQL)
- ? Recommandée pour les requêtes complexes

### Syntaxe de méthode (Method Syntax)
```csharp
var movies = _context.Movie
    .Where(m => m.Stock > 0)
    .OrderBy(m => m.Name)
    .ToList();
```

**Avantages :**
- ? Plus concise
- ? Permet le chaînage
- ? Nécessaire pour certaines opérations (Count, Max, Min, etc.)

---

## ? Bonnes pratiques LINQ

### 1. Exécution différée (Deferred Execution)
```csharp
// Ne s'exécute PAS encore
IQueryable<Movie> query = from m in _context.Movie where m.Stock > 0 select m;

// S'exécute MAINTENANT
var movies = query.ToList();
```

### 2. Utiliser Include pour les relations
```csharp
var movies = _context.Movie
    .Include(m => m.Genre)
    .Where(m => m.Stock > 0)
    .ToList();
```

### 3. Projections pour les performances
```csharp
// ? Mauvais : charge toutes les colonnes
var movies = _context.Movie.ToList();

// ? Bon : charge seulement les colonnes nécessaires
var movieNames = _context.Movie.Select(m => m.Name).ToList();
```

### 4. Éviter N+1 queries
```csharp
// ? Mauvais : N+1 queries
var customers = _context.Customer.ToList();
foreach (var c in customers)
{
    var membershipName = c.MembershipType.Name; // Query pour chaque customer
}

// ? Bon : 1 seule query avec Include
var customers = _context.Customer.Include(c => c.MembershipType).ToList();
```

---

## ?? Tests

Pour tester vos services :

```csharp
// 1. Films Action avec stock
GET /Reports/ActionMoviesWithStock

// 2. Films ordonnés
GET /Reports/MoviesOrderedByDate

// 3. Nombre de films
GET /Reports/MovieCount

// 4. Clients abonnés
GET /Reports/SubscribedCustomers

// 5. Films avec genre
GET /Reports/MoviesWithGenre

// 6. Top 3 genres
GET /Reports/TopGenres
```

---

## ?? Résumé

? **Architecture à 3 couches** : Controllers ? Services ? Data Access  
? **LINQ Query Syntax** : Pour les requêtes complexes  
? **LINQ Method Syntax** : Pour les opérations d'agrégation  
? **DTOs** : Pour les projections personnalisées  
? **Injection de dépendances** : Services enregistrés comme Scoped  
? **Bonnes pratiques** : Include, projections, éviter N+1  

**Votre application est maintenant structurée de manière professionnelle avec une séparation claire des responsabilités ! ??**
