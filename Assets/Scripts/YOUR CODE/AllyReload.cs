using UnityEngine;

public class AllyReload : MonoBehaviour
{
    public int ammocount = 6;
    public bool Reloading = false;
    private int Maxammo = 6;
    public float ReloadTimer = 3f;
    public AllyCounter allyCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created



    //set reloading to true so the agent reloads for 3 seconds 
    public void reload()
    {
        
        Reloading = true;

        //while reloading should flee is true so agent will run until the timer is over
        allyCounter.shouldflee = true;
        ReloadTimer -= Time.deltaTime;

        //if timer hits 0 ammo is replenished to the max reloading and flee is false and timer is set back to 3 seconds for the next time the agent reloads
        if (ReloadTimer <= 0)
        {
            
            ammocount = Maxammo;
          
            Reloading = false;
          
            allyCounter.shouldflee = false;
            ReloadTimer = 3;
        }

    }
}
