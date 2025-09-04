using UnityEngine;
using UnityEngine.UIElements;

public class PlayerWalletHUD : VisualElement
{
    public new class UXmlFactory : UxmlFactory<PlayerWalletHUD, UxmlTraits>
    {
    }
    public new class UxmlTraits : VisualElement.UxmlTraits
    {
        UxmlIntAttributeDescription currentMoney = new UxmlIntAttributeDescription()
        {
            name = "Current_Money"
        };
       
        public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)  
        {
            base.Init(ve, bag, cc);

            (ve as PlayerWalletHUD).currentMoney = currentMoney.GetValueFromBag(bag, cc);    
        }
    }
    private VisualTreeAsset walletTemplate;
    private VisualElement walletContainer;
    private int currentMoney;
    public int CurrentMoney { get { return currentMoney; } set { currentMoney = value; SetMoneyUI(); } }

    public PlayerWalletHUD()
    {
        walletTemplate = Resources.Load<VisualTreeAsset>("Wallet");
        walletContainer = new VisualElement();
        walletContainer.name = "Wallet";
        //walletContainer.AddToClassList("wallet");
        hierarchy.Add(walletContainer);
    }

    public void SetMoneyUI() 
    {
        walletContainer.Clear();
        var wallet = walletTemplate.Instantiate();
        wallet.name = "WalletTemplate";
        SetMoney(wallet,currentMoney);
        walletContainer.Add(wallet);
    }

    private void SetMoney(VisualElement slot, int value)
    {
        slot.Q<Label>("CurrentMoney").text = value.ToString();
    }

}
