using UnityEngine;

public class AllyReloadBehaviour1 : MonoBehaviour
{
    public int ammocount = 6;
    public bool Reloading = false;
    private int Maxammo = 6;
    public float ReloadTimer = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


    }

    public void reload()
    {
        Reloading = true;
        ReloadTimer -= Time.deltaTime;
        if (ReloadTimer <= 0)
        {
            ammocount = Maxammo;
            Debug.Log("reloaded");
            Reloading = false;
            Debug.Log("reload behaviour" + Reloading);
        }

    }
}
