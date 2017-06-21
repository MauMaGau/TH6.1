namespace Mars.Character
{
    using Mars.World;
    using Mars.Building.Structure;
    using Mars.Character.Action;
    using Mars.Character.Stat;
    using Mars.UI.Character;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    using DialogActions;
    using Item.Wearable;
    using Item;
    public class Character : MonoBehaviour
    {
        public Dictionary<Type, AStat> Stats = new Dictionary<Type, AStat>();
        public Dictionary<Type, Vital> Vitals = new Dictionary<Type, Vital>();
        public Component.CharacterController CharacterController;
        public List<Type> CharacterActionTypes = new List<Type>();

        protected World World;
        protected List<Action.AAction> Actions = new List<Action.AAction>();
        protected List<AWearable> Wearables = new List<AWearable>();
        protected AItem CarriedItem;
        protected GameObject CarriedItemGO;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        public int BreathingRate = 10;
        public float LastBreath;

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

            // Add default stats
            Stats.Add(typeof(Hunger), new Hunger());
            Stats.Add(typeof(Speed), new Speed());
            Stats.Add(typeof(Respiration), new Respiration());
        }

        // Update is called once per frame
        void Update()
        {
            RunActions();

            UpdateStats();

            AutoOpenDoor();

            BreatheInField();

            UpdateWearables();

            if (Stats[typeof(Respiration)].Value < 1)
            {
                NoAir();
            }

            UpdateVitals();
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

        public void BreatheInField()
        {
            if (Time.time < LastBreath + BreathingRate)
            {
                return;
            }

            Field field = World.GetField((int)transform.position.x, (int)transform.position.y);

            if (field == null)
            {
                return;
            }

            if (!field.IsBreathable())
            {
                return;
            }
            Debug.Log("Breathe");
            LastBreath = Time.time;

            field.TakeValue(ResourceType.oxygen, 1);
            field.AddValue(ResourceType.carbondioxide, 1);

            Stats[typeof(Respiration)].Value += 1;
        }

        public void LowAir()
        {
            new Behaviour.SeekAir(this);
        }

        public void NoAir()
        {
            //Debug.Log("I'm out of air. oh dear.");
        }

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            return Info;
        }

        protected void RunActions()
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
        }

        protected void UpdateStats()
        {
            foreach (KeyValuePair<Type, AStat> kv in Stats)
            {
                kv.Value.Update();
            }
        }

        protected void UpdateWearables()
        {
            foreach (AWearable wearable in Wearables)
            {
                wearable.Update();
            }
        }

        protected void AutoOpenDoor()
        {
            if (World.IsDoor((int)transform.position.x, (int)transform.position.y))
            {
                Door door = World.GetBuilding((int)transform.position.x, (int)transform.position.y) as Door;

                door.Open();
            }
        }

        protected void UpdateVitals()
        {

        }
    }
}