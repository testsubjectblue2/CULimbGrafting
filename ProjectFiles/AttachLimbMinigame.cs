using CUCoreLib.Helpers;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CULimbGrafting
{
    // Embed the exported layout JSON in your mod DLL, e.g. in the .csproj
    //   <EmbeddedResource Include="UI\AttachLimbMinigame.cclui.json" />
    public class AttachLimbMinigame : Minigame
    {
        //private CUCoreUIScreen screen;
        //public bool IsOpen => screen != null && screen.IsOpen;
        //private CUCoreMinigameSession session;
        //
        //// Call from your CUCoreMinigameDefinition.Start(session).
        //// For the hand, return Minigame.HandSpriteType.Grasp from your definition's HandType(session).
        ////public void Open(CUCoreMinigameSession session)
        ////{
        ////    screen = session.CreateUIScreen(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
        ////}
        ////this.screen = CUCoreUI.Open(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
        //public override void Start(CUCoreMinigameSession session)
        //{ 
        //    //this.session = session;
        //    //this.screen = session.CreateUIScreen(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
        //    //Plugin.Logger.LogInfo($"Started!");
        //}
        //
        //public override void Update(CUCoreMinigameSession session, List<RaycastResult> uiCasts)
        //{
        //    Plugin.Logger.LogInfo($"Updated!");
        //    //session.Game.currentItem
        //    //if (session.Game.handStartedClicking)
        //    //{
        //    //    foreach (RaycastResult raycastResult in uiCasts)
        //    //    {
        //    //        if (raycastResult.gameObject.name == "limbPart") 
        //    //        {
        //    //            session.Complete();
        //    //        }
        //    //    }
        //    //}
        //}

        // Call from your CUCoreMinigameDefinition.Start(session).
        // For the hand, return Minigame.HandSpriteType.Grasp from your definition's HandType(session).
        //public void Open(CUCoreMinigameSession session)
        //{
        //    screen = session.CreateUIScreen(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
        //}
        //this.screen = CUCoreUI.Open(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
        public Limb targetLimb;
        public Limb baseLimb;
        private Item item;
        private RectTransform currentlyHeld;
        private int currentBloodVessel = -1;
        private Vector2 heldOffset;
        private int stage = 0;
        private int bloodVesselsConnected = 0;
        private int suturesPlaced = 0;
        private float sutureLineOffset = 0;
        private RectTransform limbStub;
        private RectTransform limbPart;
        private RectTransform activeBloodVesselStart;
        private RectTransform[] bloodVesselStarts = new RectTransform[5];
        private RectTransform[] bloodVesselEnds = new RectTransform[5];
        private RectTransform[] bloodVesselLines = new RectTransform[5];
        private RectTransform[] sutures = new RectTransform[4];

        private void printChildren()
        {
            for (int i = 0; i < Minigame.game.spawnedMiniGame.childCount; i++)
            {
                GameObject gameObject = Minigame.game.spawnedMiniGame.GetChild(i).gameObject;
                Plugin.Logger.LogInfo($"Child {i}: {gameObject.name}");
                for (int j = 0; j < gameObject.GetComponentCount(); j++)
                {
                    Plugin.Logger.LogInfo($"    Compnent {j}: {gameObject.GetComponentAtIndex(j).GetType()}");
                    if (gameObject.GetComponentAtIndex(j).GetType() == typeof(RectTransform))
                    {
                        RectTransform transform = gameObject.GetComponentAtIndex(j).GetComponent<RectTransform>();
                        Plugin.Logger.LogInfo($"        anchoredPosition: {transform.anchoredPosition}");
                        Plugin.Logger.LogInfo($"        anchoredPosition3D: {transform.anchoredPosition3D}");
                        Plugin.Logger.LogInfo($"        anchorMax: {transform.anchorMax}");
                        Plugin.Logger.LogInfo($"        anchorMin: {transform.anchorMin}");
                        Plugin.Logger.LogInfo($"        drivenByObject: {transform.drivenByObject}");
                        Plugin.Logger.LogInfo($"        offsetMax: {transform.offsetMax}");
                        Plugin.Logger.LogInfo($"        offsetMin: {transform.offsetMin}");
                        Plugin.Logger.LogInfo($"        pivot: {transform.pivot}");
                        Plugin.Logger.LogInfo($"        rect: {transform.rect}");
                        Plugin.Logger.LogInfo($"        sizeDelta: {transform.sizeDelta}");
                    }
                }
            }
        }

        public override void Start()
        {
            //this.session = session;
            //this.screen = session.CreateUIScreen(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this);
            //Plugin.Logger.LogInfo($"Started!");
            //CUCoreUI.Open(CUCoreUI.LoadEmbedded("assets.AttachLimbMinigame.cclui.json"), this); 
            //CUCoreUI.LoadEmbedded()
            Minigame.game.CreateScreen("Special/ShrapnelMinigame");
            
            for (int i = 0; i < Minigame.game.spawnedMiniGame.childCount; i++)
            {
                //UnityEngine.Object.Destroy(Minigame.game.spawnedMiniGame.GetChild(i).gameObject);
                //GameObject gameObject = Minigame.game.spawnedMiniGame.GetChild(i).gameObject;
                //Plugin.Logger.LogInfo($"Child {i}: {gameObject.name}");
                //for (int j = 0; j < gameObject.GetComponentCount(); j++)
                //{
                //    Plugin.Logger.LogInfo($"    Compnent {j}: {gameObject.GetComponentAtIndex(j).GetType()}");
                //    if (gameObject.GetComponentAtIndex(j).GetType() == typeof(RectTransform))
                //    {
                //        RectTransform transform = gameObject.GetComponentAtIndex(j).GetComponent<RectTransform>();
                //        Plugin.Logger.LogInfo($"        anchoredPosition: {transform.anchoredPosition}");
                //        Plugin.Logger.LogInfo($"        anchoredPosition3D: {transform.anchoredPosition3D}");
                //        Plugin.Logger.LogInfo($"        anchorMax: {transform.anchorMax}");
                //        Plugin.Logger.LogInfo($"        anchorMin: {transform.anchorMin}");
                //        Plugin.Logger.LogInfo($"        drivenByObject: {transform.drivenByObject}");
                //        Plugin.Logger.LogInfo($"        offsetMax: {transform.offsetMax}");
                //        Plugin.Logger.LogInfo($"        offsetMin: {transform.offsetMin}");
                //        Plugin.Logger.LogInfo($"        pivot: {transform.pivot}");
                //        Plugin.Logger.LogInfo($"        rect: {transform.rect}");
                //        Plugin.Logger.LogInfo($"        sizeDelta: {transform.sizeDelta}"); 
                //    }
                //}
                UnityEngine.Object.Destroy(Minigame.game.spawnedMiniGame.GetChild(i).gameObject);
            }
            MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "tweezers", AssetLoader.LoadEmbeddedSprite("images.Minigame.tweezers.png"), new Vector2(300f, -300f), 3f);
            this.limbStub = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "limbStub", AssetLoader.LoadEmbeddedSprite("images.Minigame.limbStub.png"), new Vector2(-450f, 50f), 5.5f).GetComponent<RectTransform>();
            this.limbPart = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "limbPart", AssetLoader.LoadEmbeddedSprite("images.Minigame.limbPart.png"), new Vector2(UnityEngine.Random.Range(700f, 900f), UnityEngine.Random.Range(-400, 400)), 5.5f).GetComponent<RectTransform>();
            for (int i = 0; i < 4; i++)
            {
                sutures[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "suture", AssetLoader.LoadEmbeddedSprite("images.Minigame.suture.png"), new Vector2(UnityEngine.Random.Range(-325f, -375f), UnityEngine.Random.Range(-325f, -375f)), 3f).GetComponent<RectTransform>();
            }
            //MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "testStub", AssetLoader.LoadEmbeddedSprite("images.Minigame.limbStub.png"), new Vector2(300f, 300f), new Vector2(100f, 100f));
            //Plugin.bullshit.transform.SetParent(Minigame.game.spawnedMiniGame);
            //Minigame.game.spawnedMiniGame.GetChild(0).GetComponent<Image>().sprite = AssetLoader.LoadEmbeddedSprite("images.Minigame.limbStub.png");

            //Minigame.game.spawnedMiniGame.
            //printChildren();


        }

        public override void Update(List<RaycastResult> uiCasts)
        {
            //Plugin.Logger.LogInfo($"--- Update ---");
            if (Minigame.game.handStartedClicking)
            {
                //Plugin.Logger.LogInfo($"Hand started clicking");
                foreach (RaycastResult raycastResult in uiCasts)
                {
                    //Plugin.Logger.LogInfo($"Object name: {raycastResult.gameObject.name}");
                    if (this.stage == 0)
                    {
                        if (raycastResult.gameObject.name == "limbPart")
                        {
                            //Plugin.Logger.LogInfo($"limbPart was found");
                            this.currentlyHeld = raycastResult.gameObject.GetComponent<RectTransform>();
                            this.heldOffset = this.currentlyHeld.anchoredPosition - Minigame.game.handPos;
                        }
                    }
                    if (this.stage == 1)
                    {
                        if (raycastResult.gameObject.name == "tweezers")
                        {
                            UnityEngine.Object.Destroy(raycastResult.gameObject);
                            this.stage = 2;
                            Minigame.game.guideText.text = "Reattache the blood vessels.";
                            initializeBloodVessels();
                        }
                    }
                    if (this.stage == 2)
                    {
                        if (raycastResult.gameObject.name == "bloodVesselStart")
                        {
                            Plugin.Logger.LogInfo($"bloodVesselStart was found");
                            for (int i = 0; i < 5; i++)
                            {
                                if (raycastResult.gameObject.GetComponent<RectTransform>() == this.bloodVesselStarts[i])
                                {
                                    Plugin.Logger.LogInfo($"Blood vessel found at index {i}");
                                    this.currentBloodVessel = i;
                                    this.activeBloodVesselStart = raycastResult.gameObject.GetComponent<RectTransform>();
                                }
                            }
                        }
                    }
                    if (this.stage == 3)
                    {
                        if (raycastResult.gameObject.name == "suture")
                        {
                            Plugin.Logger.LogInfo($"suture was found");
                            this.currentlyHeld = raycastResult.gameObject.GetComponent<RectTransform>();
                            this.heldOffset = this.currentlyHeld.anchoredPosition - Minigame.game.handPos;
                        }
                    }
                }
            }
            if (this.currentlyHeld != null)
            {
                //Plugin.Logger.LogInfo($"LimbPart was moved");
                this.currentlyHeld.anchoredPosition = Minigame.game.handPos + this.heldOffset;
                //Plugin.Logger.LogInfo($"this.currentlyHeld.offsetMin.x: {this.currentlyHeld.offsetMin.x}");
                //Plugin.Logger.LogInfo($"this.limbStub.offsetMax.x: {this.limbStub.offsetMax.x}");
                //Plugin.Logger.LogInfo($"this.currentlyHeld.offsetMin.x - this.limbStub.offsetMax.x: {this.currentlyHeld.offsetMin.x - this.limbStub.offsetMax.x}");
                if (this.stage == 0 && (Mathf.Abs(this.currentlyHeld.offsetMin.x - (this.limbStub.offsetMax.x - 150f)) < 5f) && (Mathf.Abs(this.limbStub.anchoredPosition.y - this.currentlyHeld.anchoredPosition.y) < 10f))
                {
                    this.stage = 1;
                    //this.stage = 3;
                    //for (int i = 0; i < 4; i++)
                    //{
                    //    sutures[i].SetParent(null);
                    //    sutures[i].SetParent(Minigame.game.spawnedMiniGame);
                    //}
                    this.currentlyHeld.anchoredPosition = new Vector2(this.currentlyHeld.anchoredPosition.x, this.limbStub.anchoredPosition.y);
                    this.currentlyHeld = null;
                    Minigame.game.guideText.text = "Pick up the tweezers.";
                }
                if (this.stage == 3 && (Mathf.Abs(this.currentlyHeld.anchoredPosition.x + (140f - sutureLineOffset)) < 5f) && (this.currentlyHeld.anchoredPosition.y < 280f && this.currentlyHeld.anchoredPosition.y > -175f))
                {
                    this.currentlyHeld.GetComponent<Image>().raycastTarget = false;
                    this.currentlyHeld = null;
                    Sound.Play("prosthesisrepair", Vector2.zero, true, false, null, 1f, 1f, true, false);
                    suturesPlaced++;
                    shiftLimbPartLeft(15);
                }
            }
            if (this.stage == 2 && this.currentBloodVessel != -1)
            {
                MiscUtilities.positionLine(this.bloodVesselLines[this.currentBloodVessel], Minigame.game.handPos, bloodVesselStarts[this.currentBloodVessel].anchoredPosition);
                if (Vector2.Distance(Minigame.game.handPos, bloodVesselEnds[this.currentBloodVessel].anchoredPosition) < 5f)
                {
                    MiscUtilities.positionLine(this.bloodVesselLines[this.currentBloodVessel], bloodVesselEnds[this.currentBloodVessel].anchoredPosition, bloodVesselStarts[this.currentBloodVessel].anchoredPosition);
                    this.bloodVesselsConnected++;
                    this.currentBloodVessel = -1;
                    Sound.Play($"gore{UnityEngine.Random.Range(1, 6)}", this.baseLimb.transform.position, false, true, null, 1f, 1f, false, false);
                    this.activeBloodVesselStart.GetComponent<Image>().raycastTarget = false;
                    this.activeBloodVesselStart = null;
                }
            }
            if (this.stage == 2 && this.bloodVesselsConnected == 5)
            {
                this.stage = 3;
                Minigame.game.guideText.text = "Place the medical sutures across the gap.";
                for (int i = 0; i < 4; i++)
                {
                    sutures[i].SetParent(null);
                    sutures[i].SetParent(Minigame.game.spawnedMiniGame);
                }
            }
            if (this.stage == 3 && this.suturesPlaced == 4)
            {
                endMinigameSuccess();
            }
            if (Minigame.game.handStoppedClicking)
            {
                if (stage == 2 && this.currentBloodVessel != -1)
                {
                    MiscUtilities.positionLine(this.bloodVesselLines[this.currentBloodVessel], bloodVesselStarts[this.currentBloodVessel].anchoredPosition, bloodVesselStarts[this.currentBloodVessel].anchoredPosition);
                    this.currentBloodVessel = -1;
                    this.activeBloodVesselStart = null;
                }
                else
                {
                    this.currentlyHeld = null;
                }
            }
        }

        public override bool NeedsItem()
        {
            return false;
        }

        public override Minigame.HandSpriteType HandType()
        {
            if (this.stage != 2)
            {
                return Minigame.HandSpriteType.Grasp;
            }
            else
            {
                return Minigame.HandSpriteType.Tweezers;
            }
        }

        public override string GuideLocaleString()
        {
            return "Align the new limb with the stub.";
        }

        public AttachLimbMinigame(Limb targetLimb, Limb baseLimb, Item item)
        {
            this.targetLimb = targetLimb;
            this.baseLimb = baseLimb;
            this.item = item;
        }

        private void endMinigameSuccess()
        {
            Minigame.game.EndMinigame();
            this.baseLimb.bleedAmount *= 0.5f;
            this.baseLimb.pain += 10f;
            this.baseLimb.body.bloodVolume -= 10f * (this.baseLimb.body.bloodScale + 0.05f);
            LimbUtilities.attachFleshLimb(this.targetLimb, this.item);
        }

        private void shiftLimbPartLeft(float shiftAmount)
        {
            this.limbPart.anchoredPosition = new Vector2(this.limbPart.anchoredPosition.x - shiftAmount, this.limbPart.anchoredPosition.y);
            for (int i = 0; i < 5; i++)
            {
                this.bloodVesselStarts[i].anchoredPosition = new Vector2(this.bloodVesselStarts[i].anchoredPosition.x - shiftAmount, this.bloodVesselStarts[i].anchoredPosition.y);
                MiscUtilities.positionLine(this.bloodVesselLines[i], bloodVesselEnds[i].anchoredPosition, bloodVesselStarts[i].anchoredPosition);
            }
            for (int i = 0; i < 4; i++)
            {
                if (!this.sutures[i].GetComponent<Image>().raycastTarget)
                {
                    this.sutures[i].anchoredPosition = new Vector2(this.sutures[i].anchoredPosition.x - shiftAmount, this.sutures[i].anchoredPosition.y);
                }
            }
            this.sutureLineOffset -= shiftAmount / 2;
        }

        private void initializeBloodVessels()
        {
            Sprite bloodVesselStartSprite = AssetLoader.LoadEmbeddedSprite("images.Minigame.bloodVesselStart.png");
            Sprite bloodVesselEndSprite = AssetLoader.LoadEmbeddedSprite("images.Minigame.bloodVesselEnd.png");
            Vector2 startsPos = new Vector2(this.limbPart.anchoredPosition.x - 555, this.limbPart.anchoredPosition.y + 200);
            Vector2 endsPos = new Vector2(this.limbStub.anchoredPosition.x + 255, this.limbStub.anchoredPosition.y + 200);
            for (int i = 0; i < 5; i++)
            {
                this.bloodVesselStarts[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "bloodVesselStart", bloodVesselStartSprite, startsPos, 3f).GetComponent<RectTransform>();
                this.bloodVesselEnds[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "bloodVesselEnd", bloodVesselEndSprite, endsPos, 3f).GetComponent<RectTransform>();
                //Vector3 bloodVesselPos = this.bloodVesselStarts[i].transform.position;
                Plugin.Logger.LogInfo($"startsPos: {startsPos}");
                this.bloodVesselLines[i] = MiscUtilities.createUIElementFromColor(Minigame.game.spawnedMiniGame, "bloodVesselLine", new Color(0.847f, 0.46666f, 0.46666f), startsPos, new Vector2(0, 5)).GetComponent<RectTransform>();
                //MiscUtilities.positionLine(this.bloodVesselLines[i], new Vector2(endsPos.x, endsPos.y + 50), startsPos);
                //this.bloodVesselLines[i].RotateAround(this.bloodVesselStarts[i].position, new Vector3(0f, 0f, 1f), 45f);
                //Minigame.game.spawnedMiniGame.
                //this.bloodVesselEnds[i].GetComponent<CanvasRenderer>()
                startsPos.y -= 100;
                endsPos.y -= 100;
                //Plugin.Logger.LogInfo($"Blood vessel start {i} pos: {this.bloodVesselStarts[i].transform.position}");
                //Plugin.Logger.LogInfo($"Blood vessel start {i} transformed pos: {PlayerCamera.main.}");
                //Plugin.Logger.LogInfo($"Line {i} pos count: {this.bloodVesselLines[i].positionCount}, pos1: {this.bloodVesselLines[i].GetPosition(0)}, pos2: {this.bloodVesselLines[i].GetPosition(1)}, transformPos: {this.bloodVesselLines[i].transform.position}");
            }
            printChildren();
        }

        //// blueWire
        //private void OnBlueWire()
        //{
        //}
        //
        //// redWire
        //private void OnRedWire()
        //{
        //}
        //
        //// yellowWire
        //private void OnYellowWire()
        //{
        //}
    }

    //public static class AttachLimbMinigameStarter
    //{
    //    public static bool Start()
    //    {
    //        // Returns false if another minigame is already running
    //        return CUCoreMinigames.TryStartDefinition(() => new AttachLimbMinigame());
    //    }
    //}
}
