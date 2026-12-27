using System;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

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
            else if (spriteIndex == 8)
            {
                return 2;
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

            RectTransform newTransform = newGameObject.AddComponent<RectTransform>();
            newGameObject.transform.SetParent(parentTransform, false);
            newTransform.anchoredPosition = pos;
            newTransform.offsetMax = new Vector2(size.x / 2f + pos.x, size.y / 2f + pos.y);
            newTransform.offsetMin = new Vector2(-size.x / 2f + pos.x, -size.y / 2f + pos.y);

            newGameObject.AddComponent<CanvasRenderer>();

            UnityEngine.UI.Image newImage = newGameObject.AddComponent<UnityEngine.UI.Image>();
            newImage.sprite = sprite;

            return newGameObject;
        }

        public static GameObject createUIElementFromColor(Transform parentTransform, string name, UnityEngine.Color color, Vector2 pos, Vector2 size)
        {
            GameObject newGameObject = new GameObject();
            newGameObject.name = name;
            RectTransform newTransform = newGameObject.AddComponent<RectTransform>();
            newGameObject.transform.SetParent(parentTransform, false);
            newTransform.anchoredPosition = pos;
            newTransform.offsetMax = new Vector2(size.x / 2f + pos.x, size.y / 2f + pos.y);
            newTransform.offsetMin = new Vector2(-size.x / 2f + pos.x, -size.y / 2f + pos.y);

            newGameObject.AddComponent<CanvasRenderer>();

            UnityEngine.UI.Image newImage = newGameObject.AddComponent<UnityEngine.UI.Image>();
            newImage.color = color;

            return newGameObject;
        }

        public static GameObject createUIElement(Transform parentTransform, string name, Sprite sprite, Vector2 pos, float scale)
        {
            GameObject newGameObject = new GameObject();
            newGameObject.name = name;
            
            RectTransform newTransform = newGameObject.AddComponent<RectTransform>();
            newGameObject.transform.SetParent(parentTransform, false);
            newTransform.anchoredPosition = pos;
            float width = ((float)sprite.texture.width) * scale;
            float height = ((float)sprite.texture.height) * scale;
            newTransform.offsetMax = new Vector2(width / 2f + pos.x, height / 2f + pos.y);
            newTransform.offsetMin = new Vector2(-width / 2f + pos.x, -height / 2f + pos.y);
        
            newGameObject.AddComponent<CanvasRenderer>();
        
            UnityEngine.UI.Image newImage = newGameObject.AddComponent<UnityEngine.UI.Image>();
            newImage.sprite = sprite;
        
            return newGameObject;
        }

        public static LineRenderer createLineRenderer(Transform parentTransform, string name, UnityEngine.Color color, Vector3 pos1, Vector3 pos2)
        {
            GameObject newGameObject = new GameObject();
            newGameObject.name = name;
            newGameObject.transform.SetParent(parentTransform, false);

            LineRenderer newLineRenderer = newGameObject.AddComponent<LineRenderer>();
            newLineRenderer.enabled = true;
            newLineRenderer.useWorldSpace = true;
            newLineRenderer.positionCount = 2;
            newLineRenderer.SetPositions(new Vector3[]{pos1, pos2});
            newLineRenderer.startColor = color;
            newLineRenderer.endColor = color;
            newLineRenderer.startWidth = 0.5f;
            newLineRenderer.endWidth = 0.5f;
            newLineRenderer.material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default"));

            return newLineRenderer;
        }

        public static void positionLine(RectTransform transform, Vector2 point1, Vector2 point2)
        {
            Vector2 diff = point2 - point1;
            Vector2 midPoint = point2 - (diff / 2);
            float distance = Vector2.Distance(point1, point2);
            float width = transform.sizeDelta.y;
            transform.anchoredPosition = midPoint;
            transform.offsetMax = new Vector2(midPoint.x + distance / 2f, midPoint.y + width / 2f);
            transform.offsetMin = new Vector2(midPoint.x - distance / 2f, midPoint.y - width / 2f);
            transform.rotation = Quaternion.identity;
            transform.Rotate(new Vector3(0f, 0f, Mathf.Atan(diff.y / diff.x) * 180 / Mathf.PI));
        }

        public static void printChildren(GameObject gameObject)
        {
            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                Plugin.Logger.LogInfo($"Child {i}: {gameObject.name}");
                for (int j = 0; j < gameObject.GetComponentCount(); j++)
                {
                    Plugin.Logger.LogInfo($"    Compnent {j}: {gameObject.GetComponentAtIndex(j).GetType()}");
                    //if (gameObject.GetComponentAtIndex(j).GetType() == typeof(RectTransform))
                    //{
                    //    RectTransform transform = gameObject.GetComponentAtIndex(j).GetComponent<RectTransform>();
                    //    Plugin.Logger.LogInfo($"        anchoredPosition: {transform.anchoredPosition}");
                    //    Plugin.Logger.LogInfo($"        anchoredPosition3D: {transform.anchoredPosition3D}");
                    //    Plugin.Logger.LogInfo($"        anchorMax: {transform.anchorMax}");
                    //    Plugin.Logger.LogInfo($"        anchorMin: {transform.anchorMin}");
                    //    Plugin.Logger.LogInfo($"        drivenByObject: {transform.drivenByObject}");
                    //    Plugin.Logger.LogInfo($"        offsetMax: {transform.offsetMax}");
                    //    Plugin.Logger.LogInfo($"        offsetMin: {transform.offsetMin}");
                    //    Plugin.Logger.LogInfo($"        pivot: {transform.pivot}");
                    //    Plugin.Logger.LogInfo($"        rect: {transform.rect}");
                    //    Plugin.Logger.LogInfo($"        sizeDelta: {transform.sizeDelta}");
                    //}
                }
            }
        }

        public static void printComponents(GameObject gameObject)
        {
            Plugin.Logger.LogInfo($"Components for: {gameObject.name}");
            for (int j = 0; j < gameObject.GetComponentCount(); j++)
            {
                Plugin.Logger.LogInfo($"    Compnent {j}: {gameObject.GetComponentAtIndex(j).GetType()}");
                //if (gameObject.GetComponentAtIndex(j).GetType() == typeof(RectTransform))
                //{
                //    RectTransform transform = gameObject.GetComponentAtIndex(j).GetComponent<RectTransform>();
                //    Plugin.Logger.LogInfo($"        anchoredPosition: {transform.anchoredPosition}");
                //    Plugin.Logger.LogInfo($"        anchoredPosition3D: {transform.anchoredPosition3D}");
                //    Plugin.Logger.LogInfo($"        anchorMax: {transform.anchorMax}");
                //    Plugin.Logger.LogInfo($"        anchorMin: {transform.anchorMin}");
                //    Plugin.Logger.LogInfo($"        drivenByObject: {transform.drivenByObject}");
                //    Plugin.Logger.LogInfo($"        offsetMax: {transform.offsetMax}");
                //    Plugin.Logger.LogInfo($"        offsetMin: {transform.offsetMin}");
                //    Plugin.Logger.LogInfo($"        pivot: {transform.pivot}");
                //    Plugin.Logger.LogInfo($"        rect: {transform.rect}");
                //    Plugin.Logger.LogInfo($"        sizeDelta: {transform.sizeDelta}");
                //}
            }
        }
    }
}