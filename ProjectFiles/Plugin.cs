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



namespace CULimbGrafting
{
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    [BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)] 
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "com.testsubjectblue2.limbGrafting";
        public const string ModName = "Limb Grafting";
        public const string ModVersion = "1.0.0";

        internal static new ManualLogSource Logger;
        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin Instance { get; private set; } = null!;
        //public static LineRenderer bullshit;

        public void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            _harmony.PatchAll();
            Logger.LogInfo($"Plugin {ModName} is loaded!");

            initializeLookupTables();

            registerLiquids();
            registerItems();
            registerLimbIcons();
            registerKeybinds();
        }

        //A bit janky, but it works.
        private void initializeLookupTables()
        {
            for (int i = 0; i < 4; i++) {
                LimbUtilities.charLimbSpriteLookup[i] = new Sprite[15];
            }

            Body tempBody = Utils.Create("Special/Characters/Experiment", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(LimbUtilities.charLimbSpriteLookup[0], tempBody);
            copyCharacterLimbSprites(LimbUtilities.charLimbSpriteLookup[3], tempBody);
            UnityEngine.Object.Destroy(tempBody);
            tempBody = Utils.Create("Special/Characters/Milky", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(LimbUtilities.charLimbSpriteLookup[1], tempBody);
            UnityEngine.Object.Destroy(tempBody);
            tempBody = Utils.Create("Special/Characters/Dune", Vector2.zero, 0f).gameObject.GetComponentInChildren<Body>();
            copyCharacterLimbSprites(LimbUtilities.charLimbSpriteLookup[2], tempBody);
            UnityEngine.Object.Destroy(tempBody);

            LimbUtilities.initializeOrangeLimbSprites(LimbUtilities.charLimbSpriteLookup[3]);
        }

        //0 -> HeadBack
        //1 -> UpTorso
        //2 -> DownTorso
        //3 -> UpArm
        //4 -> DownArm
        //5 -> HandF
        //6 -> UpArm
        //7 -> DownArm
        //8 -> HandB
        //9 -> Thigh
        //10 -> Crus
        //11 -> Foot
        //12 -> Thigh
        //13 -> Crus
        //14 -> Foot
        private void copyCharacterLimbSprites(Sprite[] array, Body body)
        {
            for (int i = 0; i < 15; i++)
            {
                array[i] = body.limbs[i].GetComponent<SpriteRenderer>().sprite;
            }
        }

        private void registerKeybinds()
        {
            var switchMainHand = CUCoreUtils.GetFriendlyKeyBind("V");
            switchMainHand.disableInInputFields = true;
            CUCoreUtils.AllowKeybindRebind("V", "Switch main hand");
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
                    TooltipDescription = "Your " + limb.fullName + " has necrosed. It will not heal naturally and will spread infections quickly to surrounding limbs. Sepsis is rising rapidly."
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

        //Steps to add a new limb type
        //1. Modify LimbUtilities.limbApplyCharacterStats() and create a function for applying the new character limb traits.
        //2. Create limb items for dead and alive versions of the limb.
        //3. Add new addtional sprite table for the character.
        //4. Add the new limb items to the lookup tables for limb item IDs
        private void registerItems()
        {
            Sprite antiNecroticSyringeSprite = AssetLoader.LoadEmbeddedSprite("Images.antinecroticSyringe.png");
            Sprite antiNecroticSyringeMaskSprite = AssetLoader.LoadEmbeddedSprite("Images.antinecroticSyringeInner.png");
            ItemRegistry.Register(
                "antinecroticsyringe",
                new CustomItemInfo
                {
                    fullName = "Anti-Necrotic Syringe",
                    description = "A syringe containing anti-necrotic serum.",
                    category = "drug",
                    weight = 0.3f,
                    scaleWeightWithCondition = true,
                    destroyAtZeroCondition = false,
                    combineable = true,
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

            Sprite expieLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("images.ExpieLimbLiving.png");
            ItemRegistry.Register(
                "expielimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-01 Limb",
                    description = "A severed limb from a SAW-01 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 10,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 0f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                expieLimbLivingSprite
            );

            Sprite expieLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.ExpieLimbDead.png");
            ItemRegistry.Register(
                "expielimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-01 Limb",
                    description = "A severed limb from a SAW-01 subject. Heavily decayed and unusable without large amounts of anti-necrotics. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 3,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 0f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                expieLimbDeadSprite
            );

            Sprite milkyLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.MilkyLimbLiving.png");
            ItemRegistry.Register(
                "milkylimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-03 Limb",
                    description = "A severed limb from a SAW-03 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 10,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 1f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                milkyLimbLivingSprite
            );

            Sprite milkyLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.MilkyLimbDead.png");
            ItemRegistry.Register(
                "milkylimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-03 Limb",
                    description = "A severed limb from a SAW-03 subject. Heavily decayed and unusable without large amounts of anti-necrotics. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 3,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 1f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                milkyLimbDeadSprite
            );

            Sprite duneLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.DuneLimbLiving.png");
            ItemRegistry.Register(
                "dunelimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-12 Limb",
                    description = "A severed limb from a SAW-12 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 10,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 2f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                duneLimbLivingSprite
            );

            Sprite duneLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.DuneLimbDead.png");
            ItemRegistry.Register(
                "dunelimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-12 Limb",
                    description = "A severed limb from a SAW-12 subject. Heavily decayed and unusable without large amounts of anti-necrotics. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 3,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 2f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                duneLimbDeadSprite
            );

            Sprite orangeLimbLivingSprite = AssetLoader.LoadEmbeddedSprite("Images.OrangeLimbLiving.png");
            ItemRegistry.Register(
                "orangelimb",
                new CustomItemInfo
                {
                    fullName = "Healthy SAW-2 Limb",
                    description = "A severed limb from a SAW-2 subject. Amputated recently, necrosis hasn't had time to set in. Could be safely reattached if done quickly. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 12,
                    tags = "cangetwet",
                    decayMinutes = 10f,
                    CustomData =
                    {
                        ["isDecayed"] = 0f,
                        ["limbCharType"] = 3f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                orangeLimbLivingSprite
            );

            Sprite orangeLimbDeadSprite = AssetLoader.LoadEmbeddedSprite("Images.OrangeLimbDead.png");
            ItemRegistry.Register(
                "orangelimbdead",
                new CustomItemInfo
                {
                    fullName = "Decayed SAW-2 Limb",
                    description = "A severed limb from a SAW-2 subject. Heavily decayed and unusable without large amounts of anti-necrotics. Requires 12 INT to attach.",
                    category = "limb",
                    weight = 2.0f,
                    value = 3,
                    tags = "cangetwet",
                    decayMinutes = 30f,
                    CustomData =
                    {
                        ["isDecayed"] = 1f,
                        ["limbCharType"] = 3f,
                    },
                    useAction = LimbUtilities.limbToYellowFlesh,
                    useLimbAction = LimbUtilities.tryAttachFleshLimb
                },
                orangeLimbDeadSprite
            );
        }
    }

    public sealed class BodyBloodStatus : BodyStatus
    {
        public float prevBloodVolume;
        public float bloodScaleBase;
    }
}