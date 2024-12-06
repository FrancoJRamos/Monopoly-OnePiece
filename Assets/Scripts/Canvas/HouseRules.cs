using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HouseRules : MonoBehaviour
{
    private enum eDropdowns { StartMoney, GoMoney, BailMoney, JailTurns}
    [NamedArray(typeof(eDropdowns))][SerializeField]private TMP_Dropdown[] dropdowns;
    private void Start()
    {
        //initialize values for each dropdown
        dropdowns = GetComponentsInChildren<TMP_Dropdown>();

        ReadHR();
    }

    private void ReadHR()   //read the index values for each dropdown 
    {
        int[] indexes = DataManager.Instance.GetHRIndex();
        for (int i = 0; i < dropdowns.Length; i++)
        {
            dropdowns[i].value = indexes[i];
        }
    }

    private void WriteToHR()
    {
        WriteHR _writeHR = new WriteHR(
            int.Parse(dropdowns[0].options[dropdowns[0].value].text),
            int.Parse(dropdowns[1].options[dropdowns[1].value].text),
            int.Parse(dropdowns[2].options[dropdowns[2].value].text),
            int.Parse(dropdowns[3].options[dropdowns[3].value].text),
            dropdowns[0].value,
            dropdowns[1].value,
            dropdowns[2].value,
            dropdowns[3].value
            );

        DataManager.Instance.UpdateFromHR(_writeHR);


        //Debug.Log("Starting Money Value: "+ dropdowns[0].options[dropdowns[0].value].text);
        //Debug.Log("Starting Money Index: "+ dropdowns[0].value);
            
    }

    public void OnCancelClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }

    public void OnAcceptClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        WriteToHR();
        Destroy(this.gameObject);
    }

    public void OnResetClicked()
    {
        foreach (var dropdown in dropdowns)
        {
            dropdown.value = 0;
        }
        
    }

    public void OnDropdownClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
    }
}
