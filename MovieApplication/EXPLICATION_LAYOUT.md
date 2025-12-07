# Personnalisation du Layout ASP.NET Core MVC

## ?? Modifications effectuées

### 1?? Modification du fichier `_Layout.cshtml`

**Avant :**
```html
<title>@ViewData["Title"] - MovieApplication</title>
...
<a class="navbar-brand" asp-controller="Home" asp-action="Index">MovieApplication</a>
```

**Après :**
```html
<title>@ViewData["Title"] - MVC Movie</title>
...
<partial name="_Nav_Bar" />
```

**Changements :**
- ? Titre de l'application changé de "MovieApplication" à "MVC Movie"
- ? Navbar extraite dans une vue partielle `_Nav_Bar`
- ? Footer mis à jour avec "MVC Movie"

---

### 2?? Création de la vue partielle `_Nav_Bar.cshtml`

**Emplacement :** `Views/Shared/_Nav_Bar.cshtml`

```html
<nav class="navbar navbar-expand-sm navbar-toggleable-sm navbar-light bg-white border-bottom box-shadow mb-3">
    <div class="container-fluid">
        <a class="navbar-brand" asp-controller="Movies" asp-action="Index">MVC Movie</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target=".navbar-collapse">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="navbar-collapse collapse d-sm-inline-flex justify-content-between">
            <ul class="navbar-nav flex-grow-1">
                <li class="nav-item">
                    <a class="nav-link text-dark" asp-controller="Home" asp-action="Index">Home</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link text-dark" asp-controller="Movies" asp-action="Index">Movies</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link text-dark" asp-controller="Genres" asp-action="Index">Genres</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link text-dark" asp-controller="Customers" asp-action="Index">Customers</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link text-dark" asp-controller="Reports" asp-action="MoviesWithGenre">Reports</a>
                </li>
            </ul>
        </div>
    </div>
</nav>
```

**Pourquoi utiliser une vue partielle ?**
- ? **Réutilisabilité** : La navbar peut être réutilisée dans d'autres layouts
- ? **Maintenabilité** : Modifications centralisées en un seul endroit
- ? **Séparation des responsabilités** : Chaque vue partielle a un rôle spécifique
- ? **Code plus propre** : Le layout reste simple et lisible

---

### 3?? Modification de la vue `Movies/Index.cshtml`

**Avant :**
```csharp
@{
    ViewData["Title"] = "Movies";
}

<h1>Movies</h1>
```

**Après :**
```csharp
@{
    ViewBag.Title = "Liste des Films";
}

<h2>@ViewBag.Title</h2>
```

**Différence entre ViewData et ViewBag :**

| Caractéristique | ViewData | ViewBag |
|----------------|----------|---------|
| Type | `ViewDataDictionary` | `dynamic` |
| Syntaxe | `ViewData["Title"]` | `ViewBag.Title` |
| Typage | String (nécessite cast) | Dynamique |
| Performance | Légèrement plus rapide | Légèrement plus lent |
| Vérification à la compilation | ? Non | ? Non |

**Les deux sont valides !**
```csharp
// Approche 1 : ViewData
ViewData["Title"] = "Liste des Films";

// Approche 2 : ViewBag (plus moderne)
ViewBag.Title = "Liste des Films";
```

---

## ?? Architecture des Layouts

### Hiérarchie des fichiers

```
Views/
??? Shared/
?   ??? _Layout.cshtml           ? Layout principal
?   ??? _Nav_Bar.cshtml           ? Vue partielle navbar
?   ??? _ValidationScriptsPartial.cshtml
??? _ViewStart.cshtml             ? Définit le layout par défaut
??? _ViewImports.cshtml           ? Imports globaux
??? Movies/
?   ??? Index.cshtml              ? Utilise le layout
?   ??? Create.cshtml
?   ??? ...
```

---

## ?? Explication détaillée

### 1. Le fichier `_ViewStart.cshtml`

```csharp
@{
    Layout = "_Layout";
}
```

**Rôle :**
- Définit le layout par défaut pour **toutes les vues**
- Exécuté **avant** chaque vue
- Évite de répéter `Layout = "_Layout"` dans chaque vue

**Si vous voulez un layout différent dans une vue spécifique :**
```csharp
@{
    Layout = "_AlternativeLayout";
}
```

**Si vous ne voulez aucun layout :**
```csharp
@{
    Layout = null;
}
```

---

### 2. La méthode `@RenderBody()`

Dans `_Layout.cshtml` :
```html
<main role="main" class="pb-3">
    @RenderBody()
</main>
```

**Rôle :**
- Injecte le contenu de chaque vue à cet endroit
- C'est le "placeholder" où le contenu des vues est rendu

**Exemple :**
```
_Layout.cshtml :
???????????????????????????
? Header / Navbar         ?
???????????????????????????
? @RenderBody()           ?  ? Le contenu de Index.cshtml apparaît ici
???????????????????????????
? Footer                  ?
???????????????????????????
```

---

### 3. Les vues partielles

**Syntaxe pour inclure une vue partielle :**

```html
<!-- Méthode 1 : Tag Helper (recommandé) -->
<partial name="_Nav_Bar" />

<!-- Méthode 2 : Html Helper (ancienne méthode) -->
@Html.Partial("_Nav_Bar")

<!-- Méthode 3 : Async (pour les vues partielles complexes) -->
@await Html.PartialAsync("_Nav_Bar")
```

**Conventions de nommage :**
- Les vues partielles commencent par un underscore `_`
- Exemple : `_Nav_Bar.cshtml`, `_LoginPartial.cshtml`

---

## ?? Passage de données du Layout aux vues

### 1. Via ViewBag/ViewData

**Dans le Layout :**
```csharp
<title>@ViewData["Title"] - MVC Movie</title>
```

**Dans la vue :**
```csharp
@{
    ViewBag.Title = "Liste des Films";
}
```

### 2. Via un modèle (pour les vues partielles)

**Vue partielle avec modèle :**
```html
<partial name="_MovieCard" model="movie" />
```

**Vue partielle `_MovieCard.cshtml` :**
```csharp
@model MovieApplication.Models.Movie

<div class="card">
    <h3>@Model.Name</h3>
    <p>@Model.Genre?.Name</p>
</div>
```

---

## ?? Personnalisation avancée

### 1. Sections personnalisées

**Dans le Layout :**
```html
<head>
    ...
    @await RenderSectionAsync("Styles", required: false)
</head>

<body>
    @RenderBody()
    @await RenderSectionAsync("Scripts", required: false)
</body>
```

**Dans une vue :**
```csharp
@section Styles {
    <link rel="stylesheet" href="~/css/custom.css" />
}

@section Scripts {
    <script src="~/js/custom.js"></script>
}
```

### 2. Layouts multiples

Vous pouvez avoir plusieurs layouts pour différentes parties de votre application :

```
Views/Shared/
??? _Layout.cshtml              ? Layout principal
??? _LayoutAdmin.cshtml         ? Layout pour l'administration
??? _LayoutPublic.cshtml        ? Layout pour les pages publiques
```

**Utiliser un layout spécifique dans une vue :**
```csharp
@{
    Layout = "_LayoutAdmin";
}
```

---

## ? Résumé des modifications

| Fichier | Modification | Résultat |
|---------|-------------|----------|
| `_Layout.cshtml` | Titre changé, navbar extraite | Layout plus propre |
| `_Nav_Bar.cshtml` | Vue partielle créée | Navbar réutilisable |
| `Movies/Index.cshtml` | Utilisation de ViewBag.Title | Titre dynamique |
| `_ViewStart.cshtml` | Aucune (déjà correct) | Layout par défaut défini |

---

## ?? Pour tester

1. **Lancez l'application** :
```bash
dotnet run
```

2. **Vérifiez les changements** :
- ? Le titre de l'onglet du navigateur affiche "Liste des Films - MVC Movie"
- ? Le logo de la navbar affiche "MVC Movie" et redirige vers `/Movies`
- ? La navbar contient les liens : Home, Movies, Genres, Customers, Reports
- ? Le footer affiche "MVC Movie"

3. **Naviguez entre les pages** :
- La navbar reste la même sur toutes les pages (grâce au layout)
- Le titre change selon la page (grâce à ViewBag.Title)

---

## ?? Bonnes pratiques

### ? À faire :
- Utiliser des vues partielles pour le code réutilisable
- Nommer les vues partielles avec un underscore `_`
- Utiliser ViewBag pour passer des données simples du contrôleur à la vue
- Utiliser des sections pour les scripts et styles spécifiques aux pages

### ? À éviter :
- Dupliquer le code de la navbar dans chaque vue
- Mettre trop de logique dans le layout
- Oublier de définir ViewBag.Title dans les vues
- Utiliser ViewBag pour des objets complexes (préférer des ViewModels)

---

**Votre application utilise maintenant une architecture de layout professionnelle et maintenable ! ??**
