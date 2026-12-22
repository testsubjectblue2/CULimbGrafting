using BepInEx;
using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using UnityEngine;

namespace CULimbGrafting
{
    public class LimbUtilities
    {
        public static Sprite[][] charLimbSpriteLookup = new Sprite[4][];
        public static string[] charLivingLimbIdsLookup = { "expielimb", "milkylimb", "dunelimb", "orangelimb" };
        public static string[] charDeadLimbIdsLookup = { "expielimbdead", "milkylimbdead", "dunelimbdead", "orangelimbdead" };
        public static void attachFleshLimb(Limb limb, Item item)
        {
            if (!limb.isAbdomen && !limb.isVital)
            {
                PlayerCamera.main.DoAlert(Locale.GetOther("alertprosthesisbody"), false);
                //Just me fucking arround
                //PlayerCamera.main.body = Utils.Create("Special/Characters/Milky", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
                //for (int i = 0; i < 15; i++)
                //{
                //    limb.body.limbs[i].mat = PlayerCamera.main.body.limbs[i].mat;
                //    limb.body.limbs[i].gameObject.GetComponent<SpriteRenderer>().sharedMaterial = limb.body.limbs[i].mat;
                //    if (limb.body.limbs[i].bonusRendererToAffect)
                //    {
                //        limb.body.limbs[i].bonusRendererToAffect.sharedMaterial = limb.body.limbs[i].mat;
                //    }
                //}
                return;
            }

            bool isDecayed = ItemRegistry.GetCustomData(item, "isDecayed", 0f) == 1f;
            int limbCharType = (int)(ItemRegistry.GetCustomData(item, "limbCharType", 0f));

            foreach (Limb connectedLimb in limb.connectedLimbs)
            {
                if (connectedLimb.dismembered)
                {
                    limb.body.DoGoreSound();

                    int requiredInt = 6;
                    if (limb.body.skills.INT < requiredInt && UnityEngine.Random.value > (float)limb.body.skills.INT / (float)requiredInt * 0.4f)
                    {
                        limb.skinHealth -= 8f;
                        limb.muscleHealth -= 5f;
                        limb.pain += 10f;
                        limb.bleedAmount += 2f;
                        PlayerCamera.main.DoAlert(Locale.GetOther("alertprosthesisfail").Replace("<>", requiredInt.ToString()), false);
                        return;
                    }

                    limb.bleedAmount *= 0.5f;
                    limb.pain += 10f;
                    //Plugin.Logger.LogInfo($"LIMB Blood volume pre: {limb.body.bloodVolume}");
                    limb.body.bloodVolume -= 10f * (limb.body.bloodScale + 0.05f);
                    //Plugin.Logger.LogInfo($"LIMB Blood volume post: {limb.body.bloodVolume}");
                    connectedLimb.Reattach();
                    Sound.Play("gore", limb.body.transform.position, false, true, null, 1f, 1f, false, false);

                    foreach (Limb lowerLimb in TourniquetScript.GetLowerLimbs(connectedLimb, null))
                    {
                        limbApplyCharacterStats(lowerLimb, limbCharType);

                        if (lowerLimb == connectedLimb)
                        {
                            lowerLimb.broken = true;
                            lowerLimb.MakeBoneSprite();
                            Sound.Play("BoneBreak" + UnityEngine.Random.Range(1, 4), limb.body.transform.position);
                            lowerLimb.boneHealTimer = 100f;
                            lowerLimb.bleedAmount += 12f;
                            lowerLimb.pain = 15f;
                            lowerLimb.skinHealth -= 30f;
                            lowerLimb.muscleHealth -= 60f;
                        }
                        else
                        {
                            lowerLimb.skinHealth = 80f;
                            lowerLimb.muscleHealth = 50f;
                        }
                        if (isDecayed)
                        {
                            lowerLimb.skinHealth = 0;
                            lowerLimb.muscleHealth = 0;
                            lowerLimb.infected = true;
                            lowerLimb.infectionAmount = 100f;
                            lowerLimb.GetStatus<LimbNecrosisStatus>().hasNecrosed = true;
                        }
                    }
                    UnityEngine.Object.Destroy(item.gameObject);
                    return;
                }
            }
            if (limb.isVital)
            {
                PlayerCamera.main.DoAlert(Locale.GetOther("alertprosthesisarm"), false);
                return;
            }
            PlayerCamera.main.DoAlert(Locale.GetOther("alertprosthesisleg"), false);
        }

        public static void limbToYellowFlesh(Body body, Item item)
        {
            bool isDecayed = ItemRegistry.GetCustomData(item, "isDecayed", 0f) == 1f;
            body.DropItem(item);
            Sound.Play("gore", body.transform.position, false, true, null, 1f, 1f, false, false);
            for (int i = 0; i < 3; i++)
            {
                Item newYellowFlesh = CustomInstantiate.InstantiateReturn("experimentflesh", item.transform.position, item.transform.rotation).GetComponent<Item>();
                newYellowFlesh.condition = UnityEngine.Random.Range(0.55f, 1f);
                if (isDecayed)
                {
                    newYellowFlesh.condition -= 0.5f;
                }
                body.AutoPickUpItem(newYellowFlesh);
            }
            UnityEngine.Object.Destroy(item.gameObject);
        }

        public static void limbRemoveNecrosis(Limb limb)
        {
            LimbNecrosisStatus limbNecrosis = limb.GetStatus<LimbNecrosisStatus>();
            limbNecrosis.hasNecrosed = false;
            limbNecrosis.accumulatedAntiNecroticTime = 0f;
            limbNecrosis.isBelowNecrosed = false;
            foreach (Limb lowerLimb in TourniquetScript.GetLowerLimbs(limb, null))
            {
                LimbNecrosisStatus lowerLimbStatus = lowerLimb.GetStatus<LimbNecrosisStatus>();
                lowerLimbStatus.isBelowNecrosed = false;
            }
        }

        public static void limbApplyCharacterStats(Limb limb, int charType, bool applySprite = true)
        {
            if (applySprite)
            {
                if (charType >= 0)
                {
                    limb.GetComponent<SpriteRenderer>().sprite = charLimbSpriteLookup[charType][limb.GetStatus<LimbCharStatus>().id];
                }
                else
                {
                    limb.GetComponent<SpriteRenderer>().sprite = charLimbSpriteLookup[limb.body.charType][limb.GetStatus<LimbCharStatus>().id];
                }
            }

            switch (charType)
            {
                //Amputated or prosthetic
                case -1:
                    limbApplyProstheticStats(limb);
                    break;

                case 0:
                    limbApplyExpieStats(limb);
                    break;
                case 1:
                    limbApplyMilkyStats(limb);
                    break;
                case 2:
                    limbApplyDuneStats(limb);
                    break;
                case 3:
                    limbApplyOrangeStats(limb);
                    break;
            }
        }

        private static void limbApplyExpieStats(Limb limb)
        {
            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
            limbCharStatus.limbCharType = 0;
            limbCharStatus.armor = 0f;
            limbCharStatus.insulation = 0f;
            limbCharStatus.bonusStrength = 0f;
            limbCharStatus.bonusMobility = 0f;
            if (limb.body.charType == 1 && limbIsLeg(limb))
            {
                limbCharStatus.bonusEncumberance = 0.166666f;
            }
            else
            {
                limbCharStatus.bonusEncumberance = 0f;
            }
        }

        private static void limbApplyMilkyStats(Limb limb)
        {
            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
            limbCharStatus.limbCharType = 1;
            limbCharStatus.armor = 0f;
            limbCharStatus.insulation = 0.01f;
            if (limbIsArm(limb))
            {
                limbCharStatus.bonusStrength = -0.1f;
            }
            else
            {
                limbCharStatus.bonusStrength = 0f;
            }
            if (limbIsLeg(limb))
            {
                limbCharStatus.bonusMobility = 0.15f;
            }
            else
            {
                limbCharStatus.bonusMobility = 0f;
            }
            if (limb.body.charType != 1 && limbIsLeg(limb))
            {
                limbCharStatus.bonusEncumberance = -0.166666f;
            }
            else
            {
                limbCharStatus.bonusEncumberance = 0f;
            }
        }

        private static void limbApplyDuneStats(Limb limb)
        {
            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
            limbCharStatus.limbCharType = 2;
            limbCharStatus.armor = 0.2f;
            limbCharStatus.insulation = -0.03333333f;
            if (limbIsArm(limb))
            {
                limbCharStatus.bonusStrength = 0.5f;
            }
            else
            {
                limbCharStatus.bonusStrength = 0f;
            }
            if (limb.body.charType != 2 && limbIsLeg(limb))
            {
                limbCharStatus.bonusMobility = -0.05f;
            }
            else
            {
                limbCharStatus.bonusMobility = 0f;
            }
            if (limbIsLeg(limb))
            {
                if (limb.body.charType == 1)
                {
                    limbCharStatus.bonusEncumberance = 0.333333f;
                }
                else
                {
                    limbCharStatus.bonusEncumberance = 0.166666f;
                }
            }
            else
            {
                limbCharStatus.bonusEncumberance = 0f;
            }
        }

        private static void limbApplyOrangeStats(Limb limb)
        {
            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
            limbCharStatus.limbCharType = 3;
            limbCharStatus.armor = 0f;
            limbCharStatus.insulation = 0.05f;
            if (limbIsArm(limb))
            {
                limbCharStatus.bonusStrength = 0.15f;
            }
            else
            {
                limbCharStatus.bonusStrength = 0f;
            }
            limbCharStatus.bonusMobility = 0f;
            if (limbIsLeg(limb))
            {
                if (limb.body.charType == 1) {
                    limbCharStatus.bonusEncumberance = 0.166666f;
                }
                else
                {
                    limbCharStatus.bonusEncumberance = 0.08333333f;
                }
            }
            else
            {
                limbCharStatus.bonusEncumberance = 0f;
            }
        }

        private static void limbApplyProstheticStats(Limb limb)
        {
            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
            limbCharStatus.limbCharType = -1;
            limbCharStatus.armor = 0f;
            limbCharStatus.insulation = 0.0f;
            limbCharStatus.bonusStrength = 0f;
            limbCharStatus.bonusMobility = 0f;
            limbCharStatus.bonusEncumberance = 0f;
        }

        private static bool limbIsLeg(Limb limb)
        {
            return limb.isLegLimb && !limb.isAbdomen;
        }

        private static bool limbIsArm(Limb limb)
        {
            return !limb.isLegLimb && !limb.isAbdomen && !limb.isVital;
        }

        public static void initializeOrangeLimbSprites(Sprite[] array)
        {
            //for (int i = 0; i < array.Length; i++)
            //{
            //    Plugin.Logger.LogInfo($"Index {i}, sprite: {array[i].name}");
            //}

            //Up Arms
            Sprite orangeUpArm = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeUpArm.png");
            array[3] = orangeUpArm;
            array[6] = orangeUpArm;

            //Down Arms
            Sprite orangeDownArm = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeDownArm.png");
            array[4] = orangeDownArm;
            array[7] = orangeDownArm;

            //Hands
            array[5] = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeHandF.png");
            array[8] = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeHandB.png");

            //Thighs
            Sprite orangeThigh = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeThigh.png");
            array[9] = orangeThigh;
            array[12] = orangeThigh;

            //Crus
            Sprite orangeCrus = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeCrus.png");
            array[10] = orangeCrus;
            array[13] = orangeCrus;

            //Feet
            Sprite orangeFoot = AssetLoader.LoadEmbeddedSprite("Images.OrangeSprites.orangeFoot.png");
            array[11] = orangeFoot;
            array[14] = orangeFoot;
        }
    }
    [StatusOptions(Key = "com.testsubjectblue2.limbnecrosisstatus")]
    public sealed class LimbNecrosisStatus : LimbStatus
    {
        public bool hasNecrosed;
        public bool isBelowNecrosed;
        public float antiNecroticTime;
        public float accumulatedAntiNecroticTime;
    }
    [StatusOptions(Key = "com.testsubjectblue2.limbcharstatus")]
    public sealed class LimbCharStatus : LimbStatus
    {
        public int id;
        public int limbCharType;
        public float armor;
        public float insulation;
        public float bonusStrength;
        public float bonusMobility;
        public float bonusEncumberance;
    }
}