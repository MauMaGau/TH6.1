namespace Mars.Character
{
    using World;
    using Building.Structure;
    using Stat;
    using Behaviour;
    using UI;
    using DialogActions;
    using Item;
    using Items;
    using Item.Wearable;
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;
    using System;

    public class Character : MonoBehaviour, Mars.UI.Notifiable, UI.Selectable, Items.Holder, Infoable
    {
        public Dictionary<Type, AStat> Stats = new Dictionary<Type, AStat>();
        public Component.CharacterController CharacterController;
        public List<Type> CharacterActionTypes = new List<Type>();
        public Inventory Inventory = new Inventory();
        public List<Behaviour2> Behaviours = new List<Behaviour2>();
        public int PosX, PosY;
        public string Name = "Character";


        protected World World;
        protected List<AWearable> Wearables = new List<AWearable>();
        protected AItem CarriedItem;
        protected GameObject CarriedItemGO;
        protected GameObject NameGO;
        protected Item HeldItem;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();
        protected int LastPosX, LastPosY;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            CharacterController = new Component.CharacterController(this);

            CarriedItemGO = transform.Find("CarriedItem").gameObject;
            NameGO = transform.Find("Name").gameObject;

            NameGO.GetComponent<TextMesh>().text = Name;

            GetComponent<SpriteRenderer>().color = UnityEngine.Random.ColorHSV();

            CharacterActionTypes = new List<Type>()
            {
                typeof(Move),
            };

            // Add default stats
            Stats.Add(typeof(Hunger), new Hunger());
            Stats.Add(typeof(Speed), new Speed());
            Stats.Add(typeof(Respiration), new Respiration());
            Stats.Add(typeof(AirAvailable), new AirAvailable());
            Stats.Add(typeof(Tiredness), new Tiredness());
            Stats.Add(typeof(Bowels), new Bowels());
        }

        // Update is called once per frame
        void Update()
        {
            LastPosX = PosX;
            LastPosY = PosY;
            PosX = (int)transform.position.x;
            PosY = (int)transform.position.y;

            if (Behaviours.Count() > 0)
            {
                Behaviours.First().Update();
            } else
            {
                AddBehaviour(new Explore());
            }

            UpdateStats();

            if (PosX != LastPosX || PosY != LastPosY)
            {
                AutoOpenDoor();
            }

            UpdateWearables();
        }

        public void AddBehaviour(Behaviour2 behaviour)
        {
            if (!behaviour.AllowMultiple() && HasBehaviourType(behaviour.GetType()))
            {
                return;
            }

            int i = 0;
            bool addtoEnd = true;

            behaviour.AddCharacter(this);

            // If the behaviour has a higher priority than an existing behaviour, add it before
            foreach (Behaviour2 currentBehaviour in Behaviours)
            {
                if (behaviour.Priority() < currentBehaviour.Priority())
                {
                    addtoEnd = false;
                    break;
                }

                i++;
            }

            // If there are no lower priority behaviours, add this behaviour to the end
            if (addtoEnd)
            {
                Behaviours.Add(behaviour);
            } else
            {
                for (int j = 0; j <= i; j++)
                {
                    Behaviours[j].Interupt();
                }

                Behaviours.Insert(i, behaviour);
            }
        }

        public void RemoveBehaviour(Behaviour2 behaviour)
        {
            Behaviours.Remove(behaviour);
        }

        public void ClearBehaviours()
        {
            List<Behaviour2> toCancel = new List<Behaviour2>();
            foreach (Behaviour2 behaviour in Behaviours)
            {
                toCancel.Add(behaviour);
            }

            foreach (Behaviour2 behaviour in toCancel)
            {
                behaviour.Cancel();
            }
        }

        public bool HasBehaviourType(Type type)
        {
            foreach (Behaviour2 behaviour in Behaviours)
            {
                if (behaviour.GetType() == type)
                {
                    return true;
                }
            }

            return false;
        }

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

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            foreach (AItem item in Inventory.GetItems())
            {
                if (item.GetType().IsSubclassOf(typeof(Mars.Item.Resource.ResourceContainer)))
                {
                    Mars.Item.Resource.ResourceContainer resource = item as Mars.Item.Resource.ResourceContainer;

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
            foreach (Behaviour2 behaviour in Behaviours)
            {
                Info.Add("Behaviour " + i, behaviour.GetType().Name.ToString());
                i++;
            }

            return Info;
        }

        protected void UpdateStats()
        {
            // Reset airavailable value each tick so airtanks can update it
            Stats[typeof(AirAvailable)].Value = 0;

            foreach (KeyValuePair<Type, AStat> kv in Stats)
            {
                kv.Value.Update(this);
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

                if (door == null)
                {
                    Debug.LogError("Null door");

                    return;
                }

                door.Open();
            }
        }

        // notifiable
        public Vector2 GetPos()
        {
            return new Vector2(PosX, PosY);
        }

        public string GetName()
        {
            return Name;
        }

        // Selectable
        public void AddToSelectables()
        {

        }

        public Building.Building GetBuilding()
        {
            return null;
        }

        public void Select()
        {
            World.Instance.Reference.SelectItem.SelectCharacter(this);
        }

        public void Hold(Item item)
        {
            if (HeldItem != null)
            {
                Drop(HeldItem);
            }

            HeldItem = item;

            HeldItem.GO.transform.SetParent(gameObject.transform);
        }

        public void Drop(Item item)
        {
            HeldItem.Dropped();

            HeldItem = null;
        }
    }
}