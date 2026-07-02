# AS_SecureApi

## Vue d'ensemble

Ce dépôt présente une solution pédagogique ASP.NET Core composée de trois projets complémentaires :

- une API sécurisée avec ASP.NET Core,
- une application cliente Blazor WebAssembly pour consommer cette API,
- une bibliothèque réutilisable de sécurité ASP.NET Core qui implémente des mécanismes de protection par middleware.

L’objectif est de montrer comment intégrer des composants de sécurité et de contrôle d’accès dans une application web moderne, tout en conservant une architecture simple et compréhensible.

---

## Structure de la solution

### 1. AS_SecureApi

Projet principal de type API web ASP.NET Core.

Ce projet expose un endpoint de démonstration via le contrôleur WeatherForecast et fournit une base pour tester les mécanismes de sécurité ajoutés par la bibliothèque partagée.

Fonctionnalités principales :
- API REST avec contrôleurs ASP.NET Core
- Documentation OpenAPI
- Intégration de l’interface Scalar pour la visualisation des endpoints
- Exemple d’utilisation d’un middleware personnalisé de sécurité

### 2. ConsumeApi

Projet de type Blazor WebAssembly.

Il sert de client frontal pour consommer l’API. Ce projet est utile pour illustrer la communication entre une interface utilisateur moderne et un backend sécurisé.

Fonctionnalités principales :
- Application client interactive avec Blazor
- Utilisation de HttpClient pour appeler l’API
- Démonstration d’un flux simple de consommation de services web

### 3. Tools.Security.AspNet

Bibliothèque de sécurité réutilisable développée comme composant pédagogique.

Ce projet encapsule plusieurs mécanismes de protection qui peuvent être appliqués à une application ASP.NET Core.

Fonctionnalités principales :
- Middleware de sécurité personnalisable
- Configuration centralisée via un builder d’options
- Gestion du CORS
- Validation de headers HTTP
- Limitation de débit (rate limiting)
- Utilisation d’un cache distribué en mémoire pour suivre les requêtes

---

## Concepts pédagogiques illustrés

Ce projet est conçu pour apprendre les concepts fondamentaux suivants :

### Middleware ASP.NET Core

Le pipeline HTTP est enrichi par un middleware personnalisé qui intercepte les requêtes avant qu’elles n’atteignent les contrôleurs.

Cela permet de :

- contrôler l’accès à l’API,
- vérifier des contraintes métier,
- bloquer des requêtes suspectes ou abusives,
- retourner des réponses HTTP adaptées.

### Injection de dépendances

La bibliothèque de sécurité repose sur le mécanisme d’injection de dépendances natif d’ASP.NET Core.

Les services et options sont enregistrés dans la collection de services, puis injectés dans le middleware au moment de l’exécution.

### CORS

La configuration CORS permet de définir précisément les origines autorisées, les méthodes et les headers acceptés.

Cela renforce la sécurité de l’API en limitant les appels à des clients connus et contrôlés.

### Validation des headers

Le middleware peut exiger la présence de headers spécifiques et vérifier leur contenu via une fonction de validation.

C’est un bon exemple d’authentification simple ou de contrôle de métadonnées de requête.

### Limitation de débit

Le projet intègre un mécanisme de limitation de débit basé sur l’adresse IP source et un cache distribué en mémoire.

Ce mécanisme permet de :

- prévenir les abus ou les attaques de type brute-force,
- limiter le nombre de requêtes par fenêtre de temps,
- retourner un code HTTP 429 lorsqu’une limite est atteinte.

---

## Prérequis

- .NET SDK 10.0 ou version compatible
- Un environnement de développement capable d’exécuter ASP.NET Core

---

## Démarrage rapide

Depuis la racine du dépôt, vous pouvez exécuter les projets avec les commandes suivantes :

```bash
dotnet build
dotnet run --project AS_SecureApi
```

L’API sera alors accessible localement. Le projet Blazor peut être lancé séparément avec :

```bash
dotnet run --project ConsumeApi
```

---

## Exemple de scénario de sécurité

La configuration dans l’API active plusieurs protections :
- activation du middleware de sécurité personnalisé,
- autorisation du CORS pour une origine locale,
- restriction aux méthodes GET,
- limitation de débit à un nombre défini de requêtes par minute,
- blocage temporaire après dépassement de la limite.

Ce scénario illustre une approche progressive de la sécurité applicative, adaptée à un contexte pédagogique.

---

## Ressources complémentaires

Pour aller plus loin sur la limitation de débit dans ASP.NET Core, consultez la documentation officielle Microsoft Learn :

<https://learn.microsoft.com/fr-fr/aspnet/core/performance/rate-limit?view=aspnetcore-10.0>
