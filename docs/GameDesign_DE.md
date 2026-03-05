# Iron Odyssey: Idle Mining

## 1) Spielname + USP
**Spielname:** **Iron Odyssey**  
**USP:** Ein vertikales, einhändig spielbares Idle-Mining-Game mit „Flow-Progression“: Jeder Abschnitt (Schacht → Aufzug → Förderband) hat eigene Engpässe, die der Spieler sichtbar optimiert. Dazu kommen Manager-Skills, faires Rewarded-Ad-System und ein Prestige-System mit dauerhaften Talenten.

---

## 2) Kern-Gameplay-Schleife
1. **Abbau**: Arbeiter fördern Erz pro Sekunde im Schacht.
2. **Transport**: Aufzug transportiert Erz nach oben.
3. **Auslieferung**: Förderband verkauft Erz als Credits.
4. **Investieren**: Upgrades für Worker, Lift, Belt, Automatisierung und neue Schächte.
5. **Skalieren**: Neue Minen/Regionen freischalten.
6. **Meta-Fortschritt**: Prestige für permanente Boni.

### Motivationsschleifen
- **Kurzfristig (10–60s):** Billige Upgrades, sichtbare Zahlen-Sprünge, Popups/Feedback.
- **Mittelfristig (5–20min):** Neue Schächte, Manager, Automatisierungen.
- **Langfristig (Tage/Wochen):** Prestige-Talente, Regionen, seltene Boni, Event-Ziele.

---

## 3) Progression & Balancing (MVP)
- **Startkapital:** 50 Credits
- **Basis-Einkommen:** 1.2 Credits/Sekunde
- **Upgrade-Skalierung:**
  - Worker: Kosten x1.16, Ertrag +22%
  - Lift: Kosten x1.18, Ertrag +18%
  - Belt: Kosten x1.17, Ertrag +20%
- **Bottleneck-System:** Effektive Produktion wird durch kleinste Stufe von Worker/Lift/Belt gebremst.
- **Prestige-Freischaltung:** bei 1e6 Lifetime Credits
- **Prestige-Währung:** „Core Shards“ = `floor(sqrt(lifetimeCredits / 100000))`
- **Permanenter Bonus:** +4% Einkommen pro Shard

### Offline-Einnahmen
- Maximal 8 Stunden offline im MVP.
- Offline-Multiplikator 0.7 (bewusst fair, damit aktiv spielen wertvoll bleibt).

---

## 4) Monetarisierungslogik (fair & optional)
### Rewarded Ads (nur freiwillig)
1. **Income Boost x2 (10 Minuten)**
2. **Instant Cash (120 Sekunden Produktion sofort)**
3. **Event Retry / Bonus Chest (Hook vorbereitet)**

### Guardrails
- Kein erzwungener Ad-Wall.
- Ad-Boni haben Cooldowns.
- Core-Progression bleibt ohne Ads voll spielbar.
- Spätere IAP-Integration möglich (z. B. „No Ads“, Cosmetics, Convenience Packs).

### Technische Trennung
- `IAdProvider` Interface kapselt SDK.
- `MockAdProvider` für Entwicklung.
- Späterer Austausch gegen AdMob-Implementierung ohne Game-Logik-Umbau.

---

## 5) Android UI/UX-Konzept
- **Portrait First** (einhandtauglich), 3 Kernbuttons unten fixiert: Upgrade, Boost, Mine.
- **Tap-Ziele** min. 48dp, Kontrast hoch, Schrift > 14sp.
- **HUD oben:** Credits, Einkommen/s, Prestige, aktiver Boost-Timer.
- **Bottom Sheets statt tiefer Menühierarchie** für schnelle Sessions.
- **Performance:** wenige Canvas-Rebuilds, gepoolte Floating-Texts, Tick-Update 5–10 Hz für UI.

---

## 6) Unity-Projektstruktur
```text
Assets/
  Scripts/
    Core/
      GameManager.cs
      CurrencyFormatter.cs
    Data/
      GameBalanceSO.cs
      UpgradeType.cs
      GameStateData.cs
    Economy/
      MineEconomyService.cs
      PrestigeService.cs
      OfflineEarningsService.cs
    Save/
      SaveSystem.cs
    Monetization/
      IAdProvider.cs
      MockAdProvider.cs
      RewardedAdManager.cs
    UI/
      MainHUDController.cs
```

### Zuständigkeiten
- **GameManager**: Laufender Tick, zentrale Orchestrierung.
- **MineEconomyService**: Einkommen, Upgrades, Kostenformeln.
- **PrestigeService**: Prestige-Berechnung und Reset.
- **SaveSystem**: JSON Save/Load.
- **RewardedAdManager**: Reward-Angebote, Cooldowns, Reward-Ausgabe.
- **MainHUDController**: Touch-Buttons, HUD-Refresh.

---

## 7) MVP-Setup in Unity (kurz)
1. URP oder Built-in, Mobile Template, Android Build Target.
2. `GameBalanceSO` Asset erstellen (`Create/Game/IronOdyssey/Balance`).
3. Leeres GameObject `GameRoot` in Szene, `GameManager` anhängen.
4. Canvas + TextMeshPro Labels + 6 Buttons (3 Upgrades, 2 Ad-Rewards, 1 Prestige).
5. `MainHUDController` referenzieren.
6. Play: Einkommen läuft, Upgrades kaufbar, Save/Load aktiv, Offline-Earnings aktiv, Rewarded Ads via Mock.

