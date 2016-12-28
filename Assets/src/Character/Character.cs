namespace Mars.Character
{
    using Mars.World;
    using Mars.Building.Test;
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
        public Component.CharacterController CharacterController;
        public List<Type> CharacterActionTypes = new List<Type>();

        protected World World;
        protected List<Action.AAction> Actions = new List<Action.AAction>();
        protected List<AWearable> Wearables = new List<AWearable>();
        protected AItem CarriedItem;
        protected GameObject CarriedItemGO;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        public int BreathingRate = 1;
        public float LastBreath;
        public bool CanBreathe = true;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            CharacterController = new Component.CharacterController(this);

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

            if (World.IsDoor((int)transform.position.x, (int)transform.position.y))
            {
                Door door = World.GetBuilding((int)transform.position.x, (int)transform.position.y) as Door;

                door.Open();
            }

            Breathe();

            foreach (AWearable wearable in Wearables)
            {
                wearable.Update();
            }

            if (!CanBreathe)
            {
                NoAir();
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

        public void Breathe()
        {
            if (Time.time < LastBreath + BreathingRate)
            {
                return;
            }

            Field field = World.GetField((int)transform.position.x, (int)transform.position.y);

            if (field == null)
            {
                CanBreathe = false;

                return;
            }

            if (!field.IsBreathable())
            {
                Debug.Log("Field not breathable");
                CanBreathe = false;

                return;
            }

            LastBreath = Time.time;

            field.TakeValue(ResourceType.oxygen, 1);
            field.AddValue(ResourceType.carbondioxide, 1);

            CanBreathe = true;
        }

        public void LowAir()
        {
            new Behaviour.SeekAir(this);
        }

        public void NoAir()
        {
            Debug.Log("I'm out of air. oh dear.");
        }

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            return Info;
        }
    }
}