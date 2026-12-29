using BepInEx;
using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using CUCoreLib.Saving;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;



namespace CULimbGrafting
{
    internal class Patches
    {
        [HarmonyPatch(typeof(ConsoleScript))]
        internal static class ConsolePatch
        {
            [HarmonyPatch(nameof(ConsoleScript.Start))]
            [HarmonyPostfix]
            private static void StartPatch()
            {
                ConsoleScript.instance.LogToConsole($"Loaded {Plugin.ModName} (v{Plugin.ModVersion})");
            }
        }

        [HarmonyPatch(typeof(Item))]
        internal static class ItemPatch
        {
            [HarmonyPatch(nameof(Item.Update))]
            [HarmonyPrefix]
            static bool ModCustomItemUpdate(Item __instance)
            {
                float isDecayed = ItemRegistry.GetCustomData(__instance, "isDecayed", 100f);
                if (isDecayed == 0 && __instance.condition <= 0f)
                {
                    Item decayedLimb = CustomInstantiate.InstantiateReturn(__instance.id + "dead", __instance.transform.position, __instance.transform.rotation).GetComponent<Item>();

                    Container parentContainer = __instance.ParentContainer();
                    InventorySlot slot = null;
                    if (parentContainer)
                    {
                        parentContainer.UnloadItem(__instance);
                        parentContainer.LoadItem(decayedLimb);
                    }
                    else if (__instance.transform.parent && __instance.transform.parent.TryGetComponent<InventorySlot>(out slot))
                    {
                        slot.limb.body.DropItem(slot.slot);
                        slot.limb.body.PickUpItem(decayedLimb, slot.slot, true);
                    }
                    UnityEngine.Object.Destroy(__instance.gameObject);
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(AmputationMinigame))]
        internal static class AmputationMinigamePatch
        {
            [HarmonyPatch(nameof(AmputationMinigame.Update))]
            [HarmonyPrefix]
            static void AmputationMinigamePrefix(AmputationMinigame __instance)
            {
                if (__instance.cutProgress >= 1f && !__instance.limb.prostheticInfo.hasProsthetic)
                {
                    int limbLength = 0;
                    bool limbHasNecrosis = false;
                    int limbcharType = __instance.limb.GetStatus<LimbCharStatus>().limbCharType;
                    foreach (Limb limb in TourniquetScript.GetLowerLimbs(__instance.limb, null))
                    {
                        if (!limb.dismembered && !limb.prostheticInfo.hasProsthetic)
                        {
                            limbLength++;
                            if (limb.GetStatus<LimbNecrosisStatus>().hasNecrosed)
                            {
                                limbHasNecrosis = true;
                            }
                        }
                    }

                    if (limbLength > 0)
                    {
                        if (limbLength == 3)
                        {
                            if (limbHasNecrosis)
                            {
                                CustomInstantiate.InstantiateReturn(LimbUtilities.charDeadLimbIdsLookup[limbcharType], __instance.limb.transform.position, Quaternion.Euler(0f, 0f, UnityEngine.Random.value * 360f));
                            }
                            else
                            {
                                CustomInstantiate.InstantiateReturn(LimbUtilities.charLivingLimbIdsLookup[limbcharType], __instance.limb.transform.position, Quaternion.Euler(0f, 0f, UnityEngine.Random.value * 360f));
                            }
                        }
                        else
                        {
                            Limb[] lowerLimbs = TourniquetScript.GetLowerLimbs(__instance.limb).ToArray();
                            for (int i = 0; i < limbLength; i++)
                            {
                                CustomInstantiate.InstantiateReturn("experimentflesh", lowerLimbs[i].transform.position, Quaternion.Euler(0f, 0f, UnityEngine.Random.value * 360f));
                            }
                        }
                    }
                }
            }
        }

        [HarmonyPatch(typeof(Body))]
        internal static class BodyPatches
        {
            [HarmonyPatch(nameof(Body.Update))]
            [HarmonyPostfix]
            static void UpdatePostfix(Body __instance)
            {
                int numNecroticLimbs = 0;
                //float maxMood = 100;
                BodyBloodStatus bloodStatuts = __instance.GetStatus<BodyBloodStatus>();
                __instance.bloodScale = bloodStatuts.bloodScaleBase;

                foreach (Limb limb in __instance.limbs)
                {
                    if (limb.GetStatus<LimbNecrosisStatus>().hasNecrosed)
                    {
                        numNecroticLimbs++;
                    }

                    if (limb.dismembered || limb.prostheticInfo.hasProsthetic)
                    {
                        __instance.bloodScale -= 0.016666666f * bloodStatuts.bloodScaleBase;
                    }

                    //if (limb.dismembered)
                    //{
                    //    maxMood -= 5;
                    //}
                    //else if (limb.prostheticInfo.hasProsthetic)
                    //{
                    //    maxMood -= 3;
                    //}
                }

                //Not sure if I should include this.
                //if (__instance.happiness > maxMood)
                //{
                //    __instance.happiness = maxMood;
                //}

                Sprite necrosisIcon = AssetLoader.LoadEmbeddedSprite("Images.NecrosisMoodle.png");
                if (numNecroticLimbs > 0)
                {
                    MoodleRegistry.AddMoodle(3, necrosisIcon, "Necrosis", "One or more of your limbs has become necrotic. The situation is critical, amputate immediately!", true);
                }

                if (bloodStatuts.prevBloodVolume != __instance.bloodVolume)
                {
                    //Plugin.Logger.LogInfo($"Blood volume: {__instance.bloodVolume}");
                    //Plugin.Logger.LogInfo($"Blood scale: {__instance.bloodScale}");
                    //Plugin.Logger.LogInfo($"Blood difference: {__instance.bloodVolume - bloodStatuts.prevBloodVolume}");
                    //Plugin.Logger.LogInfo($"Blood scaled difference: {(__instance.bloodVolume - bloodStatuts.prevBloodVolume) / __instance.bloodScale}");
                    //Plugin.Logger.LogInfo($"Blood new blood volume: {bloodStatuts.prevBloodVolume + ((__instance.bloodVolume - bloodStatuts.prevBloodVolume) / __instance.bloodScale)}");
                    __instance.bloodVolume = bloodStatuts.prevBloodVolume + ((__instance.bloodVolume - bloodStatuts.prevBloodVolume) / __instance.bloodScale);
                    bloodStatuts.prevBloodVolume = __instance.bloodVolume;
                }
                //Plugin.bullshit.transform.SetParent(PlayerCamera.main.body.limbs[0].transform);
                //Plugin.Logger.LogInfo($"Bullshit posBase: {Plugin.bullshit.transform.position}");
                //Plugin.bullshit.SetPosition(0, __instance.limbs[0].transform.position);
                //Plugin.bullshit.SetPosition(1, __instance.limbs[14].transform.position);
            }
            [HarmonyPatch(nameof(Body.Awake))]
            [HarmonyPostfix]
            static void AwakePostfix(Body __instance)
            {
                //Plugin.Logger.LogInfo($"Insulation for character {__instance.charType}: {__instance.GetTotalInsulation()}");
                int limbIDs = 0;
                foreach (Limb limb in __instance.limbs)
                {
                    LimbUtilities.limbApplyCharacterStats(limb, limb.body.charType, false);
                    limb.GetStatus<LimbCharStatus>().id = limbIDs;
                    limbIDs++;
                }

                BodyBloodStatus bloodStatuts = __instance.GetStatus<BodyBloodStatus>();
                bloodStatuts.prevBloodVolume = 100f;
                bloodStatuts.bloodScaleBase = __instance.bloodScale;

                //GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Special/PickupLine"), Vector2.zero, Quaternion.identity);
                //Plugin.bullshit = MiscUtilities.createLineRenderer(null, "bloodVesselLine", new Color(0f, 0f, 1f), new Vector3(-10f, 0f, 0f), new Vector3(10f, 0f, 0f));
                //Plugin.Logger.LogInfo($"Bullshit posBase: {Plugin.bullshit.transform.position}");
                //Plugin.bullshit.transform.SetParent(PlayerCamera.main.body.limbs[0].transform);
                //Vector2 startsPos = new Vector2(-173.56f, 250.00f);
                //Vector2 endsPos = new Vector2(-115.00f, 250.00f);
                //for (int i = 0; i < 5; i++)
                //{
                //    MiscUtilities.createLineRenderer(null, "bloodVesselLine", new Color(0f, 0f, 1f), new Vector3(startsPos.x, startsPos.y, 1f), new Vector3(endsPos.x, endsPos.y, 1f));
                //    //Minigame.game.spawnedMiniGame.
                //    //this.bloodVesselEnds[i].GetComponent<CanvasRenderer>()
                //    startsPos.y -= 100;
                //    endsPos.y -= 100;
                //}
            }

            [HarmonyPatch(nameof(Body.HandlePeriodicChecks))]
            [HarmonyPrefix]
            private static void HandlePeriodicChecksPrefix(Body __instance, out float __state)
            {
                __state = __instance.halfSecondCheckTime + Time.unscaledDeltaTime;
            }
            [HarmonyPatch(nameof(Body.HandlePeriodicChecks))]
            [HarmonyPostfix]
            private static void HandlePeriodicChecksPostfix(Body __instance, float __state)
            {
                if (__state > 0.5f)
                {
                    //Plugin.Logger.LogInfo($"Bonus movement before: {__instance.bonusMovement}");
                    foreach (Limb limb in __instance.limbs)
                    {
                        //float encumberancePre = __instance.maxEncumberance;
                        if (!limb.dismembered && !limb.prostheticInfo.hasProsthetic)
                        {
                            LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
                            __instance.bonusMovement += limbCharStatus.bonusMobility;
                            __instance.bonusStrength += limbCharStatus.bonusStrength;
                            __instance.maxEncumberance += limbCharStatus.bonusEncumberance;
                        }
                    }
                    __instance.overEncumberance = Mathf.Clamp01(__instance.totalEncumberance / __instance.maxEncumberance - 1f);
                    //Plugin.Logger.LogInfo($"Bonus movement after: {__instance.bonusMovement}");
                }
            }

            [HarmonyPatch(nameof(Body.GetTotalInsulation))]
            [HarmonyPostfix]
            private static void GetTotalInsulationPostfix(Body __instance, ref float __result)
            {
                //Plugin.Logger.LogInfo($"Insulation before: {__result}");
                if (__instance.charType == 2)
                {
                    __result += 0.5f;
                }
                foreach (Limb limb in __instance.limbs)
                {
                    if (!limb.dismembered && !limb.prostheticInfo.hasProsthetic)
                    {
                        LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
                        __result += limbCharStatus.insulation;
                    }
                }
                //Plugin.Logger.LogInfo($"Insulation after: {__result}");
            }

            //private class TakeANapState
            //{
            //    public Item hand1Item;
            //    public Item hand2Item;
            //}
            //
            //[HarmonyPatch(nameof(Body.TakeANap))]
            //[HarmonyPrefix]
            //static void TakeANapPrefix(Body __instance, out TakeANapState __state)
            //{
            //    __state = new TakeANapState();
            //    __state.hand1Item = __instance.GetItem(0);
            //    __state.hand2Item = __instance.GetItem(1);
            //}
            //
            //[HarmonyPatch(nameof(Body.TakeANap))]
            //[HarmonyPostfix]
            //static void TakeANapPostfix(Body __instance, TakeANapState __state)
            //{
            //    if (__instance.limbs[5].GetStatus<LimbCharStatus>().limbCharType == 3 && __state.hand1Item)
            //    {
            //        __instance.PickUpItem(__state.hand1Item, 0, true);
            //    }
            //    if (__instance.limbs[8].GetStatus<LimbCharStatus>().limbCharType == 3 && __state.hand2Item)
            //    {
            //        __instance.PickUpItem(__state.hand2Item, 1, true);
            //    }
            //}
        }

        [HarmonyPatch(typeof(Limb))]
        internal static class LimbPatches
        {
            private class LimbUpdateState
            {
                public float boneHealTimerPre;
                public float bleedAmountPre;
            }

            [HarmonyPatch(nameof(Limb.Update))]
            [HarmonyPrefix]
            static void UpdatePrefix(Limb __instance, out LimbUpdateState __state)
            {
                __state = new LimbUpdateState();
                __state.boneHealTimerPre = __instance.boneHealTimer;
                __state.bleedAmountPre = __instance.bleedAmount;
            }

            [HarmonyPatch(nameof(Limb.Update))]
            [HarmonyPostfix]
            static void UpdatePostfix(Limb __instance, LimbUpdateState __state)
            {
                LimbNecrosisStatus limbNecrosis = __instance.GetStatus<LimbNecrosisStatus>();
                if (__instance.infectionAmount >= 100f && !__instance.isVital && !__instance.isAbdomen)
                {
                    limbNecrosis.hasNecrosed = true;
                }

                if (limbNecrosis.antiNecroticTime > 0f)
                {
                    limbNecrosis.antiNecroticTime -= Time.deltaTime;
                    limbNecrosis.accumulatedAntiNecroticTime += Time.deltaTime;
                    if (limbNecrosis.hasNecrosed && limbNecrosis.accumulatedAntiNecroticTime >= 300f)
                    {
                        LimbUtilities.limbRemoveNecrosis(__instance);
                        __instance.infected = true;
                        __instance.infectionAmount = 90f;
                        __instance.disinfectionTime += limbNecrosis.antiNecroticTime;
                    }
                    if (limbNecrosis.antiNecroticTime <= 0f)
                    {
                        limbNecrosis.antiNecroticTime = 0f;
                        limbNecrosis.accumulatedAntiNecroticTime = 0f;
                    }
                }

                if (limbNecrosis.hasNecrosed)
                {
                    __instance.infected = false;
                    __instance.infectionAmount = 0;
                    __instance.muscleHealth = 0;
                    __instance.skinHealth = 0;
                    __instance.pain = 0;
                    __instance.boneHealTimer = __state.boneHealTimerPre;
                    if (__instance.bandageSlowAmount == 0f)
                    {
                        __instance.bleedAmount = __state.bleedAmountPre;
                    }

                    if (limbNecrosis.antiNecroticTime == 0)
                    {
                        __instance.body.septicShock += 0.5f * Time.deltaTime * WorldGeneration.GetRunSettingFloat("infectionspeed");
                        foreach (Limb limb in __instance.connectedLimbs)
                        {
                            if (!limb.GetStatus<LimbNecrosisStatus>().hasNecrosed)
                            {
                                limb.infected = true;
                                limb.infectionAmount += 1.0f * Time.deltaTime / 60f * WorldGeneration.GetRunSettingFloat("infectionspeed");
                            }
                        }
                        foreach (Limb limb in TourniquetScript.GetLowerLimbs(__instance, null))
                        {
                            LimbNecrosisStatus lowerLimbNecrosis = limb.GetStatus<LimbNecrosisStatus>();
                            if (!lowerLimbNecrosis.hasNecrosed)
                            {
                                limb.infected = true;
                                limb.infectionAmount += 2.0f * Time.deltaTime / 60f * WorldGeneration.GetRunSettingFloat("infectionspeed");
                                lowerLimbNecrosis.isBelowNecrosed = true;
                            }
                        }
                    }
                }
            }

            [HarmonyPatch(nameof(Limb.BreakBone))]
            [HarmonyPrefix]
            static bool BreakBonePrefix(Limb __instance)
            {
                if (__instance.GetStatus<LimbCharStatus>().limbCharType == 3 && UnityEngine.Random.Range(0f, 1f) > 0.5)
                {
                    return false;
                }
                return true;
            }

            [HarmonyPatch(nameof(Limb.Dislocate))]
            [HarmonyPrefix]
            static bool DislocatePrefix(Limb __instance)
            {
                if (__instance.GetStatus<LimbCharStatus>().limbCharType == 3)
                {
                    if (UnityEngine.Random.Range(0f, 1f) > 0.5)
                    {
                        return false;
                    }
                }
                return true;
            }

            [HarmonyPatch(nameof(Limb.GetInfectionSpeed))]
            [HarmonyPostfix]
            static void GetInfectionSpeedPostfix(Limb __instance, ref float __result)
            {
                LimbNecrosisStatus limbNecrosis = __instance.GetStatus<LimbNecrosisStatus>();
                //Override infection regression if an anti-necrotic has been used.
                if (limbNecrosis.antiNecroticTime > 0f)
                {
                    __result = -20f;
                }
                //Cancel out any infection speed reduction if below a necrosed limb segment.
                else if (limbNecrosis.isBelowNecrosed)
                {
                    float negativeInfectionRes = __instance.body.curImmunityMult;
                    if (__instance.disinfectionTime > 0f)
                    {
                        negativeInfectionRes -= 1.7f;
                    }
                    __result = (__result / negativeInfectionRes) * 5.0f;
                }
            }

            [HarmonyPatch(nameof(Limb.totalForce), MethodType.Getter)]
            [HarmonyPostfix]
            private static void GetTotalForcePostfix(Limb __instance, ref float __result)
            {
                LimbCharStatus limbCharStatus = __instance.GetStatus<LimbCharStatus>();
                if (__instance.isLegLimb)
                {
                    __result *= (1f + limbCharStatus.bonusMobility);
                }
                else
                {
                    __result *= (1f + limbCharStatus.bonusStrength);
                }
            }

            [HarmonyPatch(nameof(Limb.Heal))]
            [HarmonyPostfix]
            static void HealPostfix(Limb __instance)
            {
                LimbUtilities.limbRemoveNecrosis(__instance);
                LimbCharStatus limbCharStatus = __instance.GetStatus<LimbCharStatus>();
                if (!__instance.prostheticInfo.hasProsthetic && limbCharStatus.limbCharType == -1)
                {
                    limbCharStatus.limbCharType = __instance.body.charType;
                }
            }

            [HarmonyPatch(nameof(Limb.ApplyProstheticValues))]
            [HarmonyPostfix]
            static void ApplyProstheticValuesPostfix(Limb __instance, Limb.ProstheticInfo prosthetic)
            {
                //Placeholder limb type for now. May change in the future.
                __instance.GetStatus<LimbCharStatus>().limbCharType = -1;
            }

            [HarmonyPatch(nameof(Limb.Dismember))]
            [HarmonyPostfix]
            static void DismemberPostfix(Limb __instance)
            {
                foreach (Limb limb in TourniquetScript.GetLowerLimbs(__instance, null))
                {
                    LimbUtilities.limbRemoveNecrosis(limb);
                    LimbCharStatus limbCharStatus = limb.GetStatus<LimbCharStatus>();
                    limbCharStatus.limbCharType = -1;
                    limb.GetComponent<SpriteRenderer>().sprite = LimbUtilities.charLimbSpriteLookup[limb.body.charType][limbCharStatus.id];
                }
            }

            [HarmonyPatch(nameof(Limb.GetArmorReduction))]
            [HarmonyPostfix]
            static void GetArmorReductionPostfix(Limb __instance, ref float __result)
            {
                LimbCharStatus limbCharStatus = __instance.GetStatus<LimbCharStatus>();

                //Cancel out Dune's inherent armor bonus
                __result -= __instance.body.bonusLimbProtection;

                //Add the limb's bonus armor
                __result += limbCharStatus.armor;

            }
        }

        [HarmonyPatch(typeof(PlayerCamera))]
        internal static class PlayerCameraPatches
        {
            private class InputHandlingState
            {
                public Item mainHandItem;
            }

            [HarmonyPatch(nameof(PlayerCamera.HandleInput))]
            [HarmonyPrefix]
            static void HandleInputPrefix(PlayerCamera __instance, out InputHandlingState __state)
            {
                //Block milky from using marksman hotkeys when they shouldn't be able too by dropping the gun.
                __state = new InputHandlingState();
                __state.mainHandItem = null;
                if (__instance.body.charType == 1)
                {
                    if ((Input.GetKeyDown(KeyBinds.GetBind("marksmanrack")) || Input.GetKeyDown(KeyBinds.GetBind("marksmanunload"))) && __instance.body.HoldingItem(__instance.body.handSlot))
                    {
                        __state.mainHandItem = __instance.body.GetItem(__instance.body.handSlot);
                        __instance.body.DropItem(__instance.body.handSlot);
                    }
                }
            }
            [HarmonyPatch(nameof(PlayerCamera.HandleInput))]
            [HarmonyPostfix]
            static void HandleInputPostfix(PlayerCamera __instance, InputHandlingState __state)
            {
                //Pick the gun back up if it was dropped.
                if (__state.mainHandItem)
                {
                    __instance.body.PickUpItem(__state.mainHandItem, __instance.body.handSlot, true);
                }

                //Handle the marksman kotkeys based on the limb type of the main hand.
                if (__instance.body.slots[__instance.body.handSlot].limb.GetStatus<LimbCharStatus>().limbCharType == 1)
                {
                    if (Input.GetKeyDown(KeyBinds.GetBind("marksmanrack")))
                    {
                        __instance.GunRack();
                    }
                    if (Input.GetKeyDown(KeyBinds.GetBind("marksmanunload")))
                    {
                        __instance.GunEjectMag();
                    }
                }

                if (CUCoreUtils.GetFriendlyKeyBind("V").IsPressed())
                {
                    __instance.SwitchHands();
                }
            }
        }

        [HarmonyPatch(typeof(WoundView))]
        internal static class WoundViewPatches
        {
            [HarmonyPatch(nameof(WoundView.UpdateView))]
            [HarmonyPostfix]
            static void HandleInputPostfix(WoundView __instance)
            {
                __instance.bleedText.text = ((__instance.body.totalBleedSpeed > 0.0001f) ? string.Format("{0:0.00}l/m", __instance.body.bloodToLiters(__instance.body.totalBleedSpeed) * 60f) : "");
                __instance.FlashText(__instance.bleedText, __instance.body.totalBleedSpeed > 0.06f);
            }
        }

        //[HarmonyPatch(typeof(Openable))]
        //internal static class OpenablePatches
        //{
        //    [HarmonyPatch(nameof(Openable.OnUse))]
        //    [HarmonyPrefix]
        //    static bool OnUsePrefix(Openable __instance)
        //    {
        //        //MiscUtilities.printComponents(__instance.gameObject);
        //        //List<ValueTuple<string, ItemInfo>> itemInfos = ItemLootPool.AllItemsFromPool("drug");
        //        //for (int i = 0; i < itemInfos.Count; i++)
        //        //{
        //        //    Plugin.Logger.LogInfo($"Item {i}: {itemInfos[i].Item1}"); 
        //        //}
        //        //BuildingEntity building = __instance.GetComponent<BuildingEntity>();
        //        //for (int i = 0; i < building.itemCategoriesToAdd.Length; i++)
        //        //{
        //        //    Plugin.Logger.LogInfo($"Item Category {i}: {building.itemCategoriesToAdd[i]}");
        //        //}
        //        __instance.GetComponent<BuildingEntity>().health = 0f;
        //        return false;
        //    }
        //}

        //[HarmonyPatch(typeof(InventorySlot))]
        //internal static class InventorySlotPatches
        //{
        //
        //    [HarmonyPatch(nameof(InventorySlot.Update))]
        //    [HarmonyPrefix]
        //    static bool UpdatePrefix(InventorySlot __instance)
        //    {
        //        if (__instance.isHand && !__instance.body.conscious && __instance.limb.GetStatus<LimbCharStatus>().limbCharType == 3)
        //        {
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        [HarmonyPatch(typeof(CorpseScript))]
        internal static class CorpseScriptPatches
        {
            [HarmonyPatch(nameof(CorpseScript.Awake))]
            [HarmonyPrefix]
            static void AwakePrefix(CorpseScript __instance)
            {
                if (!__instance.animalCorpse)
                {
                    int length = __instance.startSprites.Length;
                    Array.Resize(ref __instance.startSprites, length + 1);
                    __instance.startSprites[length] = AssetLoader.LoadEmbeddedSprite("Images.DuneCorpse.png"); 
                }
            }
            [HarmonyPatch(nameof(CorpseScript.Start))]
            [HarmonyPostfix]
            static void StartPostfix(CorpseScript __instance)
            {
                if (!__instance.animalCorpse)
                {
                    BuildingEntity buildingEntity = __instance.GetComponent<BuildingEntity>();
                    buildingEntity.alwaysDrop = new ItemDrop[0];
                }
            }
            [HarmonyPatch(nameof(CorpseScript.OnDestroy))]
            [HarmonyPostfix]
            static void OnDestroyPostfix(CorpseScript __instance)
            {
                if (!__instance.animalCorpse)
                {
                    int yellowFleshCount = 1;
                    if (UnityEngine.Random.Range(0f, 1f) > 0.5)
                    {
                        yellowFleshCount += 2;
                    }

                    bool flag = Vector2.Distance(__instance.transform.position, PlayerCamera.main.body.transform.position) < 8f;
                    for (int i = 0; i < yellowFleshCount; i++)
                    {
                        GameObject newYellowFlesh = CustomInstantiate.InstantiateReturn("experimentflesh", __instance.transform.position, Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f)));
                        newYellowFlesh.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.Range(-7f, 7f), UnityEngine.Random.Range(-7f, 7f));
                        newYellowFlesh.GetComponent<Item>().SetCondition(UnityEngine.Random.Range(0f, 1f));
                        if (flag)
                        {
                            newYellowFlesh.AddComponent<FreshItemDrop>();
                        }
                    }

                    if (yellowFleshCount == 1)
                    {
                        int limbDropCount = 1;
                        int corpseCharType = MiscUtilities.getCharIdFromCorpseSprite(__instance);
                        if (corpseCharType == 3)
                        {
                            limbDropCount++;
                        }
                        for (int i = 0; i < limbDropCount; i++)
                        {
                            GameObject newLimb = CustomInstantiate.InstantiateReturn(LimbUtilities.charDeadLimbIdsLookup[corpseCharType], __instance.transform.position, Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f)));
                            newLimb.GetComponent<Rigidbody2D>().velocity = new Vector2(UnityEngine.Random.Range(-7f, 7f), UnityEngine.Random.Range(-7f, 7f));
                            newLimb.GetComponent<Item>().SetCondition(UnityEngine.Random.Range(0.5f, 1f));
                            if (flag)
                            {
                                newLimb.AddComponent<FreshItemDrop>();
                            }
                        }
                    }
                }
            }
        }

        [HarmonyPatch(typeof(TraderScript))]
        internal static class TraderScriptPatches
        {
            [HarmonyPatch(nameof(TraderScript.Start))]
            [HarmonyPostfix]
            static void StartPostfix(TraderScript __instance)
            {
                ItemDrop limbDrop1 = new ItemDrop();
                limbDrop1.id = LimbUtilities.charLivingLimbIdsLookup[__instance.character];
                limbDrop1.conditionMin = 0.75f;
                limbDrop1.conditionMax = 1f;
                limbDrop1.chance = 1f;

                ItemDrop limbDrop2 = new ItemDrop();
                limbDrop2.id = LimbUtilities.charLivingLimbIdsLookup[__instance.character];
                limbDrop2.conditionMin = 0.25f;
                limbDrop2.conditionMax = 0.75f;
                limbDrop2.chance = 0.4f;

                int arrayLength = __instance.build.itemsDropOnDestroy.Length;
                Array.Resize(ref __instance.build.itemsDropOnDestroy, arrayLength + 2);

                __instance.build.itemsDropOnDestroy[arrayLength] = limbDrop1;
                __instance.build.itemsDropOnDestroy[arrayLength + 1] = limbDrop2;
            }

            [HarmonyPatch(nameof(TraderScript.GenerateInventory))]
            [HarmonyPostfix]
            static void GenerateInventoryPostfix(TraderScript __instance)
            {
                if (__instance.character == 2)
                {
                    int numLimbs = 0;
                    if (UnityEngine.Random.Range(0f, 1f) < 0.3f)
                    {
                        numLimbs++;
                    }
                    if (UnityEngine.Random.Range(0f, 1f) < 0.15f)
                    {
                        numLimbs++;
                    }

                    if (numLimbs > 0)
                    {
                        for (int i = 0; i < numLimbs; i++)
                        {
                            float prefRandom = UnityEngine.Random.Range(0f, 1f);
                            TraderScript.TraderItemPreference pref = TraderScript.TraderItemPreference.WantsTrade;
                            if (prefRandom > 0.66f)
                            {
                                pref = TraderScript.TraderItemPreference.Indifferent;
                            }
                            else if (prefRandom > 0.33f)
                            {
                                pref = TraderScript.TraderItemPreference.WantsKeep;
                            }

                            ValueTuple<string, ItemInfo> itemTuple = ItemLootPool.RandomFromPool("limb");
                            __instance.items.Add(new TraderItem
                            {
                                preference = pref,
                                id = itemTuple.Item1,
                                bought = false,
                                value = itemTuple.Item2.DefaultValue()
                            });
                        }
                        __instance.items = __instance.items.OrderBy<TraderItem, int>((TraderItem x) => (int)x.preference).ToList<TraderItem>();
                    }
                }
            }
        }

        static AdaptiveButton newButton;
        static bool createdNew = false;

        [HarmonyPatch(typeof(AdaptiveButton))]
        internal static class AdaptiveButtonPatches
        {
            [HarmonyPatch(nameof(AdaptiveButton.Start))]
            [HarmonyPostfix]
            static void StartPostfix(AdaptiveButton __instance)
            {
                if (__instance.action == AdaptiveButton.MenuAction.Settings)
                {
                    //__instance.rect.anchoredPosition = new Vector2(100f, 100f);
                    //MiscUtilities.printComponents(__instance.gameObject);
                    Plugin.Logger.LogInfo($"Button made!");
                    GameObject newButton = MiscUtilities.createUIElement(__instance.transform.parent, "AchievementButton", AssetLoader.LoadEmbeddedSprite("images.Achievements.star.png"), new Vector2(-340f, 480f), 1.5f);
                    newButton.AddComponent<AchievementButtton>();
                    //AdaptiveButton newAdaptiveButton = newButton.AddComponent<AdaptiveButton>();
                    //newAdaptiveButton.action = AdaptiveButton.MenuAction.Settings;
                    //newAdaptiveButton.overlay = __instance.overlay;
                    //newAdaptiveButton.text = __instance.text;
                    //newAdaptiveButton.overlay = UnityEngine.Object.Instantiate(__instance.overlay, newButton.transform);
                    //newAdaptiveButton.overlay.sprite = AssetLoader.LoadEmbeddedSprite("images.Achievements.tweezers.png");
                    //newAdaptiveButton.overlay.color = Color.red;
                    //newAdaptiveButton.text.text = "TEST";
                    //if (!createdNew)
                    //{
                    //    Plugin.Logger.LogInfo($"Ah!");
                    //    GameObject newButton = UnityEngine.Object.Instantiate(__instance.gameObject, __instance.transform.parent);
                    //    createdNew = true;
                    //    newButton.transform.position = newButton.transform.position - new Vector3(100f, 100f, 0);
                    //    newButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(100f, 100f);
                    //    newButton.GetComponent<Image>().sprite = AssetLoader.LoadEmbeddedSprite("images.Achievements.tweezers.png");
                    //    //newButton.GetComponent<Image>().positionWithLayout = new Vector3(100f, 100f, 0);
                    //    newButton.GetComponent<AdaptiveButton>().overlay.sprite = AssetLoader.LoadEmbeddedSprite("images.Achievements.tweezers.png");
                    //}

                    //if (newButton == null)
                    //{
                    //    Plugin.Logger.LogInfo($"NULL!");
                    //}
                    //Plugin.Logger.LogInfo($"Ah2!");
                    //newButton.name = "achiementsButton";
                    //Plugin.Logger.LogInfo($"Ah3!");
                    //newButton.rect.anchoredPosition = Vector2.zero;
                    //Plugin.Logger.LogInfo($"Ah4!");
                    //newButton.overlay.sprite = AssetLoader.LoadEmbeddedSprite("images.Achievements.tweezers.png");
                    //Plugin.Logger.LogInfo($"Ah5!");
                }
                //Plugin.Logger.LogInfo($"--- Logging AdaptiveButton objects ---");
                //MiscUtilities.printChildren(__instance.gameObject);
                //if (__instance.transform.parent)
                //{
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent components ---");
                //    MiscUtilities.printComponents(__instance.transform.parent.gameObject);
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent child objects ---");
                //    MiscUtilities.printChildren(__instance.transform.parent.gameObject);
                //}
                //if (__instance.transform.parent.parent)
                //{
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent LEVEL 2 components ---");
                //    MiscUtilities.printComponents(__instance.transform.parent.parent.gameObject);
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent LEVEL 2 child objects ---");
                //    MiscUtilities.printChildren(__instance.transform.parent.parent.gameObject);
                //}
                //if (__instance.transform.parent.parent.parent)
                //{
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent LEVEL 3 components ---");
                //    MiscUtilities.printComponents(__instance.transform.parent.parent.parent.gameObject);
                //    Plugin.Logger.LogInfo($"--- Logging AdaptiveButton parent LEVEL 3 child objects ---");
                //    MiscUtilities.printChildren(__instance.transform.parent.parent.parent.gameObject);
                //}
                //MiscUtilities.printComponents(__instance.)
            }
        }

        //[HarmonyPatch(typeof(BuildingEntity))]
        //internal static class BuildingEntityPatches
        //{
        //    [HarmonyPatch(nameof(BuildingEntity.CheckDamage))]
        //    [HarmonyPostfix]
        //    static void CheckDamagePostfix(BuildingEntity __instance)
        //    {
        //        if (__instance._health < 0.5f)
        //        {
        //            Plugin.Logger.LogInfo($"--- Item Drops ---");
        //            //foreach (ItemDrop itemDrop in __instance.itemsDropOnDestroy)
        //            //{
        //            //    Plugin.Logger.LogInfo($"Item Drop: id: {itemDrop.id}, chance: {itemDrop.chance}, condition: {itemDrop.conditionMin}-{itemDrop.conditionMax},");
        //            //}
        //            //Plugin.Logger.LogInfo($"guaranteedDropAmount: {__instance.guaranteedDropAmount}");
        //            //Plugin.Logger.LogInfo($"itemCategoriesToAdd.Length: {__instance.itemCategoriesToAdd.Length}");
        //            //for (int j = 0; j < __instance.guaranteedDropAmount; j++)
        //            //{
        //            //    List<ItemDrop> list = new List<ItemDrop>();
        //            //    foreach (string text in ItemLootPool.pool[__instance.itemCategoriesToAdd[UnityEngine.Random.Range(0, __instance.itemCategoriesToAdd.Length)]])
        //            //    {
        //            //        list.Add(new ItemDrop
        //            //        {
        //            //            id = text,
        //            //            chance = 1f,
        //            //            conditionMin = 1f,
        //            //            conditionMax = 1f
        //            //        });
        //            //    }
        //            //    ItemDrop itemDrop = list[UnityEngine.Random.Range(0, list.Count)];
        //            //    Plugin.Logger.LogInfo($"Item Drop: id: {itemDrop.id}, chance: {itemDrop.chance}, condition: {itemDrop.conditionMin}-{itemDrop.conditionMax},");
        //            //}
        //            for (int k = 0; k < __instance.alwaysDrop.Length; k++)
        //            {
        //                ItemDrop itemDrop = __instance.alwaysDrop[k];
        //                Plugin.Logger.LogInfo($"Item Drop: id: {itemDrop.id}, chance: {itemDrop.chance}, condition: {itemDrop.conditionMin}-{itemDrop.conditionMax},");
        //            }
        //        }
        //    }
        //}
    }
}
