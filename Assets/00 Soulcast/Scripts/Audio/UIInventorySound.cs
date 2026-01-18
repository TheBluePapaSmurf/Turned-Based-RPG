using UnityEngine;

namespace Soulcast.Audio
{
    public class UIInventorySound : MonoBehaviour
    {
        private static UIInventorySound instance;
        public static UIInventorySound Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<UIInventorySound>();
                }
                return instance;
            }
        }

        [Header("Inventory Sounds")]
        [SerializeField] private AudioClip itemPickupSound;
        [SerializeField] private AudioClip itemDropSound;
        [SerializeField] private AudioClip itemEquipSound;
        [SerializeField] private AudioClip itemUnequipSound;
        [SerializeField] private AudioClip itemSwapSound;
        [SerializeField] private AudioClip inventoryOpenSound;
        [SerializeField] private AudioClip inventoryCloseSound;

        [Header("Rune Sounds")]
        [SerializeField] private AudioClip runeEquipSound;
        [SerializeField] private AudioClip runeUnequipSound;

        [Header("Monster Sounds")]
        [SerializeField] private AudioClip monsterSelectSound;
        [SerializeField] private AudioClip monsterDeselectSound;

        [Header("Volume Settings")]
        [SerializeField] [Range(0f, 1f)] private float defaultVolume = 1f;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }

            instance = this;
        }

        public void PlayItemPickup(float volumeScale = 1f)
        {
            PlaySound(itemPickupSound, volumeScale);
        }

        public void PlayItemDrop(float volumeScale = 1f)
        {
            PlaySound(itemDropSound, volumeScale);
        }

        public void PlayItemEquip(float volumeScale = 1f)
        {
            PlaySound(itemEquipSound, volumeScale);
        }

        public void PlayItemUnequip(float volumeScale = 1f)
        {
            PlaySound(itemUnequipSound, volumeScale);
        }

        public void PlayItemSwap(float volumeScale = 1f)
        {
            PlaySound(itemSwapSound, volumeScale);
        }

        public void PlayInventoryOpen(float volumeScale = 1f)
        {
            PlaySound(inventoryOpenSound, volumeScale);
        }

        public void PlayInventoryClose(float volumeScale = 1f)
        {
            PlaySound(inventoryCloseSound, volumeScale);
        }

        public void PlayRuneEquip(float volumeScale = 1f)
        {
            PlaySound(runeEquipSound, volumeScale);
        }

        public void PlayRuneUnequip(float volumeScale = 1f)
        {
            PlaySound(runeUnequipSound, volumeScale);
        }

        public void PlayMonsterSelect(float volumeScale = 1f)
        {
            PlaySound(monsterSelectSound, volumeScale);
        }

        public void PlayMonsterDeselect(float volumeScale = 1f)
        {
            PlaySound(monsterDeselectSound, volumeScale);
        }

        private void PlaySound(AudioClip clip, float volumeScale = 1f)
        {
            if (clip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUI(clip, volumeScale * defaultVolume);
            }
        }
    }
}
