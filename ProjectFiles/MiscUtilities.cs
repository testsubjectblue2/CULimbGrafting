using UnityEngine;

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
    }
}