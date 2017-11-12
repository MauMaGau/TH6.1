namespace Mars.Character
{
    using Mars.World;
    using Mars.Building.Structure;
    using Mars.Character.Action;
    using Mars.Character.Stat;
    using Mars.Character.Behaviour;
    using Mars.UI.Character;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    using DialogActions;
    using Item.Wearable;
    using Item;
    using Mars.Item.Resource;

    public class Character : MonoBehaviour
    {
        public Dictionary<Type, AStat> Stats = new Dictionary<Type, AStat>();
        public Component.CharacterController CharacterController;
        public List<Type> CharacterActionTypes = new List<Type>();
        public Inventory Inventory = new Inventory();
        public List<Behaviour2> Behaviours = new List<Behaviour2>();


        protected World World;
        protected List<Action.AAction> Actions = new List<Action.AAction>();
        protected List<AWearable> Wearables = new List<AWearable>();
        protected AItem CarriedItem;
        protected GameObject CarriedItemGO;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        public ABehaviour CurrentBehaviour;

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
            Stats.Add(typeof(AirAvailable), new AirAvailable());
        }

        // Update is called once per frame
        void Update()
        {
            //RunActions();

            UpdateStats();

            AutoOpenDoor();

            if (Stats[typeof(Respiration)].Value < 99f)
            {
                BreatheInField();
            }

            UpdateWearables();

            if (Stats[typeof(Respiration)].Value < 95 && Stats[typeof(Respiration)].Value >= 1)
            {
                LowAir();

                return;
            }

            if (Stats[typeof(Respiration)].Value < 1)
            {
                NoAir();

                return;
            }

            if (Stats[typeof(Hunger)].Value < 95)
            {
                LowFood();

                return;
            }

            if (Behaviours.Count() > 0)
            {
                Behaviours.First().Update();
            }
        }

        public void AddBehaviour(Behaviour2 behaviour)
        {
            int i = 0;
            bool inserted = false;

            behaviour.AddCharacter(this);

            // If the behaviour has a higher priority than an existing behaviour, add it before
            foreach (Behaviour2 currentBehaviour in Behaviours)
            {
                if (behaviour.Priority > currentBehaviour.Priority)
                {
                    Behaviours.Insert(i, behaviour);

                    // If we've changed the current behaviour, cancel the running behaviour
                    if (i == 0 && Behaviours.Count() > 1)
                    {
                        Behaviours[1].Cancel();
                    }

                    inserted = true;
                }

                i++;
            }

            // If there are no lower priority behaviours, add this behaviour to the end
            if (!inserted)
            {
                Behaviours.Add(behaviour);
            }
        }

        //public void SetBehaviour(ABehaviour behaviour)
        //{
        //    CurrentBehaviour = behaviour;
        //}

        //public void SetCurrentAction(Action.AAction action)
        //{
        //    Actions.Insert(0, action);
        //}

        //public void AddAction(Action.AAction action)
        //{
        //    Actions.Add(action);
        //}

        //public void AddActionBefore(AAction beforeMe, AAction action)
        //{
        //    Actions.Insert(Actions.IndexOf(beforeMe), action);
        //}

        //public int ActionsPending()
        //{
        //    return Actions.Count;
        //}

        /**
         * This is called by the action - if you want to cancel an action call action.cancel()
         */
        //public void RemoveAction(AAction action)
        //{
        //    Actions.Remove(action);
        //}

        //public void CancelAllActions()
        //{
        //    List<AAction> actions = new List<AAction>();

        //    foreach (AAction action in Actions)
        //    {
        //        actions.Add(action);
        //    }

        //    foreach (AAction action in actions)
        //    {
        //        action.Cancel();
        //    }
        //}

        /**
         * @deprecated
         */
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

        public bool HasAirTank()
        {
            foreach (AWearable wearable in Wearables)
            {
                if (wearable.GetType() == typeof(Airtank))
                {
                    return true;
                }
            }
            return false;
        }

        public bool BreatheInField()
        {
            Field field = World.GetField((int)transform.position.x, (int)transform.position.y);

            if (field == null)
            {
                return false;
            }

            if (!field.IsBreathable())
            {
                return false;
            }
            
            field.TakeValue(ResourceType.oxygen, 1);
            field.AddValue(ResourceType.carbondioxide, 1);

            Stats[typeof(Respiration)].Value += 1;

            return true;
        }

        public void LowAir()
        {
            if (!BreatheInField())
            {
                new Behaviour.SeekAir(this);
            }
        }

        public void NoAir()
        {
            if (!BreatheInField())
            {
                new Behaviour.SeekAir(this);
            }
        }

        public void LowFood()
        {
            SolidResource food = new SolidResource();

            if (!Inventory.Has(food))
            {
                AddBehaviour(new SeekFood(this));
            }

            AddBehaviour(new Eat(this));
        }

        //public bool Eat()
        //{
        //    SolidResource food = new SolidResource();

        //    if (!Inventory.Has(food))
        //    {
        //        return false;
        //    }
        //    // Take from inventory
        //    Inventory.RemoveResource(food.ResourceCarried);

        //    // Reduce hunger
        //    Stats[typeof(Stat.Hunger)].Value = 100;

        //    return true;
        //}

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            if (CurrentBehaviour != null)
            {
                Info.Add("Behaviour", CurrentBehaviour.ToString());
            }

            foreach (AItem item in Inventory.GetItems())
            {
                if (item.GetType().IsSubclassOf(typeof(Item.Resource.Resource)))
                {
                    Item.Resource.Resource resource = item as Item.Resource.Resource;

                    if (Info.ContainsKey(resource.ResourceCarried.Type.ToString()))
                    {
                        Info[resource.ResourceCarried.Type.ToString()] = (Convert.ToInt32(Info[resource.ResourceCarried.Type.ToString()]) + resource.ResourceCarried.Amount).ToString();
                    } else
                    {
                        Info.Add(resource.ResourceCarried.Type.ToString(), resource.ResourceCarried.Amount.ToString());
                    }
                } else
                {
                    Info.Add(item.ToString(), item.Value.ToString());
                }
            }

            int i = 0;
            foreach (AAction action in Actions)
            {
                Info.Add("Action " + i, action.ToString());
                i++;
            }

            return Info;
        }

        protected void RunActions()
        {
            if (Actions.Count == 0)
            {
                return;
            }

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

        protected void UpdateStats()
        {
            // Reset airavailable value each tick so airtanks can update it
            Stats[typeof(AirAvailable)].Value = 0;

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
    }
}