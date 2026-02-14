# Summon Animation System - Quick Setup Guide

**Get 3D summon animations working in < 10 minutes!**

---

## 🚀 QUICK START (4 STEPS)

### **Step 1: Create Prefab & Assets (2 min)**

1. Open Unity Menu: `Soulcast → Setup → Summon Animation Canvas`
2. Click **"Create Summon Animation Canvas"**
3. Click **"Create Sequence Data Assets"**

### **Step 2: Add Canvas to Scene (1 min)**

Drag `SummonAnimationCanvas.prefab` into your scene Hierarchy.

### **Step 3: Link Sequences to SummonUI (2 min)**

Open `SummonPanel.prefab` → SummonUI component:
- Normal type → Sequence Data: `NormalSummonSequence`
- Mythical type → Sequence Data: `MythicalSummonSequence`
- Legendary type → Sequence Data: `LegendarySummonSequence`

### **Step 4: Test It!**

1. Play Mode
2. ESC → Open menu
3. Click Summon
4. Summon x1 Normal

**Expected:** 
- Main Camera disables
- Black screen fade
- 3D monster appears
- Tap to continue
- Main Camera re-enables
- Result panel

---

## 🎨 VFX SETUP

**VFX must be GameObject prefabs (not ParticleSystem components)!**

### **Create VFX Prefabs:**

1. **Create empty GameObject:** `Portal_Normal`
2. **Add ParticleSystem** as child
3. **Configure particles**
4. **Save as Prefab**
5. **Assign to SummonSequenceData:**
   ```
   NormalSummonSequence:
     Summon Start VFX → Portal_Normal prefab
     Summon Spawn VFX → Burst_Normal prefab
   ```

**The system auto-plays all ParticleSystem components in the VFX GameObject!**

---

## 📹 CAMERA BEHAVIOR

### **Automatic Camera Switching:**

**When animation starts:**
```
Main Camera → SetActive(false)
Summon Camera → SetActive(true)
```

**When animation ends:**
```
Summon Camera → SetActive(false)
Main Camera → SetActive(true)
```

**Console Output:**
```
[SummonAnimationController] Disabling Main Camera
[Sequence plays...]
[SummonAnimationController] Re-enabling Main Camera
```

---

## 🐛 TROUBLESHOOTING

**"Nothing happens"** → SummonAnimationCanvas not in scene  
**"No monster appears"** → MonsterData.ModelPrefab not assigned  
**"Fallback animation"** → SequenceData not linked in SummonUI  
**"VFX doesn't play"** → VFX must be GameObject prefab, not ParticleSystem component
**"Main Camera still visible"** → Check Console for camera switching logs

**Check Console for detailed error messages!**

---

See: `/Pages/Summon Animation System - Technical Documentation.md` for full details.

