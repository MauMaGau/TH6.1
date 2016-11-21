namespace Mars.World
{
    using Mars.Character;
    using UnityEngine;
    using System.Collections;
    using Item.Wearable;
    public class Startup : MonoBehaviour
    {

        void Start()
        {
            StartCoroutine(LateStart());
        }

        IEnumerator LateStart()
        {
            yield return new WaitForSeconds(0.5f);

            GameObject characterPrefab = Resources.Load("Prefabs/Character/Character") as GameObject;

            GameObject characterGO = GameObject.Instantiate(characterPrefab, new Vector3(74, 75), Quaternion.identity) as GameObject;

            Character character = characterGO.GetComponent<Character>();

            Airtank airtank = new Airtank();

            airtank.Doff(76, 76);

            character.LowAir();
        }
    }

}