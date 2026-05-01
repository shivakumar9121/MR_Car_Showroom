using UnityEngine;

public class CarColorChanger : MonoBehaviour
{
    public Renderer[] carParts;

    public Material blueMat;
    public Material whiteMat;
    public Material yellowMat;
    public Material greenMat;
    public Material redMat;
    public Material blackMat;

    public void SetBlue()  { ApplyPaintMaterial(blueMat); }
    public void SetWhite() { ApplyPaintMaterial(whiteMat); }
    public void SetYellow(){ ApplyPaintMaterial(yellowMat); }
    public void SetGreen() { ApplyPaintMaterial(greenMat); }
    public void SetRed()   { ApplyPaintMaterial(redMat); }
    public void SetBlack() { ApplyPaintMaterial(blackMat); }

    private void ApplyPaintMaterial(Material newMat)
    {
        if (newMat == null || carParts == null) return;

        for (int i = 0; i < carParts.Length; i++)
        {
            if (carParts[i] == null) continue;

            Material[] mats = carParts[i].materials;

            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j] == null) continue;

                string matName = mats[j].name.ToLower();

                // change only body paint materials
                if (
                    matName.Contains("color") ||
                    matName.Contains("paint") ||
                    matName.Contains("body") ||
                    matName.Contains("car_")
                )
                {
                    // avoid glass / lights / windows / tires
                    if (
                        !matName.Contains("glass") &&
                        !matName.Contains("window") &&
                        !matName.Contains("light") &&
                        !matName.Contains("indicator") &&
                        !matName.Contains("reverse") &&
                        !matName.Contains("rim") &&
                        !matName.Contains("tire") &&
                        !matName.Contains("disc") &&
                        !matName.Contains("caliper") &&
                        !matName.Contains("license")
                    )
                    {
                        mats[j] = newMat;
                    }
                }
            }

            carParts[i].materials = mats;
        }
    }
}