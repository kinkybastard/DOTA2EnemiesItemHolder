[EN](https://github.com/kinkybastard/DOTA2EnemiesItemHolder/blob/master/README.md) | [RU](https://github.com/kinkybastard/DOTA2EnemiesItemHolder/blob/master/README_RU.md)

# DOTA2EnemiesItemHolder
This application scans the contents of opponents' inventories and stores the items it finds. To the right of each hero's entry, there is a timer that shows how much time has elapsed since the last scan.

The application was created to encourage closer attention to opponents' item builds and to provide a convenient way to keep track of them.

## **Warning**
This program will only be visible in-game if the "Display mode" graphics setting is set to **"Borderless Window."** If the game is launched in "Fullscreen" mode, the app will be obscured.

Try enabling V-Sync if you are getting low FPS with it on.

## Preview
https://github.com/user-attachments/assets/b70baa55-f50f-4ec1-b13a-744e517ba198

https://github.com/user-attachments/assets/08280821-398c-4233-b82b-a985e3bd8c6c

## Requirements
.NET 10 must be installed on your PC. [Download link](https://dotnet.microsoft.com/ru-ru/download/dotnet/10.0)

If you do not want to download .NET 10, use the "self-contained-win-x64" version of the application.

Dota 2 should run at a 16:9 resolution (preferably in 1920x1080).

## How it works
The application includes 3 scanners (which you can view by clicking the "Edit Scanners" button in the "Settings" section, marked with a gear icon):
1. The health scanner detects the color of a character's health bar. If it is red, the application identifies the selected character as an opponent and proceeds; otherwise, it simply ignores them.
2. The ultimate scanner (for the last ability in the list) identifies the hero's name and retrieves the corresponding images for display.
3. The inventory scanner scans images of items and assigns them to the selected opponent.

All reference images are stored in the "IMAGES" folder. You can add or remove files as needed (for example, if a new item is introduced in a game patch).

If you want to revert to the default settings for scanners or the list of heroes, delete the "config.json" or "heroes.json" files, respectively.

## How download
1. Go to [Releases](https://github.com/kinkybastard/DOTA2EnemiesItemHolder/releases).
2. Download win-x64 (without .NET 10) or self-contained-win-x64 (with .NET 10 included)
3. Run app.

## References
[Bootstrap Icons](https://github.com/twbs/icons) | [OpenCVSharp](https://github.com/shimat/opencvsharp?ysclid=mx8uhd37we479500066) | [Cinzel Font](https://fonts.google.com/specimen/Cinzel?preview.script=Latn) | [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
