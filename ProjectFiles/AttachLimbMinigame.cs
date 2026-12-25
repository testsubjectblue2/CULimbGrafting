using CUCoreLib.Helpers;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//I'm aware that this thing is a hot mess, but at least it works :)
//If you're looking at this as an example for some reason, please don't lol.
namespace CULimbGrafting
{
    public class AttachLimbMinigame : Minigame
    {
        public Limb targetLimb;
        public Limb baseLimb;
        private Item limbItem;
        private Item tweezersItem;
        private Item sutureItem;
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
        private List<float> sutureYPositions = new List<float>();
        private Color[] bloodVesselColors = { new Color(0.847f, 0.46666f, 0.46666f), new Color(0.4157f, 0.5137f, 0.75686f), new Color(0.53333f, 0.749f, 0.41176f), new Color(0.847f, 0.46666f, 0.46666f), new Color(0.4157f, 0.5137f, 0.75686f) };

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
            //Create a Shrapnel minigame and then delete all of its objects.
            Minigame.game.CreateScreen("Special/ShrapnelMinigame");
            for (int i = 0; i < Minigame.game.spawnedMiniGame.childCount; i++)
            {
                UnityEngine.Object.Destroy(Minigame.game.spawnedMiniGame.GetChild(i).gameObject);
            }

            //Create my own objects
            MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "tweezers", AssetLoader.LoadEmbeddedSprite("images.Minigame.tweezers.png"), new Vector2(300f, -300f), 3f);
            this.limbStub = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "limbStub", AssetLoader.LoadEmbeddedSprite("images.Minigame.limbStub.png"), new Vector2(-450f, 50f), 5.5f).GetComponent<RectTransform>();
            this.limbPart = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "limbPart", AssetLoader.LoadEmbeddedSprite("images.Minigame.limbPart.png"), new Vector2(UnityEngine.Random.Range(700f, 900f), UnityEngine.Random.Range(-400, 400)), 5.5f).GetComponent<RectTransform>();
            for (int i = 0; i < 4; i++)
            {
                sutures[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "suture", AssetLoader.LoadEmbeddedSprite("images.Minigame.suture.png"), new Vector2(UnityEngine.Random.Range(-325f, -375f), UnityEngine.Random.Range(-325f, -375f)), 3f).GetComponent<RectTransform>();
            }
        }

        public override void Update(List<RaycastResult> uiCasts)
        {
            if (!this.limbItem)
            {
                Minigame.game.EndMinigame();
            }
            if (Minigame.game.handStartedClicking)
            {
                foreach (RaycastResult raycastResult in uiCasts)
                {
                    //Grabbing the limb part
                    if (this.stage == 0)
                    {
                        if (raycastResult.gameObject.name == "limbPart")
                        {
                            this.currentlyHeld = raycastResult.gameObject.GetComponent<RectTransform>();
                            this.heldOffset = this.currentlyHeld.anchoredPosition - Minigame.game.handPos;
                        }
                    }
                    //Picking up the tweezers
                    if (this.stage == 1)
                    {
                        if (raycastResult.gameObject.name == "tweezers")
                        {
                            UnityEngine.Object.Destroy(raycastResult.gameObject);
                            this.stage = 2;
                            Minigame.game.guideText.text = "Re-attach the blood vessels and nerves.";
                            initializeBloodVessels();
                        }
                    }
                    //Grabbing a blood vessel
                    if (this.stage == 2)
                    {
                        if (raycastResult.gameObject.name == "bloodVesselStart")
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                if (raycastResult.gameObject.GetComponent<RectTransform>() == this.bloodVesselStarts[i])
                                {
                                    this.currentBloodVessel = i;
                                    this.activeBloodVesselStart = raycastResult.gameObject.GetComponent<RectTransform>();
                                }
                            }
                        }
                    }
                    //Grabbing a suture
                    if (this.stage == 3)
                    {
                        if (raycastResult.gameObject.name == "suture")
                        {
                            this.currentlyHeld = raycastResult.gameObject.GetComponent<RectTransform>();
                            this.heldOffset = this.currentlyHeld.anchoredPosition - Minigame.game.handPos;
                        }
                    }
                }
            }
            if (this.currentlyHeld != null)
            {
                this.currentlyHeld.anchoredPosition = Minigame.game.handPos + this.heldOffset;

                //End stage 0 when the limb part is aligned with the limb stub.
                if (this.stage == 0 && (Mathf.Abs(this.currentlyHeld.offsetMin.x - (this.limbStub.offsetMax.x - 150f)) < 5f) && (Mathf.Abs(this.limbStub.anchoredPosition.y - this.currentlyHeld.anchoredPosition.y) < 10f))
                {
                    this.stage = 1;
                    this.currentlyHeld.anchoredPosition = new Vector2(this.currentlyHeld.anchoredPosition.x, this.limbStub.anchoredPosition.y);
                    this.currentlyHeld = null;
                    Minigame.game.guideText.text = "Pick up the tweezers.";
                }

                //Place down the suture when it's in the proper place
                if (this.stage == 3 && (Mathf.Abs(this.currentlyHeld.anchoredPosition.x + (140f - sutureLineOffset)) < 5f))
                {
                    int sutureSlot = -1;
                    for (int i = 0; i < this.sutureYPositions.Count; i++)
                    {
                        if (Mathf.Abs(this.currentlyHeld.anchoredPosition.y - this.sutureYPositions[i]) < 25f)
                        {
                            sutureSlot = i;
                            this.sutureYPositions.RemoveAt(i);
                            break;
                        }
                    }

                    if (sutureSlot != -1)
                    {
                        this.currentlyHeld.GetComponent<Image>().raycastTarget = false;
                        this.currentlyHeld = null;
                        Sound.Play("prosthesisrepair", Vector2.zero, true, false, null, 1f, 1f, true, false);
                        suturesPlaced++;
                        shiftLimbPartLeft(15);
                    }
                }
            }

            //Handle blood vessel updates
            if (this.stage == 2 && this.currentBloodVessel != -1)
            {
                MiscUtilities.positionLine(this.bloodVesselLines[this.currentBloodVessel], Minigame.game.handPos, bloodVesselStarts[this.currentBloodVessel].anchoredPosition);

                //Connect blood vessel if within 5 units of its ending point.
                if (Vector2.Distance(Minigame.game.handPos, bloodVesselEnds[this.currentBloodVessel].anchoredPosition) < 5f)
                {
                    MiscUtilities.positionLine(this.bloodVesselLines[this.currentBloodVessel], bloodVesselEnds[this.currentBloodVessel].anchoredPosition, bloodVesselStarts[this.currentBloodVessel].anchoredPosition);
                    this.bloodVesselsConnected++;
                    if (this.currentBloodVessel == 2)
                    {
                        this.baseLimb.pain += 40;
                    }
                    else
                    {
                        this.baseLimb.pain += 5;

                    }
                    this.currentBloodVessel = -1;
                    Sound.Play($"gore{UnityEngine.Random.Range(1, 6)}", this.baseLimb.transform.position, false, true, null, 1f, 1f, false, false);
                    this.activeBloodVesselStart.GetComponent<Image>().raycastTarget = false;
                    this.activeBloodVesselStart = null;
                }
            }

            //Finish stage 2 once all blood vessels are connected.
            if (this.stage == 2 && this.bloodVesselsConnected == 5)
            {
                this.stage = 3;
                Minigame.game.guideText.text = "Place the medical sutures across the gap.";
                for (int i = 0; i < 4; i++)
                {
                    Vector2 prevPos = this.sutures[i].anchoredPosition;
                    this.sutures[i].SetParent(null);
                    this.sutures[i].SetParent(Minigame.game.spawnedMiniGame);
                    this.sutureYPositions.Add((this.bloodVesselStarts[i].anchoredPosition.y + this.bloodVesselStarts[i + 1].anchoredPosition.y) / 2);
                    this.sutures[i].anchoredPosition = prevPos;
                }
            }

            //Finish stage 3 and end the minigame once all sutures are in place.
            if (this.stage == 3 && this.suturesPlaced == 4)
            {
                endMinigameSuccess();
            }

            //Drop shit when the player lets go.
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

        public AttachLimbMinigame(Limb targetLimb, Limb baseLimb, Item limbItem, Item tweezersItem, Item sutureItem)
        {
            this.targetLimb = targetLimb;
            this.baseLimb = baseLimb;
            this.limbItem = limbItem;
            this.tweezersItem = tweezersItem;
            this.sutureItem = sutureItem;
        }

        private void endMinigameSuccess()
        {
            Minigame.game.EndMinigame();
            this.baseLimb.bleedAmount *= 0.5f;
            this.baseLimb.pain += 20f;
            this.baseLimb.body.bloodVolume -= 10f * (this.baseLimb.body.bloodScale + 0.05f);
            this.tweezersItem.condition -= 0.03f;
            this.sutureItem.condition -= 0.25f;
            LimbUtilities.attachFleshLimb(this.targetLimb, this.limbItem);
        }

        private void shiftLimbPartLeft(float shiftAmount)
        {
            this.limbPart.anchoredPosition = new Vector2(this.limbPart.anchoredPosition.x - shiftAmount, this.limbPart.anchoredPosition.y);
            for (int i = 0; i < 5; i++)
            {
                this.bloodVesselStarts[i].anchoredPosition = new Vector2(this.bloodVesselStarts[i].anchoredPosition.x - shiftAmount, this.bloodVesselStarts[i].anchoredPosition.y);
                MiscUtilities.positionLine(this.bloodVesselLines[i], bloodVesselEnds[i].anchoredPosition, bloodVesselStarts[i].anchoredPosition);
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
                Color color = this.bloodVesselColors[i];
                Vector2 startPosModified = startsPos + new Vector2(0f, UnityEngine.Random.Range(-10f, 10f));
                Vector2 endsPosModified = endsPos + new Vector2(0f, UnityEngine.Random.Range(-10f, 10f));
                this.bloodVesselStarts[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "bloodVesselStart", bloodVesselStartSprite, startPosModified, 3f).GetComponent<RectTransform>();
                this.bloodVesselStarts[i].GetComponent<Image>().color = color;
                this.bloodVesselEnds[i] = MiscUtilities.createUIElement(Minigame.game.spawnedMiniGame, "bloodVesselEnd", bloodVesselEndSprite, endsPosModified + new Vector2(0f, UnityEngine.Random.Range(-5f, 5f)), 3f).GetComponent<RectTransform>();
                this.bloodVesselEnds[i].GetComponent<Image>().color = color;
                this.bloodVesselLines[i] = MiscUtilities.createUIElementFromColor(Minigame.game.spawnedMiniGame, "bloodVesselLine", color, startPosModified, new Vector2(0, 5)).GetComponent<RectTransform>();
                startsPos.y -= 100;
                endsPos.y -= 100;
            }
        }
    }
}
