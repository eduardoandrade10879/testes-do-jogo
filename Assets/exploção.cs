using Unity.Mathematics;
using UnityEngine;

public class exploção : MonoBehaviour
{
    [SerializeField] private GameObject explosão;
    [SerializeField] private Transform centroCasa;
    [SerializeField] Vector3 halfExtents;
    [SerializeField] private LayerMask layerBarril;
    private void OnCollisionEnter(Collision collision)
    {
        explosão.SetActive(true);
        explosão.transform.parent = null;

       Collider barris = Physics.OverlapBox(centroCasa.position, halfExtents,Quaternion.indentity, layerBarril);

        Destroy(explosão, 10f);
        Destroy(this.gameObject, 0.05f);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
