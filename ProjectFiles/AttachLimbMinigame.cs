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
        private Vector2 heldOffset;
        private int stage = 0;
        private RectTransform limbStub;
        private RectTransform limbPart;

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
                GameObject gameObject = Minigame.game.spawnedMiniGame.GetChild(i).gameObject;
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
            //Minigame.game.spawnedMiniGame.GetChild(0).GetComponent<Image>().sprite = AssetLoader.LoadEmbeddedSprite("images.Minigame.limbStub.png");

            //Minigame.game.spawnedMiniGame.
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
                    this.currentlyHeld = null;
                    Minigame.game.guideText.text = "Pick up the tweezers.";
                }
            }
            if (Minigame.game.handStoppedClicking)
            {
                //Plugin.Logger.LogInfo($"LimbPart was dropped");
                this.currentlyHeld = null;
            }
        }

        public override bool NeedsItem()
        {
            return false;
        }

        public override Minigame.HandSpriteType HandType()
        {
            if (this.stage < 2)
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
