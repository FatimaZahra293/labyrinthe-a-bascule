# 🎮 Labyrinthe à bascule

## 📌 Présentation

**Labyrinthe à bascule** est un jeu vidéo 3D développé avec Unity et C#.

Le joueur doit guider une bille à travers différents labyrinthes en inclinant un plateau, éviter les trous et atteindre la zone d'arrivée de chaque niveau.

Le jeu propose trois niveaux de difficulté progressive, avec un système de chronométrage, de checkpoints et de sauvegarde des meilleurs temps.

## ✨ Fonctionnalités

- Menu principal avec bouton Jouer.
- Sélection des niveaux.
- Trois niveaux de difficulté progressive.
- Inclinaison du plateau pour contrôler la bille.
- Détection des trous et gestion des chutes.
- Système de checkpoints et de réapparition.
- Chronomètre individuel pour chaque niveau.
- Menu Pause avec trois options : Reprendre, Recommencer et Retour au menu.
- Déblocage progressif des niveaux.
- Sauvegarde des meilleurs temps.
- Écran final avec message de félicitations et récapitulatif des temps réalisés dans les trois niveaux.

## 🎮 Commandes

| Commande | Action |
|---|---|
| Flèche haut (↑) | Incliner le plateau vers l'avant |
| Flèche bas (↓) | Incliner le plateau vers l'arrière |
| Flèche gauche (←) | Incliner le plateau vers la gauche |
| Flèche droite (→) | Incliner le plateau vers la droite |
| Bouton Pause (interface) | Mettre le jeu en pause |

## 🕹️ Comment jouer ?

1. Lancer le jeu et cliquer sur **Jouer**.
2. Sélectionner un niveau débloqué.
3. Utiliser les quatre flèches du clavier pour incliner le plateau et guider la bille.
4. Éviter les trous et atteindre la zone d'arrivée.
5. Utiliser les checkpoints pour réapparaître au dernier point de contrôle après une chute.
6. Cliquer sur le bouton **Pause** pour suspendre la partie. Trois options sont disponibles :
   - **Reprendre** : continuer la partie.
   - **Recommencer** : relancer le niveau depuis le début.
   - **Retour au menu** : revenir au menu principal.
7. Terminer les trois niveaux pour afficher l'écran final avec un message de félicitations et les temps réalisés dans chaque niveau.

## 🛠️ Technologies utilisées

- **Moteur de jeu :** Unity
- **Langage de programmation :** C#
- **Environnement de développement :** Visual Studio Code
- **Gestion de versions :** Git et GitHub

## 📁 Structure du projet

```text
LabyrintheABascule/
├── Assets/
│   ├── Materials/
│   ├── Scenes/
│   ├── Scripts/
│   └── UI/
├── Packages/
├── ProjectSettings/
└── .gitignore
```

## 🚀 Installation et lancement

1. Cloner le dépôt GitHub :

   ```bash
   git clone https://github.com/FatimaZahra293/labyrinthe-a-bascule.git
   ```

2. Ouvrir **Unity Hub**.
3. Cliquer sur **Add Project**.
4. Sélectionner le dossier `LabyrintheABascule`.
5. Ouvrir le projet avec une version compatible de Unity.
6. Ouvrir la scène `Menu` et lancer le jeu.
