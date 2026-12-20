using BepInEx;
using BepInEx.Logging;
using CUCoreLib.ContentReload;
using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using CUCoreLib.Saving;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;
using static Limb;



namespace ModNamespace
{
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    [BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)] 
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "com.testsubjectblue2.first";
        public const string ModName = "First";
        public const string ModVersion = "1.0.0";

        internal static new ManualLogSource Logger;
        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin Instance { get; private set; } = null!;

        public static Sprite[][] charLimbSpriteLookup = new Sprite[3][]; 

        public void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            _harmony.PatchAll();
            Logger.LogInfo($"Plugin {ModName} is loaded!");

            //Liquids.Registry["water"].color = Color.red;
            initializeLookupTables();

            registerLiquids();
            registerItems();
            registerLimbIcons();

        }

        private void initializeLookupTables()
        {
            for (int i = 0; i < 3; i++) {
                charLimbSpriteLookup[i] = new Sprite[15];
            }

            Body tempBody = Utils.Create("Special/Characters/Experiment", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(charLimbSpriteLookup[0], tempBody);
            UnityEngine.Object.Destroy(tempBody);
            tempBody = Utils.Create("Special/Characters/Milky", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(charLimbSpriteLookup[1], tempBody);
            UnityEngine.Object.Destroy(tempBody);
            tempBody = Utils.Create("Special/Characters/Dune", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(charLimbSpriteLookup[2], tempBody);
            UnityEngine.Object.Destroy(tempBody);
        }

        private void copyCharacterLimbSprites(Sprite[] array, Body body)
        {
            for (int i = 0; i < 15; i++)
            {
                array[i] = body.limbs[i].GetComponent<SpriteRenderer>().sprite;
            }
        }
        private void registerLiquids()
        {
            LiquidRegistry.Register("antinecrotic", new CustomLiquidInfo
            {
                name = "Anti-Necrotic",
                description = "An advanced medicine capable of reversing necrosis by reviving dead cells. Can also be used as a powerful disinfectant. Dosage is 25ml.",
                //color = new Color(0.196f, 0.0353f, 0.3294f),
                color = new Color(0.62745f, 0.13725f, 0.4549f),
                valuePerLiter = 300f,
                injectionSickness = 0f,
                injectable = true,
                onInject = (ml, limb) =>
                {
                    //Target dosage of 25 results in 300 seconds or 5 minutes.
                    float dosageTime = ml * 12f;
                    LimbNecrosisStatus limbNecrosis = limb.GetStatus<LimbNecrosisStatus>();

                    limbNecrosis.antiNecroticTime += dosageTime;
                    
                    //Simply disinfect when used on a non-necrotic limb.
                    if (!limbNecrosis.hasNecrosed)
                    {
                        limb.disinfectionTime += dosageTime;
                    }
                }
            });
        }
        private void registerLimbIcons()
        {

            Sprite NecrosisIcon = AssetLoader.LoadEmbeddedSprite("Images.NecrosisIcon.png");

            WoundViewRegistry.RegisterLimbIcon<LimbNecrosisStatus>((limb, status) =>
            {
                if (!status.hasNecrosed || status.antiNecroticTime > 0) return null;
                return new WoundViewIconDefinition
                {
                    Icon = NecrosisIcon,
                    Color = Color.white,
                    TooltipName = "Necrosis",
                    TooltipDescription = "Your " + limb.fullName + " has necrosed. It will not heal naturally and will spread infections quickly to surrounding limbs."
                };
            });

            Sprite NecrosisRegressionIcon = AssetLoader.LoadEmbeddedSprite("Images.NecrosisRegressionIcon.png");

            WoundViewRegistry.RegisterLimbIcon<LimbNecrosisStatus>((limb, status) =>
            {
                if (!status.hasNecrosed || status.antiNecroticTime == 0) return null;
                return new WoundViewIconDefinition
                {
                    Icon = NecrosisRegressionIcon,
                    Color = Color.white,
                    TooltipName = "Necrosis In Regression",
                    TooltipDescription = "Your " + limb.fullName + " has necrosed, but a powerful anti-necrotic is working to reverse it."
                };
            });
        }

        private void registerItems()
        {
            Sprite antiNecroticSyringeSprite = AssetLoader.LoadEmbeddedSprite("Images.antinecroticSyringe.png");
            Sprite antiNecroticSyringeMaskSprite = AssetLoader.LoadEmbeddedSprite("Images.antinecroticSyringeInner.png");
            ItemRegistry.Register(
                "antinecroticsyringe",
                new CustomItemInfo
                {
                    fullName = "Anti-Necrotic Syring",
                    description = "A syringe containing anti-necrotic serum.",
                    category = "drug",
                    weight = 0.3f,
                    scaleWeightWithCondition = true,
                    destroyAtZeroCondition = false,
                    usableOnLimb = true,
                    capacity = 100f,
                    value = 1,
                    tags = "medicine",
                    autoFill = false,
                    rec = new Recognition(12),
                    LiquidMask = antiNecroticSyringeMaskSprite,
                    defaultContents = new List<LiquidStack> { new LiquidStack("antinecrotic", 100f) },
                    useLimbAction = (limb, item) =>
                    {
                        if (limb.prostheticInfo.hasProsthetic)
                        {
                            return;
                        }
                        Sound.Play("syringe", limb.body.transform.position, false, true, null, 1f, 1f, false, false);
                        item.GetComponent<WaterContainerItem>().Inject(limb, 25f);
                    }
                },
                antiNecroticSyringeSprite
            );

            Sprite expieLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.ExpieLimbLiving.png");
            ItemRegistry.Register(
                "expielimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-01 Limb",
                    description = "A severed limb from a SAW-01 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly.",
                    category = "custom",
                    weight = 2.0f,
                    value = 8,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 0f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                expieLimbLivingSprite
            );

            Sprite expieLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.ExpieLimbDead.png");
            ItemRegistry.Register(
                "expielimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-01 Limb",
                    description = "A severed limb from a SAW-01 subject. Heavily decayed and unusable without large amounts of anti-necrotics.",
                    category = "custom",
                    weight = 2.0f,
                    value = 2,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 0f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                expieLimbDeadSprite
            );

            Sprite milkyLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.MilkyLimbLiving.png");
            ItemRegistry.Register(
                "milkylimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-03 Limb",
                    description = "A severed limb from a SAW-03 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly.",
                    category = "custom",
                    weight = 2.0f,
                    value = 8,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 1f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                milkyLimbLivingSprite
            );

            Sprite milkyLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.MilkyLimbDead.png");
            ItemRegistry.Register(
                "milkylimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-03 Limb",
                    description = "A severed limb from a SAW-03 subject. Heavily decayed and unusable without large amounts of anti-necrotics.",
                    category = "custom",
                    weight = 2.0f,
                    value = 2,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 1f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                milkyLimbDeadSprite
            );

            Sprite duneLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.DuneLimbLiving.png");
            ItemRegistry.Register(
                "dunelimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-12 Limb",
                    description = "A severed limb from a SAW-12 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly.",
                    category = "custom",
                    weight = 2.0f,
                    value = 8,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 2f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                duneLimbLivingSprite
            );

            Sprite duneLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.DuneLimbDead.png");
            ItemRegistry.Register(
                "dunelimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-12 Limb",
                    description = "A severed limb from a SAW-12 subject. Heavily decayed and unusable without large amounts of anti-necrotics.",
                    category = "custom",
                    weight = 2.0f,
                    value = 2,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 2f,
                    },
                    useAction = limbToYellowFlesh,
                    useLimbAction = attachFleshLimb
                },
                duneLimbDeadSprite
            );
        }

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
                    connectedLimb.Reattach();
                    Sound.Play("gore", limb.body.transform.position, false, true, null, 1f, 1f, false, false);

                    foreach (Limb lowerLimb in TourniquetScript.GetLowerLimbs(connectedLimb, null))
                    {
                        LimbCharStatus lowerLimbCharStatus = lowerLimb.GetStatus<LimbCharStatus>();
                        lowerLimbCharStatus.limbCharType = limbCharType;
                        lowerLimb.GetComponent<SpriteRenderer>().sprite = charLimbSpriteLookup[limbCharType][lowerLimbCharStatus.id];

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
}