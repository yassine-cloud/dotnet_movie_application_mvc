# Guide de Démarrage Rapide

## ?? Étapes pour démarrer l'application

### 1. Vérifier la base de données

Assurez-vous que votre chaîne de connexion dans `appsettings.json` est correcte :

```json
{
  "ConnectionStrings": {
    "MovieApplicationDatabase": "votre_chaine_de_connexion"
  }
}
```

### 2. Créer/Mettre à jour la base de données

Les migrations seront appliquées automatiquement au démarrage grâce à cette ligne dans `Program.cs` :

```csharp
db.Database.Migrate();
```

**OU** vous pouvez les appliquer manuellement :

```bash
dotnet ef database update
```

### 3. Ajouter un Genre (Important!)

Avant que le seed data fonctionne, vous devez avoir au moins un genre dans votre base de données avec l'ID spécifié dans `Movies.Json` :

```sql
INSERT INTO Genre (Id, Name) 
VALUES ('14468504-d7d1-4be9-a946-129142cdd4bd', 'Action');
```

**OU** modifiez `Movies.Json` pour utiliser un `GenreId` qui existe déjà dans votre base.

### 4. Lancer l'application

```bash
dotnet run
```

OU appuyez sur F5 dans Visual Studio.

### 5. Vérifier que tout fonctionne

#### Test du Seed Data :
1. Allez sur `/Movies` dans votre navigateur
2. Vous devriez voir "Movie 1" et "Movie 2" (si la table était vide au démarrage)

#### Test de l'Audit Log :
1. Allez sur `/Customers/Create`
2. Créez un nouveau client
3. Ouvrez votre base de données MySQL
4. Exécutez : `SELECT * FROM AuditLog ORDER BY Date DESC`
5. Vous devriez voir l'enregistrement de la création du client

#### Test de l'Upload d'Image :
1. Allez sur `/Movies/Create`
2. Remplissez le formulaire et ajoutez une image
3. Vérifiez que l'image est sauvegardée dans `wwwroot/images`

## ?? Résolution de problèmes courants

### Erreur : "Cannot add or update a child row: a foreign key constraint fails"

**Solution** : Le `GenreId` dans `Movies.Json` n'existe pas dans la table `Genre`.
- Créez le genre correspondant dans la base de données
- OU modifiez `Movies.Json` avec un `GenreId` valide

### Erreur : "Duplicate entry '1' for key 'PRIMARY'"

**Solution** : Les films avec ID 1 et 2 existent déjà.
- Le seed data ne s'exécute que si la table est vide
- C'est normal et attendu si vous relancez l'application

### Le fichier Movies.Json n'est pas trouvé

**Solution** : Vérifiez que le fichier est copié dans le dossier de sortie.
- Dans `MovieApplication.csproj`, vous devriez avoir :
```xml
<ItemGroup>
  <None Update="Movies.Json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

### L'Audit Log ne fonctionne pas

**Solution** : Vérifiez que :
1. L'intercepteur est enregistré dans `Program.cs` : `builder.Services.AddSingleton<AuditLogInterceptor>();`
2. La table `AuditLog` existe dans la base de données
3. Vous appelez bien `SaveChanges()` ou `SaveChangesAsync()`

## ?? Requêtes SQL utiles

### Voir tous les audit logs
```sql
SELECT * FROM AuditLog ORDER BY Date DESC;
```

### Voir les audit logs d'une table spécifique
```sql
SELECT * FROM AuditLog WHERE TableName = 'Customer' ORDER BY Date DESC;
```

### Voir uniquement les modifications (pas les ajouts/suppressions)
```sql
SELECT * FROM AuditLog WHERE Action = 'Modified' ORDER BY Date DESC;
```

### Voir les audit logs d'une entité spécifique
```sql
SELECT * FROM AuditLog WHERE TableName = 'Customer' AND EntityKey = '5' ORDER BY Date DESC;
```

### Nettoyer les anciens logs (plus de 30 jours)
```sql
DELETE FROM AuditLog WHERE Date < DATE_SUB(NOW(), INTERVAL 30 DAY);
```

## ?? Prochaines étapes

1. ? **Test complet** : Testez toutes les fonctionnalités (Create, Edit, Delete)
2. ? **Documentation** : Lisez `EXPLICATION_AUDIT_SEED.md` pour comprendre le code
3. ? **Personnalisation** : Adaptez le seed data à vos besoins
4. ? **Interface** : Créez une page pour consulter les audit logs
5. ? **Sécurité** : Ajoutez l'authentification pour protéger les données sensibles

## ?? Besoin d'aide ?

Si vous rencontrez des problèmes :
1. Consultez `EXPLICATION_AUDIT_SEED.md` pour les détails techniques
2. Consultez `RESUME_MODIFICATIONS.md` pour la liste complète des changements
3. Vérifiez les logs de l'application dans la console
4. Vérifiez les logs de la base de données MySQL

---

**Bon développement ! ??**
