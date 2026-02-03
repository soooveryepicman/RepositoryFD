using UnityEngine;

public class mmanager : MonoBehaviour
{
    public GameObject monster;
    public ingamehaloscript hs;
    private void Update()
    {
          if (hs.pickedup)
        {
            RenderSettings.fogColor = Color.HSVToRGB(100, 13, 100);
            monster.SetActive(true);
        }
        else if(!hs.pickedup)
        {
            RenderSettings.fogColor = Color.black;
            monster.SetActive(false);
        }
    }
}
