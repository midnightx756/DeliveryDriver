using UnityEngine;

public class Trigger : MonoBehaviour
{
    [SerializeField] Color32 hasPackageColor = new Color32(1,1,1,1);
    [SerializeField] Color32 noPackageColor = new Color32(1,1,1,1);

    bool hasPackage;
    [SerializeField] float delay = 0.1f;

    SpriteRenderer spriteRenderer;

    void Start() 
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.tag == "Package" && !hasPackage)
        {
            Debug.Log("I picked up the package");
            hasPackage = true;
            Destroy(other.gameObject,delay);
            spriteRenderer.color=hasPackageColor;
        }

        if(other.tag == "Customer" && hasPackage)
        {
            Debug.Log("Package Delivered");
            hasPackage = false;
            spriteRenderer.color=noPackageColor;
        }
    }
}
