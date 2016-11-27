namespace Mars.Character
{
    using Mars.Character.Action;
    using Mars.Character.Component;
    using Mars.Character.Behaviour;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    using UnityEngine.UI;
    using DialogActions;
    using Item.Wearable;
    using UI.Character;
    using Item;
    public class Character : MonoBehaviour
    {
        public int MoveSpeed;
        public List<Type> CharacterActionTypes = new List<Type>();
        public Component.CharacterController CharacterController;
        public VitalPanel VitalPanel;

        protected List<CharacterAction> CharacterActionDialogs;
        protected List<Action.AAction> Actions = new List<Action.AAction>();
        protected List<AWearable> Wearables = new List<AWearable>();
        protected AItem CarriedItem;
        protected GameObject CarriedItemGO;

        public float BreathingRate = 0.001f;
        protected bool CanBreath = true;

        // Use this for initialization
        void Start()
        {
            CharacterController = new Component.CharacterController(this);

            VitalPanel = new VitalPanel(this);

            CarriedItemGO = transform.Find("CarriedItem").gameObject;

            CharacterActionTypes = new List<Type>()
            {
                typeof(Move),
            };
        }

        // Update is called once per frame
        void Update()
        {
            if (Actions.Count > 0)
            {
                if (Actions.First().Started)
                {
                    if (Actions.First().Run())
                    {
                        Actions.RemoveAt(0);
                    }
                }
                else
                {
                    Actions.First().Start();
                }
            }

            foreach (AWearable wearable in Wearables)
            {
                wearable.Update();
            }
        }

        public void AddAction(Action.AAction action)
        {
            Actions.Add(action);
        }

        public void AddActionBefore(AAction beforeMe, AAction action)
        {
            Actions.Insert(Actions.IndexOf(beforeMe), action);
        }

        public int ActionsPending()
        {
            return Actions.Count;
        }

        public void CancelAction(AAction action)
        {
            Actions.Remove(action);
        }

        public void AddWearable(AWearable wearable)
        {
            Wearables.Add(wearable);

            wearable.Don(this);
        }

        public void CarryItem(AItem item)
        {
            if (CarriedItem != null)
            {
                DropItem();
            }

            CarriedItem = item;

            Sprite sprite = Resources.LoadAll<Sprite>(item.SpriteSheet)[0];

            CarriedItemGO.GetComponent<SpriteRenderer>().sprite = sprite;

            CarriedItemGO.SetActive(true);
        }

        public void DropItem()
        {
            // TODO - create item on ground
            CarriedItem = null;

            CarriedItemGO.SetActive(false);
        }

        public void DestroyCarriedItem()
        {
            CarriedItem = null;

            CarriedItemGO.SetActive(false);
        }

        public void GiveAir()
        {
            CanBreath = true;
        }

        public void LowAir()
        {
            new Behaviour.SeekAir(this);
        }

        public void NoAir()
        {
            Debug.Log("I'm out of air. oh dear.");
            CanBreath = false;
        }

        public void ShowDialog()
        {
            CharacterActionDialogs = new List<CharacterAction>();

            GameObject dialogPrefab = Resources.Load("Prefabs/UI/Build/BuildingDialog") as GameObject;
            GameObject actionPrefab = Resources.Load("Prefabs/UI/Build/BuildingAction") as GameObject;

            GameObject dialog = GameObject.Instantiate(dialogPrefab);

            dialog.name = "CharacterDialog";

            dialog.transform.SetParent(GameObject.Find("Canvas").transform);


            foreach (Type buildingActionType in CharacterActionTypes)
            {
                GameObject action = GameObject.Instantiate(actionPrefab);

                var obj = Activator.CreateInstance(buildingActionType, this, action.GetComponent<Button>());
                CharacterAction buildingAction = obj as CharacterAction;

                action.transform.SetParent(dialog.transform);
                action.transform.Find("Text").GetComponent<Text>().text = buildingAction.DisplayText;

                action.GetComponent<Button>().onClick.AddListener(buildingAction.OnClick);

                CharacterActionDialogs.Add(buildingAction);
            }
        }

        public void CloseDialog()
        {
            if (CharacterActionDialogs == null)
            {
                return;
            }

            CharacterActionDialogs.Clear();

            GameObject.Destroy(GameObject.Find("CharacterDialog"));
        }

        protected void UpdateDialogs()
        {
            if (CharacterActionDialogs == null)
            {
                return;
            }

            foreach (CharacterAction characterAction in CharacterActionDialogs)
            {
                characterAction.Update();
            }
        }
    }
}