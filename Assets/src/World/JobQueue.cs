namespace Mars.World
{
    using Mars.Character;
    using Mars.Character.Action;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class JobQueue
    {

        public List<AAction> Jobs = new List<AAction>();
        public List<AAction> AssignedJobs = new List<AAction>();


        public void Update()
        {
            List<AAction> jobsToRemove = new List<AAction>();

            foreach (AAction job in Jobs)
            {
                Character character = FindBestCharacterForJob((int)job.PosX, (int)job.PosY);

                job.Character = character;

                character.AddAction(job);

                AssignedJobs.Add(job);

                jobsToRemove.Add(job);
            }

            foreach (AAction job in jobsToRemove)
            {
                Jobs.Remove(job);
            }
        }

        public void AddJob(AAction action)
        {
            Jobs.Add(action);
        }

        public void CancelJob(AAction action)
        {
            if (Jobs.Contains(action))
            {
                Jobs.Remove(action);
            } else
            {
                AssignedJobs.Remove(action);

                action.Cancel();
            }
        }

        protected Character FindBestCharacterForJob(int x, int y)
        {
            Character builder = null;

            GameObject[] characterGOs = GameObject.FindGameObjectsWithTag("Character");

            int minAvailability = 10000;
            int minDistance = 10000;

            foreach (GameObject characterGO in characterGOs)
            {
                Character character = characterGO.GetComponent<Character>();

                if (builder == null)
                {
                    // Always populate the return value (assuming we have at least one character
                    builder = character;
                }

                int distance = (int)Mathf.Sqrt(Mathf.Pow(characterGO.transform.position.x - x, 2) + Mathf.Pow(characterGO.transform.position.y - y, 2));

                int availability = character.ActionsPending();

                if (distance + availability < minAvailability + minDistance)
                {
                    minDistance = distance;

                    minAvailability = availability;

                    builder = character;
                }
            }

            return builder;
        }
    }
}