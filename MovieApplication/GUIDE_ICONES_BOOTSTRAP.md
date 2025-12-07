# Guide des Icônes Bootstrap Icons

## ? Problème résolu

**Avant:** Les émojis (???, ??, ??, etc.) s'affichaient comme `????` dans le navigateur.

**Après:** Utilisation de **Bootstrap Icons** - des icônes vectorielles compatibles avec tous les navigateurs.

---

## ?? Icônes utilisées

| Rapport | Icône Bootstrap | Code | Rendu visuel |
|---------|----------------|------|--------------|
| Films Action | `bi-film` | `<i class="bi bi-film"></i>` | ?? Pellicule de film |
| Films par date | `bi-calendar-check` | `<i class="bi bi-calendar-check"></i>` | ?? Calendrier avec coche |
| Statistiques | `bi-bar-chart` | `<i class="bi bi-bar-chart"></i>` | ?? Graphique à barres |
| Clients VIP | `bi-people-fill` | `<i class="bi bi-people-fill"></i>` | ?? Groupe de personnes |
| Catalogue | `bi-collection` | `<i class="bi bi-collection"></i>` | ?? Collection |
| Top Genres | `bi-trophy` | `<i class="bi bi-trophy"></i>` | ?? Trophée |

---

## ?? Installation

### Bootstrap Icons CDN (utilisé)

Ajouté dans `_Layout.cshtml` :

```html
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css">
```

**Avantages :**
- ? Pas d'installation nécessaire
- ? Rapide à mettre en place
- ? Toujours à jour
- ? Plus de 2000 icônes disponibles

**Inconvénient :**
- ?? Nécessite une connexion internet

---

## ?? Utilisation des icônes

### Syntaxe de base

```html
<i class="bi bi-nom-icone"></i>
```

### Dans votre code

```html
<h5 class="mb-0"><i class="bi bi-film"></i> Films Action en stock</h5>
```

### Avec des styles

```html
<!-- Icône colorée -->
<i class="bi bi-film text-primary"></i>

<!-- Icône plus grande -->
<i class="bi bi-film fs-1"></i>

<!-- Icône avec marge -->
<i class="bi bi-film me-2"></i>
```

---

## ?? Catalogue d'icônes alternatives

Si vous voulez changer une icône, voici des alternatives :

### Pour les films
```html
<i class="bi bi-film"></i>              <!-- Pellicule -->
<i class="bi bi-camera-video"></i>      <!-- Caméra vidéo -->
<i class="bi bi-play-circle"></i>       <!-- Bouton play -->
<i class="bi bi-camera-reels"></i>      <!-- Bobines de film -->
```

### Pour les dates/calendriers
```html
<i class="bi bi-calendar-check"></i>    <!-- Calendrier avec coche -->
<i class="bi bi-calendar-event"></i>    <!-- Calendrier avec événement -->
<i class="bi bi-calendar3"></i>         <!-- Calendrier simple -->
<i class="bi bi-clock"></i>             <!-- Horloge -->
```

### Pour les statistiques
```html
<i class="bi bi-bar-chart"></i>         <!-- Graphique à barres -->
<i class="bi bi-graph-up"></i>          <!-- Graphique montant -->
<i class="bi bi-pie-chart"></i>         <!-- Camembert -->
<i class="bi bi-activity"></i>          <!-- Activité -->
```

### Pour les personnes/clients
```html
<i class="bi bi-people-fill"></i>       <!-- Groupe rempli -->
<i class="bi bi-people"></i>            <!-- Groupe contour -->
<i class="bi bi-person-badge"></i>      <!-- Personne avec badge -->
<i class="bi bi-person-vcard"></i>      <!-- Carte de visite -->
```

### Pour les collections/catalogues
```html
<i class="bi bi-collection"></i>        <!-- Collection -->
<i class="bi bi-grid"></i>              <!-- Grille -->
<i class="bi bi-list"></i>              <!-- Liste -->
<i class="bi bi-folder"></i>            <!-- Dossier -->
```

### Pour les classements/trophées
```html
<i class="bi bi-trophy"></i>            <!-- Trophée -->
<i class="bi bi-award"></i>             <!-- Médaille -->
<i class="bi bi-star-fill"></i>         <!-- Étoile remplie -->
<i class="bi bi-gem"></i>               <!-- Diamant -->
```

---

## ?? Personnalisation avancée

### Taille des icônes

```html
<!-- Petite -->
<i class="bi bi-film fs-6"></i>

<!-- Moyenne (par défaut) -->
<i class="bi bi-film"></i>

<!-- Grande -->
<i class="bi bi-film fs-3"></i>

<!-- Très grande -->
<i class="bi bi-film fs-1"></i>

<!-- Taille personnalisée -->
<i class="bi bi-film" style="font-size: 2rem;"></i>
```

### Couleurs

```html
<!-- Couleurs Bootstrap -->
<i class="bi bi-film text-primary"></i>    <!-- Bleu -->
<i class="bi bi-film text-success"></i>    <!-- Vert -->
<i class="bi bi-film text-danger"></i>     <!-- Rouge -->
<i class="bi bi-film text-warning"></i>    <!-- Jaune -->
<i class="bi bi-film text-info"></i>       <!-- Cyan -->
<i class="bi bi-film text-secondary"></i>  <!-- Gris -->

<!-- Couleur personnalisée -->
<i class="bi bi-film" style="color: #ff6b6b;"></i>
```

### Animations CSS

```html
<!-- Icône qui tourne -->
<i class="bi bi-arrow-clockwise" style="animation: spin 2s linear infinite;"></i>

<style>
@keyframes spin {
    from { transform: rotate(0deg); }
    to { transform: rotate(360deg); }
}
</style>
```

---

## ?? Recherche d'icônes

### Site officiel
https://icons.getbootstrap.com/

**Comment rechercher :**
1. Allez sur le site
2. Utilisez la barre de recherche (ex: "movie", "calendar", "people")
3. Cliquez sur une icône pour voir son code
4. Copiez le code : `<i class="bi bi-nom-icone"></i>`

### Catégories populaires
- **Communication** : enveloppes, téléphones, messages
- **Commerce** : paniers, cartes bancaires, sacs
- **Media** : films, musique, images, vidéos
- **UI** : boutons, menus, alertes
- **Files** : fichiers, dossiers, archives

---

## ?? Exemples d'utilisation avancée

### Card avec icône en grand

```html
<div class="card text-center">
    <div class="card-body">
        <i class="bi bi-trophy text-warning" style="font-size: 4rem;"></i>
        <h3 class="mt-3">Top Genres</h3>
        <p>Les genres les plus populaires</p>
    </div>
</div>
```

### Bouton avec icône

```html
<button class="btn btn-primary">
    <i class="bi bi-download me-2"></i>
    Télécharger
</button>
```

### Liste avec icônes

```html
<ul class="list-unstyled">
    <li><i class="bi bi-check-circle text-success me-2"></i> Terminé</li>
    <li><i class="bi bi-clock text-warning me-2"></i> En cours</li>
    <li><i class="bi bi-x-circle text-danger me-2"></i> Annulé</li>
</ul>
```

### Badge avec icône

```html
<span class="badge bg-primary">
    <i class="bi bi-bell"></i> 5 notifications
</span>
```

---

## ? Alternative : Font Awesome

Si vous préférez **Font Awesome** (plus populaire) :

### Installation
```html
<!-- Dans _Layout.cshtml -->
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">
```

### Syntaxe
```html
<i class="fas fa-film"></i>              <!-- Solid -->
<i class="far fa-calendar"></i>          <!-- Regular -->
<i class="fab fa-twitter"></i>           <!-- Brands -->
```

### Équivalents

| Bootstrap Icons | Font Awesome |
|----------------|--------------|
| `bi-film` | `fas fa-film` |
| `bi-calendar-check` | `fas fa-calendar-check` |
| `bi-bar-chart` | `fas fa-chart-bar` |
| `bi-people-fill` | `fas fa-users` |
| `bi-collection` | `fas fa-layer-group` |
| `bi-trophy` | `fas fa-trophy` |

---

## ?? Comparaison des bibliothèques d'icônes

| Bibliothèque | Nombre d'icônes | Taille | Popularité |
|--------------|-----------------|--------|-----------|
| Bootstrap Icons | 2000+ | Légère | ???? |
| Font Awesome | 2000+ | Moyenne | ????? |
| Material Icons | 1000+ | Légère | ???? |
| Feather Icons | 280+ | Très légère | ??? |

---

## ? Checklist de vérification

- [x] Bootstrap Icons CDN ajouté dans `_Layout.cshtml`
- [x] Tous les émojis remplacés par des icônes
- [x] Icônes s'affichent correctement dans tous les navigateurs
- [x] Build réussi sans erreurs
- [x] Design cohérent avec Bootstrap

---

## ?? Ressources

- **Bootstrap Icons officiel** : https://icons.getbootstrap.com/
- **Documentation** : https://getbootstrap.com/docs/5.3/extend/icons/
- **Font Awesome** : https://fontawesome.com/
- **Cheatsheet Bootstrap Icons** : https://icons.getbootstrap.com/icons/

---

**Vos icônes s'affichent maintenant correctement dans tous les navigateurs ! ?**
