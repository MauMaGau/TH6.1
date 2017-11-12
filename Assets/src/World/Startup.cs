namespace Mars.World
{
    using Mars.Character;
    using UnityEngine;
    using System.Collections;
    using Item.Wearable;
    using Mars.Building;
    using Mars.Building.Structure;
    using Mars.Building.Power;
    using Mars.Building.Air;
    using Mars.Building.Storage;
    using Mars.Building.Sensor;

    public class Startup : MonoBehaviour
    {
        protected World World;

        protected int shipX = 60;
        protected int shipY = 60;

        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            StartCoroutine(LateStart());
            StartCoroutine(StartSpaceship());
            StartCoroutine(FinishSpaceship());
        }

        IEnumerator LateStart()
        {
            yield return new WaitForSeconds(0.5f);

            GameObject characterPrefab = Resources.Load("Prefabs/Character/Character") as GameObject;

            GameObject characterGO = GameObject.Instantiate(characterPrefab, new Vector3(shipX + 6, shipY + 6), Quaternion.identity) as GameObject;

            Character character = characterGO.GetComponent<Character>();

            Airtank airtank = new Airtank();
            airtank.PosX = shipX + 7;
            airtank.PosY = shipY + 7;

            airtank.Doff(shipX + 7, shipY + 7);
        }

        IEnumerator StartSpaceship()
        {
            yield return new WaitForSeconds(0.7f);

            CreateSpaceShip();
        }

        IEnumerator FinishSpaceship()
        {
            yield return new WaitForSeconds(0.9f);

            CreateSpaceShip(false);
        }

        protected void CreateSpaceShip(bool start = true)
        {
            int[,] map = new int[10, 13] {
                { 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0},
                { 0, 1, 1, 1, 7, 10,0, 12,0, 1, 1, 1, 0},
                { 0, 1, 0, 0, 0, 5, 0, 6, 0, 0, 0, 1, 0},
                { 1, 1, 0, 0, 0, 8, 0, 9, 0, 0, 0, 1, 1},
                { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1},
                { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1},
                { 1, 1, 0, 0, 0, 0, 0, 0, 0, 1, 2, 1, 1},
                { 0, 1, 0, 0, 0, 0, 0, 0, 0, 13,0, 1, 0},
                { 0, 1, 1, 1, 3, 0, 0, 0, 0, 1, 2, 1, 0},
                { 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0},
            };
            int h = 13;
            int w = 10;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (start)
                    {
                        switch (map[x, y])
                        {
                            case (1): CreateWall(x, y); CreatePowerLine(x, y); break;
                            case (2): CreateDoor(x, y); CreatePowerLine(x, y); break;
                            case (3): CreatePower(x, y); CreatePowerLine(x, y); break;
                            case (4): CreatePowerLine(x, y); CreatePowerLine(x, y); break;
                        }
                    } else
                    {
                        switch (map[x, y])
                        {
                            case (5): CreateOxygen(x, y); CreatePowerLine(x, y); break;
                            case (6): CreateNitrogen(x, y); CreatePowerLine(x, y); break;
                            case (7): CreateScrubber(x, y); CreatePowerLine(x, y); break;
                            case (8): CreateO2Storage(x, y); CreatePowerLine(x, y); break;
                            case (9): CreateNStorage(x, y); CreatePowerLine(x, y); break;
                            case (10): CreateO2Switch(x, y); CreatePowerLine(x, y); break;
                            case (11): CreateNSwitch(x, y); CreatePowerLine(x, y); break;
                            case (12): CreatePSwitch(x, y); CreatePowerLine(x, y); break;
                            case (13): CreateWall(x, y); CreatePowerLine(x, y); break; // create last wall to force room detection
                        }
                    }
                }
            }

            if (start)
            {
                Field field = new Field(shipX + 3, shipY + 3, World.AirBlockingTypes);
                field.SetPercentPerSquare(ResourceType.nitrogen, 0.8f);
                field.SetPercentPerSquare(ResourceType.oxygen, 0.2f);
            }
        }

        protected void CreateWall(int x, int y)
        {
            Building wall = new ThickWall(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreateDoor(int x, int y)
        {
            Building wall = new PlasticDoor(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreatePower(int x, int y)
        {
            Building wall = new PowerGenerator(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreatePowerLine(int x, int y)
        {
            Building wall = new PowerLine(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreateOxygen(int x, int y)
        {
            Building wall = new OxygenDisperser(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreateNitrogen(int x, int y)
        {
            Building wall = new NitrogenDisperser(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreateScrubber(int x, int y)
        {
            Building wall = new CarbonScrubber(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
        }

        protected void CreateO2Storage(int x, int y)
        {
            SolidStorage wall = new SolidStorage(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
            Resource resource = new Resource((ResourceType)110, 255);
            wall.AddResource(resource);
        }

        protected void CreateNStorage(int x, int y)
        {
            SolidStorage wall = new SolidStorage(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
            Resource resource = new Resource((ResourceType)112, 255);
            wall.AddResource(resource);
        }

        protected void CreateNSwitch(int x, int y)
        {
            GasSensorSwitch wall = new GasSensorSwitch(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
            wall.SetResourceType(ResourceType.nitrogen);
            wall.SetNumber("Off_Value", 80);
            wall.SetNumber("On_value", 0);
        }

        protected void CreateO2Switch(int x, int y)
        {
            GasSensorSwitch wall = new GasSensorSwitch(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
            wall.SetResourceType(ResourceType.oxygen);
            wall.SetNumber("Off_Value", 20);
            wall.SetNumber("On_value", 0);
        }

        protected void CreatePSwitch(int x, int y)
        {
            GasSensorSwitch wall = new GasSensorSwitch(shipX + x, shipY + y);
            wall.Chunk = World.GetChunk((shipX + x) / Chunk.Size, (shipY + y) / Chunk.Size);
            wall.RequireBuilding = false;
            wall.Placed();
            wall.SetResourceType(ResourceType.pressure);
            wall.SetNumber("Off_Value", 1f);
            wall.SetNumber("On_value", 0);
        }
    }

}