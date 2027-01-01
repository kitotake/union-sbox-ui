# union-sbox-ui 0.1

Deux systèmes indépendants : notifications (toasts) et compteur de vitesse.

**État : non compilé et non testé en jeu.** Les API ont été vérifiées à la lecture du code source de `Facepunch/sbox-public` (30/12/2026).

## Test
1. Ouvrez le projet dans l’éditeur et vérifiez la console.
2. Dans `scenes/minimal`, créez un GameObject et ajoutez `UnionUIDemo`.
3. Lancez Play. Décochez `ShowSpeedometer` ou `ShowToastsOnStart` pour tester chaque système seul.

## Installation dans un autre projet
Copiez `Code/Core`, `Code/Notifications` et `Code/HUD` dans son dossier `Code/` (`Examples` est facultatif).
Les trois dossiers sont nécessaires, car `UnionUI` sert d’entrée aux deux systèmes.
Les fichiers `.scss` restent à côté des `.razor` : le moteur les charge de là, pas d’un dossier `UI/` à la racine.

## API (`using Union;`)
```csharp
UnionUI.Notify( "OBJECTIVE COMPLETED", "Secure the perimeter", ToastType.Success );
var t = UnionUI.Notify( "Téléchargement", "Carte", progress: 0f, duration: 10f );
if ( t != null ) t.Progress = 0.5f;

// À appeler quand les valeurs changent, côté conducteur uniquement
UnionUI.SetVehicle( speedKmh, rpm, fuel01, maxRpm: 8000f ); // fuel null = jauge cachée
UnionUI.HideVehicle();                                      // en quittant le véhicule

UIConfig.ToastPosition = ToastPosition.BottomRight;
UIConfig.ToastDuration = 5f;
UIConfig.MaxToasts = 4;
```

Depuis le serveur, envoyez la notification au client avec un RPC, par exemple :
```csharp
[Rpc.Owner]
void TellOwner( string title, string text ) => UnionUI.Notify( title, text );
```

Vitesse : une unité s&box vaut un pouce, donc `kmh = velocity.Length * 0.09144f`.
