using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    // decorator
    [SerializeField] // pentru a da referinte din Unity
    GameObject platformPrefab;

    Vector3 waterPos1 = new(48,25,5);
    Vector3 waterPos2 = new(53,25,5);

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Spawn(platformPrefab,2,5,waterPos1,waterPos2));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Spawn(
        GameObject obj, 
        float delayMin,
        float delayMax, 
        Vector3 pos1,
        Vector3? pos2 = null // parametru optional, default null
    ) {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(delayMin, delayMax)
            );

            var pos = pos2 == null ? 
                pos1 
                : (Random.Range(0,2) == 0 ? pos1 : pos2);

            Instantiate(obj, (Vector3)pos, Quaternion.identity);
        }
    }
}
