# Repository Pattern - Documentation Complète

## ?? Vue d'ensemble

Le **Repository Pattern** est un pattern de conception qui centralise la logique d'accès aux données et cache les détails d'implémentation. Il permet de :

- ? **Centraliser** la logique d'accès aux données
- ? **Découpler** la logique métier de la couche de données
- ? **Faciliter** les tests unitaires (mockable)
- ? **Réutiliser** le code (généricité)
- ? **Maintenir** plus facilement l'application

---

## ??? Architecture implémentée

```
???????????????????????????????????????????????????????????
?                    PRESENTATION LAYER                    ?
?                   (Controllers/Views)                    ?
???????????????????????????????????????????????????????????
                        ?
                        ?
???????????????????????????????????????????????????????????
?                    SERVICE LAYER                         ?
?              (Business Logic / Services)                 ?
?                                                          ?
?  ????????????????????????????????????????????????????  ?
?  ?  IMovieServiceRepository                         ?  ?
?  ?  • GetMoviesWithGenreAsync()                     ?  ?
?  ?  • CreateMovieAsync()                            ?  ?
?  ?  • IsMovieAvailableAsync()                       ?  ?
?  ????????????????????????????????????????????????????  ?
???????????????????????????????????????????????????????????
                        ?
                        ?
???????????????????????????????????????????????????????????
?                  REPOSITORY LAYER                        ?
?                 (Data Access Logic)                      ?
?                                                          ?
?  ????????????????????????????????????????????????????  ?
?  ?  IUnitOfWork (Transaction Coordinator)           ?  ?
?  ?  • Movies (IMovieRepository)                     ?  ?
?  ?  • Genres (IGenreRepository)                     ?  ?
?  ?  • Customers (ICustomerRepository)               ?  ?
?  ?  • SaveChangesAsync()                            ?  ?
?  ????????????????????????????????????????????????????  ?
?                                                          ?
?  ????????????????????????????????????????????????????  ?
?  ?  IGenericRepository<T>                           ?  ?
?  ?  • GetAllAsync()                                 ?  ?
?  ?  • AddAsync()                                    ?  ?
?  ?  • Update() / Remove()                           ?  ?
?  ????????????????????????????????????????????????????  ?
?                                                          ?
?  ????????????????????????????????????????????????????  ?
?  ?  Specific Repositories                           ?  ?
?  ?  • IMovieRepository                              ?  ?
?  ?  • IGenreRepository                              ?  ?
?  ?  • ICustomerRepository                           ?  ?
?  ????????????????????????????????????????????????????  ?
???????????????????????????????????????????????????????????
                        ?
                        ?
???????????????????????????????????????????????????????????
?                    DATA LAYER                            ?
?           (Entity Framework Core / Database)             ?
?                                                          ?
?  MovieApplicationContext ? MySQL Database                ?
???????????????????????????????????????????????????????????
```

---

## ?? Structure des fichiers

```
MovieApplication/
?
??? Repositories/
?   ??? Interfaces/
?   ?   ??? IGenericRepository.cs         ? Interface générique
?   ?   ??? IUnitOfWork.cs                ? Coordinateur de transactions
?   ?   ??? IMovieRepository.cs           ? Repository spécifique Movie
?   ?   ??? IGenreRepository.cs           ? Repository spécifique Genre
?   ?   ??? ICustomerRepository.cs        ? Repository spécifique Customer
?   ?
?   ??? GenericRepository.cs              ? Implémentation générique
?   ??? UnitOfWork.cs                     ? Implémentation UoW
?   ??? MovieRepository.cs                ? Implémentation Movie
?   ??? GenreRepository.cs                ? Implémentation Genre
?   ??? CustomerRepository.cs             ? Implémentation Customer
?
??? Services/
?   ??? Interfaces/
?   ?   ??? IMovieServiceRepository.cs    ? Service avec business logic
?   ?
?   ??? MovieServiceRepository.cs         ? Implémentation du service
?
??? Controllers/
?   ??? MoviesRepositoryController.cs     ? Contrôleur exemple
?
??? Program.cs                            ? Configuration DI
```

---

## ?? Composants principaux

### 1. IGenericRepository<T>

Interface générique définissant les opérations CRUD de base.

**Méthodes :**
- **Read** : `GetAllAsync()`, `GetByIdAsync()`, `FindAsync()`, `FirstOrDefaultAsync()`
- **Create** : `AddAsync()`, `AddRangeAsync()`
- **Update** : `Update()`, `UpdateRange()`
- **Delete** : `Remove()`, `RemoveRange()`
- **Count** : `CountAsync()`, `AnyAsync()`
- **Includes** : `GetAllWithIncludesAsync()`, `GetByIdWithIncludesAsync()`

**Exemple d'utilisation :**
```csharp
public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    public MovieRepository(MovieApplicationContext context) : base(context) { }
}
```

---

### 2. Repositories Spécifiques

Héritent de `GenericRepository<T>` et ajoutent des méthodes spécifiques.

#### IMovieRepository
```csharp
public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
    Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId);
    Task<IEnumerable<Movie>> GetMoviesInStockAsync();
    Task<IEnumerable<Movie>> GetMoviesByDateAsync();
    Task<Movie> GetMovieWithDetailsAsync(int id);
}
```

#### IGenreRepository
```csharp
public interface IGenreRepository : IGenericRepository<Genre>
{
    Task<IEnumerable<Genre>> GetGenresWithMoviesAsync();
    Task<Genre> GetGenreWithMoviesAsync(Guid id);
    Task<IEnumerable<Genre>> GetTopGenresAsync(int count);
}
```

#### ICustomerRepository
```csharp
public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<IEnumerable<Customer>> GetCustomersWithMembershipAsync();
    Task<Customer> GetCustomerWithDetailsAsync(int id);
    Task<IEnumerable<Customer>> GetSubscribedCustomersAsync();
}
```

---

### 3. Unit of Work (IUnitOfWork)

Coordonne les transactions et centralise l'accès aux repositories.

**Responsabilités :**
- ? Gérer les transactions (SaveChanges)
- ? Coordonner plusieurs repositories
- ? Fournir un point d'accès unique aux données

**Propriétés :**
```csharp
public interface IUnitOfWork : IDisposable
{
    IMovieRepository Movies { get; }
    IGenreRepository Genres { get; }
    ICustomerRepository Customers { get; }
    
    Task<int> SaveChangesAsync();
    int SaveChanges();
    
    IGenericRepository<T> Repository<T>() where T : class;
}
```

**Avantages :**
- Une seule transaction pour plusieurs opérations
- Garantit la cohérence des données
- Simplifie la gestion des erreurs

---

### 4. Service Layer

Contient la logique métier et utilise les repositories.

**IMovieServiceRepository :**
```csharp
public interface IMovieServiceRepository
{
    // CRUD
    Task<Movie> CreateMovieAsync(Movie movie);
    Task UpdateMovieAsync(Movie movie);
    Task DeleteMovieAsync(int id);
    
    // Business Logic
    Task<IEnumerable<Movie>> GetMoviesInStockAsync();
    Task<bool> IsMovieAvailableAsync(int movieId);
    Task<int> GetMovieCountAsync();
}
```

**Implémentation :**
```csharp
public class MovieServiceRepository : IMovieServiceRepository
{
    private readonly IUnitOfWork _unitOfWork;
    
    public MovieServiceRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<Movie> CreateMovieAsync(Movie movie)
    {
        await _unitOfWork.Movies.AddAsync(movie);
        await _unitOfWork.SaveChangesAsync(); // Transaction
        return movie;
    }
}
```

---

## ?? Injection de dépendances (Program.cs)

```csharp
// Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Specific Repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IMovieServiceRepository, MovieServiceRepository>();
```

---

## ?? Utilisation dans les contrôleurs

### Exemple 1 : Utiliser le Service

```csharp
public class MoviesRepositoryController : Controller
{
    private readonly IMovieServiceRepository _movieService;
    
    public MoviesRepositoryController(IMovieServiceRepository movieService)
    {
        _movieService = movieService;
    }
    
    public async Task<IActionResult> Index()
    {
        var movies = await _movieService.GetMoviesWithGenreAsync();
        return View(movies);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(Movie movie)
    {
        await _movieService.CreateMovieAsync(movie);
        return RedirectToAction(nameof(Index));
    }
}
```

### Exemple 2 : Utiliser le Unit of Work

```csharp
public class MoviesRepositoryController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    
    public MoviesRepositoryController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<IActionResult> Create(Movie movie)
    {
        // Ajouter le film
        await _unitOfWork.Movies.AddAsync(movie);
        
        // Mettre à jour les statistiques du genre
        var genre = await _unitOfWork.Genres.GetByIdAsync(movie.GenreId);
        // ... logique métier
        
        // Sauvegarder tout en une transaction
        await _unitOfWork.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
}
```

### Exemple 3 : Transactions complexes

```csharp
public async Task<IActionResult> RentMovie(int movieId, int customerId)
{
    try
    {
        // Vérifier la disponibilité
        var movie = await _unitOfWork.Movies.GetByIdAsync(movieId);
        if (movie.Stock <= 0)
        {
            return BadRequest("Movie not available");
        }
        
        // Décrémenter le stock
        movie.Stock--;
        _unitOfWork.Movies.Update(movie);
        
        // Ajouter la location au client
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
        customer.Movies.Add(movie);
        _unitOfWork.Customers.Update(customer);
        
        // Sauvegarder tout en une transaction
        await _unitOfWork.SaveChangesAsync();
        
        return Ok("Movie rented successfully");
    }
    catch (Exception ex)
    {
        // Rollback automatique si erreur
        return StatusCode(500, $"Error: {ex.Message}");
    }
}
```

---

## ? Avantages du Repository Pattern

### 1. Séparation des responsabilités
```
Controller ? Service ? Repository ? DbContext
```
- Controller : Gère les requêtes HTTP
- Service : Contient la logique métier
- Repository : Accède aux données
- DbContext : Gère la base de données

### 2. Testabilité
```csharp
// Mock facile pour les tests unitaires
var mockUnitOfWork = new Mock<IUnitOfWork>();
mockUnitOfWork.Setup(u => u.Movies.GetAllAsync())
    .ReturnsAsync(new List<Movie> { /* test data */ });
    
var service = new MovieServiceRepository(mockUnitOfWork.Object);
```

### 3. Réutilisabilité
```csharp
// Même code pour toutes les entités
var movieRepo = _unitOfWork.Repository<Movie>();
var genreRepo = _unitOfWork.Repository<Genre>();
```

### 4. Maintenabilité
- ? Modifications centralisées
- ? Code DRY (Don't Repeat Yourself)
- ? Facilite les changements de base de données

---

## ?? Comparaison : Avant vs Après

### Avant (sans Repository Pattern)
```csharp
public class MoviesController : Controller
{
    private readonly MovieApplicationContext _context;
    
    public async Task<IActionResult> Index()
    {
        // Accès direct au DbContext
        var movies = await _context.Movie
            .Include(m => m.Genre)
            .ToListAsync();
        return View(movies);
    }
}
```

**Problèmes :**
- ? Logique d'accès aux données dans le contrôleur
- ? Difficile à tester
- ? Code dupliqué
- ? Couplage fort avec EF Core

### Après (avec Repository Pattern)
```csharp
public class MoviesRepositoryController : Controller
{
    private readonly IMovieServiceRepository _movieService;
    
    public async Task<IActionResult> Index()
    {
        // Utilisation du service
        var movies = await _movieService.GetMoviesWithGenreAsync();
        return View(movies);
    }
}
```

**Avantages :**
- ? Séparation claire des responsabilités
- ? Facilement testable (mock)
- ? Code réutilisable
- ? Découplage de la technologie de données

---

## ?? Tests unitaires

```csharp
[TestClass]
public class MovieServiceTests
{
    [TestMethod]
    public async Task CreateMovie_ShouldAddMovieAndSave()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockMovieRepo = new Mock<IMovieRepository>();
        
        mockUnitOfWork.Setup(u => u.Movies).Returns(mockMovieRepo.Object);
        mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        
        var service = new MovieServiceRepository(mockUnitOfWork.Object);
        var movie = new Movie { Name = "Test Movie" };
        
        // Act
        await service.CreateMovieAsync(movie);
        
        // Assert
        mockMovieRepo.Verify(r => r.AddAsync(movie), Times.Once);
        mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
```

---

## ?? Diagramme de séquence

```
User ? Controller ? Service ? Repository ? DbContext ? Database

1. User fait une requête
2. Controller reçoit la requête
3. Controller appelle le Service
4. Service contient la logique métier
5. Service appelle le Repository
6. Repository exécute la requête EF Core
7. DbContext traduit en SQL
8. Database exécute la requête
9. Résultat remonte la chaîne
```

---

## ?? Pour aller plus loin

### 1. Ajouter la pagination dans le repository
```csharp
Task<IPagedList<T>> GetPagedAsync(int pageNumber, int pageSize);
```

### 2. Ajouter le caching
```csharp
public class CachedMovieRepository : IMovieRepository
{
    private readonly IMovieRepository _repository;
    private readonly IMemoryCache _cache;
    
    // ...
}
```

### 3. Ajouter la spécification pattern
```csharp
public interface ISpecification<T>
{
    Expression<Func<T, bool>> Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
}
```

---

**Votre application utilise maintenant le Repository Pattern pour une architecture propre et maintenable ! ??**
