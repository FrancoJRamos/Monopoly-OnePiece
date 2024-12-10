using UnityEngine;

public static class FindAudioClip
{
    public static void FindSpotClip(soSpot _soSpot)
    {
        Debug.Log("Find SPot Clip called");
        switch (_soSpot.posType)
        {
            case ePosType.property:
                switch (_soSpot.propertyGroup)
                {
                    case ePropertyGroup.worldGovernment:
                        AudioManager.Instance.PlayEffect(eEffect.worldGovernment);
                        break;
                    case ePropertyGroup.shipDock:
                        AudioManager.Instance.PlayEffect(eEffect.shipDock);
                        break;
                    default:
                        //TODO: deafult property noise
                        break;
                }
                break;
            case ePosType.bribe:
                switch (_soSpot.pos)
                {
                    case ePos.MarineBribe:
                        AudioManager.Instance.PlayEffect(eEffect.navyTax);
                        break;
                    case ePos.CelstialBribe:
                        AudioManager.Instance.PlayEffect(eEffect.dragonTax);
                        break;
                }
                break;
            case ePosType.chest:
                AudioManager.Instance.PlayEffect(eEffect.chestSpace);
                break;
            case ePosType.chance:
                AudioManager.Instance.PlayEffect(eEffect.chanceSpace);
                break;
            case ePosType.free:
            case ePosType.toJail:
                switch (_soSpot.pos)
                {
                    case ePos.MaryGeoise:
                        AudioManager.Instance.PlayEffect(eEffect.goToJail);
                        break;
                    case ePos.SabaodyArchipelago:
                        AudioManager.Instance.PlayEffect(eEffect.sabaodyArchipelago);
                        break;
                    case ePos.ImpelDown_Visiting:
                        AudioManager.Instance.PlayEffect(eEffect.visitingJail);
                        break;
                }
                break;
            default:
                Debug.Log("<color=red>case not handled for: " + _soSpot.posType+ "</color>");
                break;
        }
    }
}
