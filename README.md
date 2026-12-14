<div align="center">

# 🛡️ The Last Guardian
### *Vortex Makers — (nom de code : Protect your village)*

![Présentation](Assets/_Game/UIs/Images/The_Last_Guardian_Presentation.jpg)

**Un action-RPG top-down sur Android où le dernier gardien d'un village doit repousser des vagues d'ennemis grâce à ses poings et à la magie ancestrale.**

![Version](https://img.shields.io/badge/Version-1.1.0-blue?style=flat-square)
![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-black?style=flat-square&logo=unity)
![Platform](https://img.shields.io/badge/Plateforme-Android%20(API%2022%2B)-3DDC84?style=flat-square&logo=android&logoColor=white)
![Backend](https://img.shields.io/badge/Scripting-IL2CPP%20(ARMv7%2FARM64)-orange?style=flat-square)
![Package](https://img.shields.io/badge/Package-com.vortexmakers.thelastguardian-informational?style=flat-square)

🏆 *Projet primé lors de compétitions — préparé pour la publication Google Play Store (v1.1.0) et en cours d'évolution vers une version commerciale complète.*

[Page itch.io](https://vortex-makers.itch.io/the-last-guardian) · [Dépôt GitHub](https://github.com/CamatoDev/Vortex-Makers) · [Auteur (@CamatoDev)](https://github.com/CamatoDev)

</div>

---

## 🎬 Aperçu du jeu

<div align="center">

<video controls src="Assets/_Game/UIs/Vidéo/The Last Guardian 1.mp4" title="Vidéo Démo"></video>

| Vue des ennemis | Interface en jeu | Vue d'ensemble du village |
|:---:|:---:|:---:|
| ![Ennemis](Assets/_Game/UIs/Images/Ennemis.png) | ![Niveau](Assets/_Game/UIs/Images/Level.png) | ![Village](Assets/_Game/UIs/Images/Village.png) |

</div>

---

## 📖 Sommaire

- [Concept du jeu](#-concept-du-jeu)
- [Piliers de conception](#-piliers-de-conception)
- [Fonctionnalités actuelles](#-fonctionnalités-actuelles)
- [Architecture technique du projet](#-architecture-technique-du-projet)
- [Configuration Release & Builds](#-configuration-release--builds)
- [Installation & Démo](#-installation--démo)
- [Environnement technique & Assets](#-environnement-technique--assets)
- [Avancement & Roadmap](#-avancement--roadmap)
- [FAQ](#-faq)
- [Auteur](#-auteur)

---

## 🎮 Concept du jeu

Le joueur incarne **Kengne**, le dernier gardien, détenteur de techniques de combat à mains nues et de sorts ancestraux, chargé de protéger son village contre des vagues d'ennemis venus l'envahir.

En vue **top-down**, le joueur explore une arène entourant le village et doit contenir chaque vague avant qu'un seul assaillant ne franchisse les limites du village — synonyme de défaite immédiate.

Le gameplay repose sur un équilibre permanent entre :
- **la vie**, qui conditionne la survie du gardien ;
- **l'énergie spirituelle (mana)**, qui alimente les compétences à distance ;
- **le positionnement tactique**, entre pression offensive au front et repli dans la zone refuge du village pour se régénérer.

---

## 🧱 Piliers de conception

| Pilier | Description |
|---|---|
| **Combat hybride poings & magie** | Corps-à-corps à mains nues rapide avec verrouillage automatique de cible et deux sorts spirituels complémentaires (monocible guidé et explosion de zone). |
| **Défense de zone** | Une frontière circulaire protège le village ; si un ennemi la pénètre, la partie est perdue. |
| **Vagues progressives** | Les assaillants arrivent par vagues configurables depuis 3 points d'apparition, avec phases de répit chronométrées entre les vagues. |
| **Ancrage culturel** | Identité sonore (kalimba, chœurs, djembés) et bonus ramassables inspirés de symboles culturels camerounais. |

---

## ⚔️ Fonctionnalités actuelles

### Déplacement, personnage & combat au corps-à-corps
- **Nouveau modèle 3D de Kengne**, le héros (`Kengne_warrior_model.prefab`), intégré à travers l'ensemble des niveaux et du tutoriel.
- Déplacement fluide au **joystick virtuel** (`FixedJoystick`) avec rotation dans la direction de déplacement et suivi caméra sur les axes X/Z.
- **Ciblage automatique** de l'ennemi le plus proche dans le rayon de détection (`CharacterMotor.cs`) et verrouillage progressif de l'orientation du joueur vers sa cible.
- **Attaque au corps-à-corps** déclenchée par bouton dédié, basée sur un raycast frontal avec cooldown anti-spam.

### Magie & compétences spirituelles
- **Tir spirituel** (`SpiritualShot`) : projectile à tête chercheuse verrouillé sur la cible actuelle (coût : `5` mana, cooldown : `1,8 s`).
- **Explosion spirituelle** (`SpiritualExplosion`) : projectile déclenchant une onde de dégâts de zone (AoE) dans un rayon d'impact (coût : `15` mana, cooldown : `2,8 s`).
- Désactivation temporaire visuelle/interactive des boutons pendant la recharge.

### Vie, armure & zone refuge du village
- Barres de **vie** et de **mana** en temps réel (`Player.cs`), prise en compte de la statistique d'armure dans le calcul des dégâts subis et séquence de mort dédiée.
- **Zone refuge du village** (`VillageBoostEffect.cs`) : régénère progressivement la vie et l'énergie spirituelle lorsque le joueur se trouve à l'intérieur du périmètre.
- **État critique** (`GameManager.cs`) : alerte visuelle et basculement de l'ambiance sonore lorsque les points de vie passent sous `30`.

### Intelligence artificielle & système de vagues
- **IA NavMesh** (`EnemyAi.cs`) pour deux archétypes d'ennemis (`Skeleton` et `Le Gozomorh`) :
  - hors portée de poursuite (ou joueur vaincu) → progression vers le village ;
  - à portée de poursuite → chasse active du joueur ;
  - à portée d'attaque → frappe périodique avec animation, audio et dégâts.
- **Orchestration des vagues** (`EnemySpawn.cs` + `Wave.cs`) : apparition répartie sur **3 points de spawn**, minuteur inter-vagues, et déclenchement automatique de la victoire lorsque toutes les vagues sont éliminées.

### Bonus culturels ramassables & guidage visuel
- **Apparition aléatoire** dans la zone définie (`SpawnBoost.cs`) avec animation de pulsation fluide via **DOTween** :
  - **Grappes de noix de cola** (`walnut_cluster.prefab` / `HealtBoost.cs`) : restaure `+20` points de vie.
  - **Cauris** (`cowrie_shell.prefab` / `SpiritualBoost.cs`) : restaure `+30` points d'énergie spirituelle.
  - **Pendentif amulette** (`decorative_horn_pendant.prefab` / `PowerBoost.cs`) : multiplie les dégâts (`x2`) physiques et spirituels.
- **Nouvelle flèche directionnelle 3D** (`Directional Arrow.prefab` / `ObjectifDirection.cs`) suivant le joueur pour indiquer en permanence la direction de l'ennemi le plus proche.

### Audio, menus, tutoriel & niveaux
- **Bande-son originale** : thème mystique/héroïque pour les menus et thème tribal frénétique (djembés) pour les niveaux.
- **Musique continue de menu** (`MenuMusicManager.cs`) : singleton `DontDestroyOnLoad` avec protection anti-doublon et arrêt propre (`StopMusic()`) à l'entrée en niveau.
- **4 niveaux jouables** (`Level 01` à `Level 04`) avec déverrouillage progressif sauvegardé (`LevelSelector.cs`).
- **Guide interactif en 7 étapes** (`GameGuide 0` à `GameGuide 6`), menu principal avec pseudo joueur via clavier tactile natif (`MainMenu.cs`), options audio synchronisées, menu pause (`PauseMenu.cs` / `PauseOption.cs`), écrans de victoire/défaite et transitions en fondu (`SceneFader.cs`).
- **Habillage release** : icône officielle (`Icon.jpeg`), logo (`Logo-removebg-preview.png`) et écran de démarrage (`Splash Screen.jpeg`).

---

## 🗂️ Architecture technique du projet

Les scripts métier se trouvent dans `Assets/_Game/Script/` (21 scripts C#) :

<details>
<summary><strong>🎮 Gameplay — Joueur, Combat & Guidage</strong></summary>

| Script | Rôle |
|---|---|
| `CharacterMotor.cs` | Déplacement joystick, ciblage automatique, attaque au corps-à-corps, suivi caméra |
| `Player.cs` | Vie, mana, dégâts, armure, mort, HUD en jeu (barres, pseudo, compteur de kills) |
| `SpiritualSkill.cs` | Lancement des sorts (`SpiritualShot`, `SpiritualExplosion`), coût en mana et cooldowns (`1,8 s` / `2,8 s`) |
| `SpiritBaall.cs` | Comportement du projectile magique (poursuite de cible, dégâts directs ou AoE) |
| `ObjectifDirection.cs` | Flèche directionnelle 3D pointant vers l'ennemi le plus proche |

</details>

<details>
<summary><strong>👹 Gameplay — Ennemis, Vagues & Règles du niveau</strong></summary>

| Script | Rôle |
|---|---|
| `EnemyAi.cs` | Comportement IA via `NavMeshAgent` (marche vers le village / poursuite joueur / attaque) |
| `EnemySpawn.cs` | Orchestration des vagues, 3 points de spawn, décompte des ennemis vivants et minuteur |
| `Wave.cs` | Définition sérialisable d'une vague (préfab ennemi, quantité, cadence) |
| `GameManager.cs` | Surveillance des frontières du village (défaite), victoire, gestion de l'état critique |
| `VillageBoostEffect.cs` | Zone refuge régénérant progressivement la vie et le mana autour du village |

</details>

<details>
<summary><strong>🎁 Bonus & Objets ramassables</strong></summary>

| Script | Rôle |
|---|---|
| `HealtBoost.cs` | Restauration de vie (`+20`) avec animation DOTween (`walnut_cluster`) |
| `SpiritualBoost.cs` | Restauration d'énergie spirituelle (`+30`) avec animation DOTween (`cowrie_shell`) |
| `PowerBoost.cs` | Multiplication temporaire/de puissance des dégâts (`x2`) (`decorative_horn_pendant`) |
| `SpawnBoost.cs` | Apparition périodique et aléatoire d'un bonus dans une zone définie |

</details>

<details>
<summary><strong>🎵 Audio, Menus & Navigation</strong></summary>

| Script | Rôle |
|---|---|
| `MenuMusicManager.cs` | Singleton `DontDestroyOnLoad` pour la musique continue des menus et `StopMusic()` au lancement d'un niveau |
| `MainMenu.cs` | Menu principal (jouer, options volume, guide, pseudo tactile, quitter) |
| `LevelSelector.cs` | Sélection des 4 niveaux et déverrouillage progressif via `PlayerPrefs` |
| `PauseMenu.cs` / `PauseOption.cs` | Pause (`Time.timeScale`) et réglages audio en partie |
| `CompleteLevel.cs` / `GameOver.cs` | Écrans de fin de niveau (victoire / défaite, kills, déverrouillage niveau suivant) |
| `SceneFader.cs` | Transitions en fondu entre scènes |
| `SwitchPage.cs` | Navigation entre les pages du guide (`GameGuide 0` → `GameGuide 6`) |

</details>

### Scènes actives dans le build (`ProjectSettings/EditorBuildSettings.asset`)
`MainMenu` → `GameGuide 0` à `GameGuide 6` → `LevelSelector` → `Level 01`, `Level 02`, `Level 03`, `Level 04` (13 scènes).

---

## 📦 Configuration Release & Builds

La configuration Android a été préparée pour la distribution sur **Google Play Store** :

| Paramètre | Valeur actuelle |
|---|---|
| **Studio / Éditeur** | `Vortex Makers` |
| **Application ID (Android)** | `com.vortexmakers.thelastguardian` |
| **Version (`bundleVersion`)** | `1.1.0` |
| **Version Code (`AndroidBundleVersionCode`)** | `2` |
| **Min SDK** | Android 5.1 (`API 22`) |
| **Scripting Backend** | `IL2CPP` |
| **Architectures cibles** | `ARMv7` + `ARM64` (`AndroidTargetArchitectures: 3`) |
| **Signature** | Keystore release configuré |

Artefacts présents dans le dossier `Build/` :
- `Build/TheLastGuardian_v1.1.0.aab` *(build Play Store le plus récent)*
- `Build/TheLastGuardian_v1.0.0.aab`
- `Build/The Last Gardien.apk` *(APK de test / itch.io)*

---

## 🚀 Installation & Démo

### Android (APK via itch.io)
Le prototype jouable est également distribué sur itch.io :

👉 **[The Last Guardian sur itch.io](https://vortex-makers.itch.io/the-last-guardian)**

1. Télécharger l'APK depuis la page itch.io (ou utiliser `Build/The Last Gardien.apk`).
2. Installer l'APK sur un smartphone Android (API 22+).
3. Ouvrir l'application, consulter le **Guide** depuis le menu principal et ajuster les **Options**, puis lancer le premier niveau.

### Ouverture dans Unity
1. Cloner le dépôt et ouvrir le dossier avec **Unity 2022.3.62f3**.
2. Vérifier que la cible de build dans *Build Settings* est réglée sur **Android**.
3. Ouvrir `Assets/_Game/Scenes/MainMenu.unity` pour tester le flux complet.

---

## 🛠️ Environnement technique & Assets

- **Moteur** : Unity `2022.3.62f3` (64-bit)
- **Langage** : C#
- **Plateforme cible** : Android
- **Packages clés** (`Packages/manifest.json`) : `com.unity.ai.navigation` (`1.1.6`), `com.unity.ugui` (`1.0.0`), `com.unity.textmeshpro` (`3.0.7`), `com.unity.2d.sprite` (`1.0.0`), `com.unity.mobile.notifications` (`2.4.0`), `com.unity.mobile.android-logcat` (`1.4.5`)
- **Plugins** : **DOTween** (`Assets/Plugins/Demigiant/DOTween`)

<details>
<summary><strong>🔗 Packs d'assets utilisés</strong></summary>

| Catégorie | Ressource |
|---|---|
| Interface (UI) | [Marklight](https://assetstore.unity.com/packages/tools/gui/marklight-37466) |
| Joystick virtuel | [Joystick Pack](https://assetstore.unity.com/packages/tools/input-management/joystick-pack-107631) |
| Personnages & Modèles | Héros **Kengne** (`Kengne_warrior_model`) + [Modular Character Fantasy RPG](https://assetstore.unity.com/packages/3d/characters/humanoids/humans/free-modular-character-fantasy-rpg-human-male-228952) |
| Monstres | [Golem Monster](https://assetstore.unity.com/packages/3d/characters/creatures/golemmonster-33260) · [Fantasy Monster Skeleton](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy-monster-skeleton-35635) |
| Environnement | [Yughues Free Ground Materials](https://assetstore.unity.com/packages/2d/textures-materials/floors/yughues-free-ground-materials-13001) · [House Pack](https://assetstore.unity.com/packages/3d/environments/house-pack-35346) · [Mobile Tree Package](https://assetstore.unity.com/packages/3d/vegetation/trees/mobile-tree-package-18866) · [Rock Package](https://assetstore.unity.com/packages/3d/props/exterior/rock-package-118182) · [Low Poly Barriers Pack](https://assetstore.unity.com/packages/3d/props/exterior/low-poly-barriers-pack-free-201810) |

</details>

---

## 🧭 Avancement & Roadmap

### Réalisations récentes (jusqu'à la v1.1.0)
- [x] **Bande-son originale et système de musique dynamique** — thèmes menu et jeu dédiés avec transition sans chevauchement (`MenuMusicManager`).
- [x] **Design culturel des bonus** — noix de cola (`walnut_cluster`), cauris (`cowrie_shell`) et pendentif amulette (`decorative_horn_pendant`) avec animations DOTween et équilibrage.
- [x] **Nouveau modèle du personnage principal et flèche 3D** — intégration de `Kengne_warrior_model` et de `Directional Arrow`.
- [x] **4 niveaux complets + guide + build Google Play** — scènes `Level 01` à `Level 04`, tutoriel `GameGuide 0–6`, splash/icône/logo et configuration `.aab` signée (`v1.1.0`).

### Prochaines étapes (passage du prototype au jeu complet)
- [ ] **Architecture du village & direction artistique** — approfondir l'identité architecturale locale (inspirée du patrimoine bâti camerounais) et enrichir l'agencement des décors.
- [ ] **Diversification du bestiaire & combats de boss** — nouveaux archétypes d'ennemis (à distance, rapides, invocateurs, briseurs de défense) et boss de fin de chapitre.
- [ ] **Système de progression & boutique** — monnaie en jeu, étoiles par niveau, amélioration des statistiques et des sorts (poings, corps, esprit, village).
- [ ] **Personnages jouables** — de nouveaux personnages à débloquer, en plus de Kengne, plutôt que de simples changements de tenue.
- [ ] **Rétention & rejouabilité** — notation par étoiles, mode Survie/Infini, quêtes quotidiennes, succès et classements.
- [ ] **Nouveaux chapitres et environnements** — extension au-delà des 4 premiers niveaux avec variations climatiques/biomes et modificateurs de vagues.

---

## ❓ FAQ

#### Le jeu est-il jouable hors ligne ?
Oui, le jeu est entièrement jouable hors ligne : aucune connexion Internet n'est requise pendant les parties.

#### Sur quels appareils le jeu est-il ciblé ?
Le jeu est conçu et testé pour **Android** (API 22+ / Android 5.1 et supérieur, architectures `ARMv7` et `ARM64`).

---

## 👤 Auteur

- **Marco Tomba** — [@CamatoDev](https://github.com/CamatoDev) · *Vortex Makers*
