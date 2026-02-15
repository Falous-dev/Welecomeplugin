# Welcome Plugin - SCP:SL

Plugin pour SCP: Secret Laboratory utilisant Exiled qui envoie un message de bienvenue privé aux joueurs qui rejoignent le serveur.

### ⚠️ Clause de non-responsabilité
Ce projet est fourni "tel quel", sans aucune garantie, explicite ou implicite.

L’auteur (falous-dev) ne peut être tenu responsable des dommages, pertes de données, erreurs, pannes ou tout autre problème résultant de l’utilisation, de la mauvaise utilisation ou de la modification de ce code.

En utilisant ce projet, vous acceptez l’entière responsabilité de son usage. En cas de problème, cela relève de votre propre responsabilité.

Aucune assistance, garantie de fonctionnement, ni obligation de correction n’est fournie.

## Fonctionnalités

- Envoie un broadcast privé à chaque joueur qui rejoint
- Message personnalisable via la configuration
- Durée d'affichage configurable

## Installation

1. Compilez le plugin
2. Placez le fichier `.dll` compilé dans le dossier `PluginAPI/plugins/(port)` de votre serveur
3. Redémarrez le serveur

## Configuration

Le fichier de configuration sera généré automatiquement dans `PluginAPI/plugins/(port)/WelcomePlugin/config.yml`

Vous pouvez modifier:
- `WelcomeMessage`: Le message à afficher (supporte les couleurs HTML)
- `Duration`: La durée d'affichage en secondes (par défaut: 10)

## Exemple de configuration

```yaml
WelcomeMessage: "<color=yellow>Bienvenue sur notre serveur !</color>\n<color=cyan>Bon jeu et respecte les règles.</color>"
Duration: 10
```

## Couleurs disponibles

Vous pouvez utiliser les balises HTML pour colorer votre message:
- `<color=red>Texte rouge</color>`
- `<color=yellow>Texte jaune</color>`
- `<color=green>Texte vert</color>`
- `<color=cyan>Texte cyan</color>`
- `<color=blue>Texte bleu</color>`

## Compilation

```bash
dotnet build
```

Assurez-vous d'avoir les DLL de référence dans le dossier approprié avant de compiler.
