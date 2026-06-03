# PharmaStock

Application Windows (WPF · .NET 8) de gestion de stock de médicaments pour une
pharmacie. Elle prédit la date d'épuisement du stock à l'aide de la méthode de
**Runge-Kutta d'ordre 4** et alerte en cas de niveau critique.

## Fonctionnalités

- **Tableau de bord** : stock total, stock moyen, nombre de produits critiques et
  graphique des stocks par médicament.
- **Stock** : ajout, modification, suppression et **recherche** de médicaments,
  avec validation des saisies et indication d'état (Bon / Critique / Rupture).
- **Prévision** : simulation de l'évolution du stock jour par jour (Runge-Kutta 4)
  avec détection automatique de la date de rupture et conseil de commande.
- **Alertes** : liste des médicaments sous le seuil avec **quantité conseillée à
  commander**.
- **Paramètres** : statistiques, informations sur la base de données et à propos.

## Architecture

- **MVVM** (CommunityToolkit.Mvvm)
- **Material Design in XAML** pour l'interface
- **LiveChartsCore** pour les graphiques
- **SQLite** (`Microsoft.Data.Sqlite`) — base `pharmacie.db` créée et alimentée
  automatiquement au premier lancement (jeu de démonstration).

## Démarrage

```bash
dotnet build
dotnet run
```

> Nécessite le SDK .NET 8 (ou supérieur) sous Windows.

## Modèle de prévision

Le stock évolue selon : `dStock/dt = réapprovisionnement(t) − demande effective`.
Le réapprovisionnement est ajouté périodiquement (fréquence et quantité saisies par
l'utilisateur), la demande est plafonnée au stock disponible, et le stock ne peut
pas devenir négatif. L'intégration utilise un schéma de Runge-Kutta d'ordre 4 à
pas journalier.
