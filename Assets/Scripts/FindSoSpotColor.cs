using UnityEngine;

public static class FindSoSpotColor 
{
    public static Color GetHeaderBGColor(soSpot _soSpot)
    {
        //TODO: write switch statment to assign a color to the heder image
        //      this lets me remove the color variable from the soSPot
        Color newColor = Color.white;
        switch (_soSpot.propertyGroup)
        {
            case ePropertyGroup.none:
                newColor = new Color(LerpColor2Float(77), LerpColor2Float(53), LerpColor2Float(32), 1);
                break;
            case ePropertyGroup.navyBlue:
                newColor = new Color(LerpColor2Float(49), LerpColor2Float(33), LerpColor2Float(122), 1);
                break;
            case ePropertyGroup.babyBlue:
                newColor = new Color(LerpColor2Float(199), LerpColor2Float(226), LerpColor2Float(252), 1);
                break;
            case ePropertyGroup.pink:
                newColor = new Color(LerpColor2Float(184), LerpColor2Float(54), LerpColor2Float(128), 1);
                break;
            case ePropertyGroup.orange:
                newColor = new Color(LerpColor2Float(217), LerpColor2Float(99), LerpColor2Float(40), 1);
                break;
            case ePropertyGroup.red:
                newColor = new Color(LerpColor2Float(212), LerpColor2Float(49), LerpColor2Float(31), 1);
                break;
            case ePropertyGroup.yellow:
                newColor = new Color(LerpColor2Float(254), LerpColor2Float(244), LerpColor2Float(81), 1);
                break;
            case ePropertyGroup.green:
                newColor = new Color(LerpColor2Float(62), LerpColor2Float(132), LerpColor2Float(52), 1);
                break;
            case ePropertyGroup.blue:
                newColor = new Color(LerpColor2Float(22), LerpColor2Float(63), LerpColor2Float(158), 1);
                break;
            case ePropertyGroup.worldGovernment:
                newColor = new Color(LerpColor2Float(60), LerpColor2Float(60), LerpColor2Float(60), 1);
                break;
            case ePropertyGroup.shipDock:
                newColor = new Color(LerpColor2Float(115), LerpColor2Float(74), LerpColor2Float(31), 1);
                break;
            default:
                newColor = new Color(LerpColor2Float(212), LerpColor2Float(49), LerpColor2Float(31), 1);
                break;
        }

        return newColor;
    }

    public static Color GetHeaderTextColor(soSpot _soSpot)
    {
        //TODO: write switch statment to assign a color to the heder image
        //      this lets me remove the color variable from the soSPot
        Color newColor = Color.white;
        switch (_soSpot.propertyGroup)
        {
            case ePropertyGroup.none:
                newColor = Color.white;
                break;
            case ePropertyGroup.navyBlue:
                newColor = Color.white;
                break;
            case ePropertyGroup.babyBlue:
                newColor = Color.black;
                break;
            case ePropertyGroup.pink:
                newColor = Color.white;
                break;
            case ePropertyGroup.orange:
                newColor = Color.black;
                break;
            case ePropertyGroup.red:
                newColor = Color.white;
                break;
            case ePropertyGroup.yellow:
                newColor = Color.black;
                break;
            case ePropertyGroup.green:
                newColor = Color.white;
                break;
            case ePropertyGroup.blue:
                newColor = Color.white;
                break;
            case ePropertyGroup.worldGovernment:
                newColor = Color.white;
                break;
            case ePropertyGroup.shipDock:
                newColor = Color.white;
                break;
            default:
                newColor = Color.white;
                break;
        }

        return newColor;
    }

    private static float LerpColor2Float(int n)
    {
        return Mathf.InverseLerp(0, 255, n);
    }
}
