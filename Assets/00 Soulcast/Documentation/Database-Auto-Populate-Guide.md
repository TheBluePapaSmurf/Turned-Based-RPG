# Database Auto-Populate - Quick Guide

## 🚀 Snel Starten

### Stap 1: Open Tool
```
Menu: Soul Casters → Database → Auto-Populate Databases
```

### Stap 2: Check Instellingen

Het tool detecteert automatisch:
- ✅ MonsterDatabase.asset
- ✅ RuneDatabase.asset  
- ✅ MaterialDatabase.asset

En scant deze folders:
- `Assets/00 Soulcast/Data/Monsters`
- `Assets/00 Soulcast/Data/Runes`
- `Assets/00 Soulcast/Data/Materials`

### Stap 3: Populate!

Klik **"Populate All Databases"** → Klaar!

Console output:
```
Monster Database populated with 15 monsters
Rune Database populated with 700 runes
Material Database populated with 45 materials
```

---

## ⚙️ Geavanceerde Opties

### Individuele Databases Vullen

Je kunt ook per database vullen:
- **Populate Monster Database** → Alleen monsters
- **Populate Rune Database** → Alleen runes
- **Populate Material Database** → Alleen materials

### Custom Folder Paths

Wijzig de folder paths als je assets elders staan:
```
Folder Path: Assets/MyCustomFolder/Runes
```

---

## 📊 Verwacht Resultaat

### Voor: Lege Database
```
RuneDatabase.asset
└── All Runes: [] (0 items)
```

### Na: Gevulde Database
```
RuneDatabase.asset
└── All Runes: [700 items]
    ├── Blade_Slot1_SPD_ATK
    ├── Blade_Slot2_SPD_ATK
    ├── Blade_Slot3_SPD_ATK
    ├── ...
    └── Swift_Slot6_SPD_HP
```

---

## 🔄 Wanneer Gebruiken?

### Initial Setup
- **Eenmalig** na het aanmaken van databases
- Vult alle bestaande content in

### Na Nieuwe Content
- Voeg nieuwe MonsterData assets toe
- Run tool opnieuw → Database update!

### After Reorganization
- Assets verplaatst naar nieuwe folders?
- Pas folder paths aan en run tool

---

## 🆚 Verschil met Context Menu

### Context Menu "Refresh List"
```
Rechtermuisknop op MonsterDatabase → Refresh Monster List
```
- ✅ Ingebouwd in database
- ❌ Scant HELE project (langzaam)
- ❌ Moet per database

### Auto-Populate Tool (Nieuw!)
```
Soul Casters → Database → Auto-Populate Databases
```
- ✅ Scant alleen opgegeven folders (snel!)
- ✅ Batch alle databases tegelijk
- ✅ Preview count
- ✅ Customizable paths

**Aanbeveling:** Gebruik Auto-Populate Tool voor 700+ assets!

---

## 🐛 Troubleshooting

### "Found: 0 assets"

**Oorzaak:** Folder path klopt niet

**Oplossing:**
1. Check of folder bestaat in Project window
2. Verifieer spelling: `Assets/00 Soulcast/Data/Runes`
3. Let op hoofdletters!

### "Database is not assigned"

**Oorzaak:** Database asset niet gevonden

**Oplossing:**
1. Maak database aan: `Create → Soul Casters → Database → ...`
2. Sla op in `/Assets/00 Soulcast/Data/`
3. Heropen tool (auto-detect)

### "Type mismatch"

**Oorzaak:** Verkeerde asset type in folder

**Oplossing:**
- RuneDatabase verwacht alleen `RuneData` assets
- Verwijder andere asset types uit de folder

---

## ✅ Checklist

- [ ] Databases aangemaakt (MonsterDatabase, RuneDatabase, MaterialDatabase)
- [ ] Content assets bestaan in Data folders
- [ ] Tool geopend: `Soul Casters → Database → Auto-Populate`
- [ ] Databases auto-detected
- [ ] "Found: X assets" toont juiste aantallen
- [ ] "Populate All Databases" geklikt
- [ ] Console toont success messages
- [ ] Databases bevatten alle items (controleer in Inspector)

---

## 💡 Pro Tips

### Tip 1: Batch Import
Voeg eerst alle nieuwe RuneData assets toe, run tool ÉÉN keer

### Tip 2: Organize by Subfolder
```
/Data/Runes/
  /Blade/
  /Swift/
  /Guard/
```
Tool scant automatisch alle subfolders!

### Tip 3: Verify Count
```
Found: 700 RuneData assets
```
Check of dit klopt met je verwachting

### Tip 4: Version Control
Commit database assets na populate voor team sync

---

## 🎯 Samenvatting

**Probleem:** 700 runes handmatig slepen is niet praktisch

**Oplossing:** Auto-Populate Tool
1. Open `Soul Casters → Database → Auto-Populate`
2. Klik "Populate All Databases"
3. Klaar in 1 seconde!

**Resultaat:** Databases gevuld, spelers hebben NIETS unlocked (correct!)
