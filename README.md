# ReviveSystem CS2
> Allows players to revive one of their teammates per round by holding “E” on the dead teammate.. (for CounterStrikeSharp)

### 💖 Revive preview
https://github.com/user-attachments/assets/f197f07f-ed26-4580-9e37-e85e86607e06

### ✋ Revive limit
https://github.com/user-attachments/assets/9f2813f7-a885-4289-8593-d2c87a6321d5

## ⚙️ Installation
1. Install [CounterStrike Sharp](https://github.com/roflmuffin/CounterStrikeSharp) and [Metamod:Source](https://www.sourcemm.net/downloads.php/?branch=master).

2. Download [ReviveSystem.zip](https://github.com/wiruwiru/ReviveSystem-CS2/releases) from the releases section.

3. Unzip the archive and upload it to the game server.

4. Start the server and wait for the `config.json` file to be generated.

5. Complete the configuration file with the parameters of your choice.

## 📁 Configuration
The configuration file (`ReviveSystem.json`) will be auto-generated after the first launch.

| Parameter            | Description                                                                                       | Default |
|----------------------|---------------------------------------------------------------------------------------------------|----------|
| `Revive.Button` | Key the player must hold to revive (`Use`, `Reload`, `Attack2`...). Unknown values fall back to `Use`. | **`Use`** |
| `Revive.HoldTime` | Time (in seconds) a player must hold the revive key to complete the revive. | **`15`** |
| `Revive.Range` | Maximum distance between the reviver and the corpse to allow reviving. | **`100.0`** |
| `Revive.MaxPerRound` | Maximum number of revives a player can perform per round. | **`1`** |
| `Revive.SoundRange` | Distance within which alive players of both teams hear that someone is reviving. `0` means only the reviver hears it. | **`0.0`** |
| `Revive.ProgressDisplay` | How the revive progress is shown: `CenterHtml` (center text, needs no addon) or `Panorama` ([panel from your own addon](#-panorama-panel)). Unknown values fall back to `CenterHtml`. | **`CenterHtml`** |
| `Permissions.CanReviveOthersFlag` | Permissions that let a player revive others; having any one of them is enough. Leave empty to allow all players. | **`["@css/vip", "@css/vipplus"]`** |
| `Permissions.CanBeRevivedFlag` | Permissions a dead player needs to be revived; having any one of them is enough. Leave empty to allow reviving any dead teammate. | **`[]`** |
| `EnableDebug` | Prints detailed debug logs to the server console. | **`false`** |

```json
{
  "Revive": {
    "Button": "Use",
    "HoldTime": 15,
    "Range": 100.0,
    "MaxPerRound": 1,
    "SoundRange": 0.0,
    "ProgressDisplay": "CenterHtml"
  },
  "Permissions": {
    "CanReviveOthersFlag": ["@css/vip", "@css/vipplus"],
    "CanBeRevivedFlag": []
  },
  "EnableDebug": false,
  "ConfigVersion": 3
}
```

> Upgrading from 0.1.5-beta or older: the options moved into the `Revive` and `Permissions` sections. Delete the old `ReviveSystem.json` and let the plugin regenerate it.

## 🎨 Panorama panel
With `Revive.ProgressDisplay` set to `Panorama`, the progress is a small card under the crosshair instead of the center text. Players need its files, so you ship them in your own Workshop addon:

1. Copy this repository's `panorama` folder into `<CS2>/content/csgo_addons/<your addon>/`, keeping its structure.
2. Build the addon in the Counter-Strike 2 Workshop Tools and publish it.
3. Mount the addon on your server so players download it when they join, for example with Multi Addon Manager.
4. Set `Revive.ProgressDisplay` to `Panorama` and reload the plugin.

> A player who does not have the addon sees no progress while reviving. The server cannot detect it.

## 📜 Lang Configuration
In the 'lang' folder, you'll find various files. For instance, 'es.json' is designated for the Spanish language. You're welcome to modify this file to better suit your style and language preferences. The language utilized depends on your settings in 'core.json' of CounterStrikeSharp.

## TO-DO  
The list of upcoming tasks and features has been moved to a dedicated file. You can find it here: [TO-DO.md](TODO.md)  

## 💡 Credits
- Thanks to [daffyyyy](https://github.com/daffyyyy) for the respawn function from their plugin [CS2-SimpleAdmin](https://github.com/daffyyyy/CS2-SimpleAdmin), which is used in this project.
- Thanks to [zakriamansoor47](https://github.com/zakriamansoor47) for the beacon function from their plugin [SLAYER_Duel](https://github.com/zakriamansoor47/SLAYER_Duel), which is used in this project.

## 📄 License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.