using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

namespace CULimbGrafting
{
    public class MiscUtilities
    {
        public static int getCharIdFromCorpseSprite(CorpseScript corpse)
        {
            int spriteIndex = 0;
            for (int i = 0; i < corpse.startSprites.Length; i++)
            {
                if (corpse.GetComponent<SpriteRenderer>().sprite == corpse.startSprites[i])
                {
                    spriteIndex = i;
                    break;
                }
            }

            if (spriteIndex == 2 || spriteIndex == 6)
            {
                return 1;
            }
            else if (spriteIndex == 5) {
                return 3;
            }
            else
            {
                return 0;
            }
        }

        public static GameObject createUIElement(Transform parentTransform, string name, Sprite sprite, Vector2 pos, Vector2 size)
        {
            GameObject newGameObject = new GameObject();
            newGameObject.name = name;

            newGameObject.AddComponent<RectTransform>();
            RectTransform newTransform = newGameObject.GetComponent<RectTransform>();
            newTransform.parent = parentTransform;
            //newTransform.position = pos;
            newTransform.anchoredPosition = pos;
            newTransform.offsetMax = new Vector2(size.x / 2 + pos.x, size.y / 2 + pos.y);
            newTransform.offsetMin = new Vector2(-size.x / 2 + pos.x, -size.y / 2 + pos.y);
            //newTransform.rect = size;

            newGameObject.AddComponent<CanvasRenderer>();
            //CanvasRenderer newCanvasRenderer = newGameObject.GetComponent<CanvasRenderer>();

            newGameObject.AddComponent<UnityEngine.UI.Image>();
            //Image newImage = newGameObject.GetComponent<Image>();
            newGameObject.GetComponent<UnityEngine.UI.Image>().sprite = sprite;

            return newGameObject;
        }

        public static GameObject createUIElement(Transform parentTransform, string name, Sprite sprite, Vector2 pos, float scale)
        {
            GameObject newGameObject = new GameObject();
            newGameObject.name = name;

            newGameObject.AddComponent<RectTransform>();
            RectTransform newTransform = newGameObject.GetComponent<RectTransform>();
            newTransform.parent = parentTransform;
            newTransform.anchoredPosition = pos;
            float width = ((float)sprite.texture.width) * scale;
            float height = ((float)sprite.texture.height) * scale;
            newTransform.offsetMax = new Vector2(width / 2 + pos.x, height / 2 + pos.y);
            newTransform.offsetMin = new Vector2(-width / 2 + pos.x, -height / 2 + pos.y);

            newGameObject.AddComponent<CanvasRenderer>();

            newGameObject.AddComponent<UnityEngine.UI.Image>();
            //Image newImage = newGameObject.GetComponent<Image>();
            newGameObject.GetComponent<UnityEngine.UI.Image>().sprite = sprite;

            return newGameObject;
        }
    }
}