namespace Mars.World
{
    using Mars.Character;
    using Mars.Character.JobOrder;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class JobQueue
    {

        public List<JobOrder> Jobs = new List<JobOrder>();
        public List<JobOrder> AssignedJobs = new List<JobOrder>(); // TODO: Ensure this isnt an ever-growing list


        public void Update()
        {
            List<JobOrder> jobsToRemove = new List<JobOrder>();

            foreach (JobOrder job in Jobs)
            {
                Character character = FindBestCharacterForJob((int)job.PosX, (int)job.PosY);

                if (character != null)
                {
                    job.Assign(character);

                    AssignedJobs.Add(job);

                    jobsToRemove.Add(job);
                }
            }

            foreach (JobOrder job in jobsToRemove)
            {
                Jobs.Remove(job);
            }
        }

        public void AddJob(JobOrder job)
        {
            Jobs.Add(job);
        }

        public void UnassignCharacter(Character character)
        {
            List<JobOrder> jobsToRemove = new List<JobOrder>();

            foreach (JobOrder job in AssignedJobs)
            {
                if (job.Character == character)
                {
                    job.Character = null;

                    jobsToRemove.Add(job);
                }
            }

            foreach (JobOrder job in jobsToRemove)
            {
                AssignedJobs.Remove(job);

                Jobs.Add(job);
            }
        }

        public void CancelJob(JobOrder job)
        {
            if (job == null)
            {
                Debug.LogWarning("JobOrder not instantiated");

                return;
            }

            if (Jobs.Contains(job))
            {
                Jobs.Remove(job);
            } else if (AssignedJobs.Contains(job))
            {
                AssignedJobs.Remove(job);
            }

            job.Cancel();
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

                int distance = (int)Mathf.Sqrt(Mathf.Pow(characterGO.transform.position.x - x, 2) + Mathf.Pow(characterGO.transform.position.y - y, 2));

                int availability = character.Behaviours.Count();

                if (availability > 0)
                {
                    // Experimental - characters can only have one job assiged at a time
                    continue;
                }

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