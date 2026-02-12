using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat;

namespace Soulcast.CharacterCustomization
{
    public class CharacterCustomizer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterCustomizationData customizationData;
        [SerializeField] private Transform headPartsContainer;
        [SerializeField] private Transform rightHandContainer;
        [SerializeField] private Transform leftHandContainer;

        [Header("Head Parts Rotation")]
        [SerializeField] private Vector3 headPartRotation = new Vector3(90f, 270f, 0f);

        [Header("Current Appearance")]
        [SerializeField] private CharacterAppearanceData currentAppearance = new CharacterAppearanceData();

        private const int MaleBodyIndex = 0;
        private const int FemaleBodyIndex = 1;
        private const int UnisexBodyStartIndex = 2;

        private GameObject[] bodyMeshes;
        private GameObject currentHeadInstance;
        private GameObject currentHairInstance;
        private GameObject currentEyeInstance;
        private GameObject currentMouthInstance;
        private GameObject currentEyebrowInstance;
        private GameObject currentSwordInstance;
        private GameObject currentShieldInstance;
        private GameObject currentSpearInstance;
        private GameObject currentBowInstance;
        private GameObject currentWandInstance;

        private void Awake()
        {
            InitializeBodyMeshes();

            if (headPartsContainer == null)
            {
                headPartsContainer = FindOrCreateHeadPartsContainer();
            }

            ApplyAppearance(currentAppearance);
        }

        private void InitializeBodyMeshes()
        {
            if (customizationData == null || customizationData.bodyMeshNames == null)
            {
                Debug.LogWarning("CharacterCustomizationData or body mesh names are not set.");
                bodyMeshes = new GameObject[0];
                return;
            }

            List<GameObject> foundBodies = new List<GameObject>();

            foreach (string bodyName in customizationData.bodyMeshNames)
            {
                Transform bodyTransform = transform.Find(bodyName);
                if (bodyTransform != null)
                {
                    foundBodies.Add(bodyTransform.gameObject);
                }
            }

            bodyMeshes = foundBodies.ToArray();
        }

        private Transform FindOrCreateHeadPartsContainer()
        {
            Transform container = transform.Find("HeadParts");
            if (container == null)
            {
                Transform headBone = FindHeadBone(transform);
                if (headBone != null)
                {
                    GameObject containerObj = new GameObject("HeadParts");
                    containerObj.transform.SetParent(headBone);
                    containerObj.transform.localPosition = Vector3.zero;
                    containerObj.transform.localRotation = Quaternion.identity;
                    containerObj.transform.localScale = Vector3.one;
                    container = containerObj.transform;
                }
                else
                {
                    Debug.LogWarning("Could not find head bone. Creating HeadParts container at root.");
                    GameObject containerObj = new GameObject("HeadParts");
                    containerObj.transform.SetParent(transform);
                    containerObj.transform.localPosition = Vector3.zero;
                    containerObj.transform.localRotation = Quaternion.identity;
                    containerObj.transform.localScale = Vector3.one;
                    container = containerObj.transform;
                }
            }
            return container;
        }

        private Transform FindHeadBone(Transform root)
        {
            Transform head = root.Find("head");
            if (head != null) return head;

            foreach (Transform child in root)
            {
                Transform result = FindHeadBone(child);
                if (result != null) return result;
            }
            return null;
        }

        private void SafeDestroy(GameObject obj)
        {
            if (obj == null) return;

            if (Application.isPlaying)
            {
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }

        private void InstantiateHeadPart(GameObject prefab, out GameObject instance)
        {
            instance = Instantiate(prefab, headPartsContainer);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.Euler(headPartRotation);
            instance.transform.localScale = Vector3.one;
        }

        public void ApplyAppearance(CharacterAppearanceData appearance)
        {
            if (customizationData == null)
            {
                Debug.LogWarning("CharacterCustomizationData is not assigned.");
                return;
            }

            currentAppearance = appearance.Clone();

            SetBody(currentAppearance.bodyIndex);
            SetGender(currentAppearance.gender);
            SetHead(currentAppearance.headIndex);
            SetHair(currentAppearance.hairIndex);
            SetEyes(currentAppearance.eyeIndex);
            SetMouth(currentAppearance.mouthIndex);
            SetEyebrows(currentAppearance.eyebrowIndex);
            SetSword(currentAppearance.swordIndex);
            SetShield(currentAppearance.shieldIndex);
            SetSpear(currentAppearance.spearIndex);
            SetBow(currentAppearance.bowIndex);
            SetWand(currentAppearance.wandIndex);
        }

        public void SetGender(GenderType gender)
        {
            bool genderChanged = currentAppearance.gender != gender;
            currentAppearance.gender = gender;

            if (genderChanged)
            {
                int defaultBodyIndex = gender == GenderType.Male ? MaleBodyIndex : FemaleBodyIndex;
                SetBody(defaultBodyIndex);
                SetHead(0);
            }
            else
            {
                SetHead(currentAppearance.headIndex);
            }
        }

        public void SetBody(int bodyIndex)
        {
            if (bodyMeshes == null || bodyMeshes.Length == 0) return;

            currentAppearance.bodyIndex = Mathf.Clamp(bodyIndex, 0, bodyMeshes.Length - 1);

            for (int i = 0; i < bodyMeshes.Length; i++)
            {
                if (bodyMeshes[i] != null)
                {
                    bodyMeshes[i].SetActive(i == currentAppearance.bodyIndex);
                }
            }
        }

        public void SetHead(int headIndex)
        {
            if (customizationData == null) return;

            currentAppearance.headIndex = headIndex;

            SafeDestroy(currentHeadInstance);
            currentHeadInstance = null;

            GameObject headPrefab = customizationData.GetHeadPrefab(currentAppearance.gender, headIndex);
            if (headPrefab != null)
            {
                InstantiateHeadPart(headPrefab, out currentHeadInstance);
            }
        }

        public void SetHair(int hairIndex)
        {
            if (customizationData == null) return;

            currentAppearance.hairIndex = hairIndex;

            SafeDestroy(currentHairInstance);
            currentHairInstance = null;

            GameObject hairPrefab = customizationData.GetHairPrefab(hairIndex);
            if (hairPrefab != null)
            {
                InstantiateHeadPart(hairPrefab, out currentHairInstance);
            }
        }

        public void SetEyes(int eyeIndex)
        {
            if (customizationData == null) return;

            currentAppearance.eyeIndex = eyeIndex;

            SafeDestroy(currentEyeInstance);
            currentEyeInstance = null;

            GameObject eyePrefab = customizationData.GetEyePrefab(eyeIndex);
            if (eyePrefab != null)
            {
                InstantiateHeadPart(eyePrefab, out currentEyeInstance);
            }
        }

        public void SetMouth(int mouthIndex)
        {
            if (customizationData == null) return;

            currentAppearance.mouthIndex = mouthIndex;

            SafeDestroy(currentMouthInstance);
            currentMouthInstance = null;

            GameObject mouthPrefab = customizationData.GetMouthPrefab(mouthIndex);
            if (mouthPrefab != null)
            {
                InstantiateHeadPart(mouthPrefab, out currentMouthInstance);
            }
        }

        public void SetEyebrows(int eyebrowIndex)
        {
            if (customizationData == null) return;

            currentAppearance.eyebrowIndex = eyebrowIndex;

            SafeDestroy(currentEyebrowInstance);
            currentEyebrowInstance = null;

            GameObject eyebrowPrefab = customizationData.GetEyebrowPrefab(eyebrowIndex);
            if (eyebrowPrefab != null)
            {
                InstantiateHeadPart(eyebrowPrefab, out currentEyebrowInstance);
            }
        }

        public void SetSword(int swordIndex)
        {
            if (customizationData == null) return;

            currentAppearance.swordIndex = swordIndex;

            SafeDestroy(currentSwordInstance);
            currentSwordInstance = null;

            if (swordIndex == 0) return;

            GameObject swordPrefab = customizationData.GetSwordPrefab(swordIndex);
            if (swordPrefab != null && rightHandContainer != null)
            {
                currentSwordInstance = Instantiate(swordPrefab, rightHandContainer);
                currentSwordInstance.transform.localPosition = Vector3.zero;
                currentSwordInstance.transform.localRotation = Quaternion.identity;
                currentSwordInstance.transform.localScale = Vector3.one;
            }
        }

        public void SetShield(int shieldIndex)
        {
            if (customizationData == null) return;

            currentAppearance.shieldIndex = shieldIndex;

            SafeDestroy(currentShieldInstance);
            currentShieldInstance = null;

            if (shieldIndex == 0) return;

            GameObject weaponPrefab = currentAppearance.offhandWeaponType == OffhandWeaponType.Sword 
                ? customizationData.GetSwordPrefab(shieldIndex) 
                : customizationData.GetShieldPrefab(shieldIndex);
                
            if (weaponPrefab != null && leftHandContainer != null)
            {
                currentShieldInstance = Instantiate(weaponPrefab, leftHandContainer);
                currentShieldInstance.transform.localPosition = Vector3.zero;
                currentShieldInstance.transform.localRotation = Quaternion.identity;
                currentShieldInstance.transform.localScale = Vector3.one;
            }
        }

        public void SetSpear(int spearIndex)
        {
            if (customizationData == null) return;

            currentAppearance.spearIndex = spearIndex;

            SafeDestroy(currentSpearInstance);
            currentSpearInstance = null;

            if (spearIndex == 0) return;

            GameObject spearPrefab = customizationData.GetSpearPrefab(spearIndex);
            if (spearPrefab != null && rightHandContainer != null)
            {
                currentSpearInstance = Instantiate(spearPrefab, rightHandContainer);
                currentSpearInstance.transform.localPosition = Vector3.zero;
                currentSpearInstance.transform.localRotation = Quaternion.identity;
                currentSpearInstance.transform.localScale = Vector3.one;
            }
        }

        public void SetBow(int bowIndex)
        {
            if (customizationData == null) return;

            currentAppearance.bowIndex = bowIndex;

            SafeDestroy(currentBowInstance);
            currentBowInstance = null;

            if (bowIndex == 0) return;

            GameObject bowPrefab = customizationData.GetBowPrefab(bowIndex);
            if (bowPrefab != null && leftHandContainer != null)
            {
                currentBowInstance = Instantiate(bowPrefab, leftHandContainer);
                currentBowInstance.transform.localPosition = Vector3.zero;
                currentBowInstance.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                currentBowInstance.transform.localScale = Vector3.one;
            }
        }

        public void SetWand(int wandIndex)
        {
            if (customizationData == null) return;

            currentAppearance.wandIndex = wandIndex;

            SafeDestroy(currentWandInstance);
            currentWandInstance = null;

            if (wandIndex == 0) return;

            GameObject wandPrefab = customizationData.GetWandPrefab(wandIndex);
            if (wandPrefab != null && rightHandContainer != null)
            {
                currentWandInstance = Instantiate(wandPrefab, rightHandContainer);
                currentWandInstance.transform.localPosition = Vector3.zero;
                currentWandInstance.transform.localRotation = Quaternion.identity;
                currentWandInstance.transform.localScale = Vector3.one;
            }
        }

        public void SetWeaponsByCombatStyle(CombatStyle combatStyle)
        {
            SetSword(0);
            SetShield(0);
            SetSpear(0);
            SetBow(0);
            SetWand(0);
            currentAppearance.offhandWeaponType = OffhandWeaponType.None;

            switch (combatStyle)
            {
                case CombatStyle.Knight:
                    SetSword(1);
                    currentAppearance.offhandWeaponType = OffhandWeaponType.Shield;
                    SetShield(1);
                    break;
                case CombatStyle.Berserker:
                    SetSword(1);
                    break;
                case CombatStyle.Assassin:
                    SetSword(1);
                    SetOffhandSword(1);
                    break;
                case CombatStyle.Ranger:
                    SetBow(1);
                    break;
                case CombatStyle.Wizard:
                    SetWand(1);
                    break;
                case CombatStyle.Lancer:
                    SetSpear(1);
                    break;
            }
        }

        private void SetOffhandSword(int swordIndex)
        {
            if (customizationData == null) return;

            currentAppearance.shieldIndex = swordIndex;
            currentAppearance.offhandWeaponType = OffhandWeaponType.Sword;

            SafeDestroy(currentShieldInstance);
            currentShieldInstance = null;

            if (swordIndex == 0) return;

            GameObject swordPrefab = customizationData.GetSwordPrefab(swordIndex);
            if (swordPrefab != null && leftHandContainer != null)
            {
                currentShieldInstance = Instantiate(swordPrefab, leftHandContainer);
                currentShieldInstance.transform.localPosition = Vector3.zero;
                currentShieldInstance.transform.localRotation = Quaternion.identity;
                currentShieldInstance.transform.localScale = Vector3.one;
            }
        }

        public void CycleBody(int direction)
        {
            if (bodyMeshes == null || bodyMeshes.Length == 0) return;

            int startIndex = GetMinBodyIndexForCurrentGender();
            int availableBodies = bodyMeshes.Length - startIndex;

            int relativeIndex = currentAppearance.bodyIndex - startIndex;
            relativeIndex = (relativeIndex + direction + availableBodies) % availableBodies;
            int newIndex = startIndex + relativeIndex;

            SetBody(newIndex);
        }

        public void CycleHead(int direction)
        {
            if (customizationData == null) return;

            int maxHeads = customizationData.GetHeadCount(currentAppearance.gender);
            if (maxHeads == 0) return;

            int newIndex = (currentAppearance.headIndex + direction + maxHeads) % maxHeads;
            SetHead(newIndex);
        }

        public void CycleHair(int direction)
        {
            if (customizationData == null) return;

            int maxHair = customizationData.GetHairCount();
            if (maxHair == 0) return;

            int newIndex = (currentAppearance.hairIndex + direction + maxHair) % maxHair;
            SetHair(newIndex);
        }

        public void CycleEyes(int direction)
        {
            if (customizationData == null) return;

            int maxEyes = customizationData.GetEyeCount();
            if (maxEyes == 0) return;

            int newIndex = (currentAppearance.eyeIndex + direction + maxEyes) % maxEyes;
            SetEyes(newIndex);
        }

        public void CycleMouth(int direction)
        {
            if (customizationData == null) return;

            int maxMouths = customizationData.GetMouthCount();
            if (maxMouths == 0) return;

            int newIndex = (currentAppearance.mouthIndex + direction + maxMouths) % maxMouths;
            SetMouth(newIndex);
        }

        public void CycleEyebrows(int direction)
        {
            if (customizationData == null) return;

            int maxEyebrows = customizationData.GetEyebrowCount();
            if (maxEyebrows == 0) return;

            int newIndex = (currentAppearance.eyebrowIndex + direction + maxEyebrows) % maxEyebrows;
            SetEyebrows(newIndex);
        }

        public void RandomizeAppearance()
        {
            if (customizationData == null || bodyMeshes == null || bodyMeshes.Length == 0) return;

            GenderType randomGender = (GenderType)Random.Range(0, 2);
            int minBodyIndex = randomGender == GenderType.Male ? MaleBodyIndex : FemaleBodyIndex;
            int availableBodies = bodyMeshes.Length - minBodyIndex;

            CharacterAppearanceData randomAppearance = new CharacterAppearanceData
            {
                gender = randomGender,
                bodyIndex = minBodyIndex + Random.Range(0, availableBodies),
                hairIndex = Random.Range(0, customizationData.GetHairCount()),
                eyeIndex = Random.Range(0, customizationData.GetEyeCount()),
                mouthIndex = Random.Range(0, customizationData.GetMouthCount()),
                eyebrowIndex = Random.Range(0, customizationData.GetEyebrowCount())
            };

            randomAppearance.headIndex = Random.Range(0, customizationData.GetHeadCount(randomAppearance.gender));

            ApplyAppearance(randomAppearance);
        }

        private int GetMinBodyIndexForCurrentGender()
        {
            return currentAppearance.gender == GenderType.Male ? MaleBodyIndex : FemaleBodyIndex;
        }

        public CharacterAppearanceData GetCurrentAppearance()
        {
            return currentAppearance.Clone();
        }

        public CharacterCustomizationData GetCustomizationData()
        {
            return customizationData;
        }
    }
}
