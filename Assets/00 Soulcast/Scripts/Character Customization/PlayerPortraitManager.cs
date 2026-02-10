using UnityEngine;
using System.IO;

namespace Soulcast.CharacterCustomization
{
    public static class PlayerPortraitManager
    {
        private const string PortraitFileName = "PlayerPortrait.png";
        
        public static string GetPortraitPath()
        {
            return Path.Combine(Application.persistentDataPath, PortraitFileName);
        }
        
        public static void SavePortrait(Sprite portrait)
        {
            if (portrait == null)
            {
                Debug.LogError("[PlayerPortraitManager] Cannot save null portrait");
                return;
            }
            
            Texture2D texture = portrait.texture;
            byte[] pngData = texture.EncodeToPNG();
            
            if (pngData != null)
            {
                string path = GetPortraitPath();
                File.WriteAllBytes(path, pngData);
                Debug.Log($"[PlayerPortraitManager] Portrait saved to {path}");
            }
            else
            {
                Debug.LogError("[PlayerPortraitManager] Failed to encode portrait to PNG");
            }
        }
        
        public static Sprite LoadPortrait()
        {
            string path = GetPortraitPath();
            
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[PlayerPortraitManager] Portrait file not found at {path}");
                return null;
            }
            
            byte[] pngData = File.ReadAllBytes(path);
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGB24, false);
            
            if (texture.LoadImage(pngData))
            {
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f
                );
                sprite.name = "PlayerPortrait";
                
                Debug.Log($"[PlayerPortraitManager] Portrait loaded from {path}");
                return sprite;
            }
            else
            {
                Debug.LogError("[PlayerPortraitManager] Failed to load portrait image");
                return null;
            }
        }
        
        public static bool PortraitExists()
        {
            return File.Exists(GetPortraitPath());
        }
        
        public static void DeletePortrait()
        {
            string path = GetPortraitPath();
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"[PlayerPortraitManager] Portrait deleted from {path}");
            }
        }
    }
}
