using UnityEngine;

[ExecuteInEditMode]
public class MapScaler : MonoBehaviour
{
    public Texture2D mapTexture;
    public Transform mapPlane;

    void Start()
    {
        if (mapTexture != null && mapPlane != null)
        {
            float aspect = (float)mapTexture.width / mapTexture.height;
            mapPlane.localScale = new Vector3(aspect * 10f, 1f, 10f);
        }
    }
}
