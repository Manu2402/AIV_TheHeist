using UnityEngine;

namespace Player
{
    public class PlayerCurrency : PlayerAbilityBase
    {
        // SCHIFO!
        private static int money = 1000; // Imposta un valore iniziale per la valuta del giocatore       
        
        #region Override
        public override void OnInputDisabled()
        {
            isPrevented = true;
        }

        public override void OnInputEnabled()
        {
            isPrevented = false;
        }

        public override void StopAbility() { }
        #endregion

        #region Mono
        private void OnEnable()
        {
            playerController.OnTryToBuyItem += OnTryToBuyItem;
            GlobalEventManager.AddListener(GlobalEventIndex.WinLoseLevel, WinLoseLevelListener);
        }

        private void OnDisable()
        {
            playerController.OnTryToBuyItem -= OnTryToBuyItem;
            GlobalEventManager.RemoveListener(GlobalEventIndex.WinLoseLevel, WinLoseLevelListener);
        }

        private void Start()
        {
            //if (PlayerPrefs.GetInt("money") != 0)
            //{
            //    money = PlayerPrefs.GetInt("money");
            //}
            //else
            //{
            //    money = 1000;
            //}
            GlobalUpdateWallet();
            Debug.Log("Player money: " + money);
        }
        #endregion

        // Metodo per aggiungere denaro al giocatore
        public void AddMoney(int amount)
        {
            money += amount;
            GlobalUpdateWallet();
            Debug.Log("Added money: " + amount + ". New balance: " + money);
            
            //PlayerPrefs.SetInt("money", money);
        }

        // Metodo per rimuovere denaro dal giocatore
        public bool SpendMoney(int amount)
        {
            if (money >= amount)
            {
                money -= amount;
                Debug.Log("Spent money: " + amount + ". New balance: " + money);
                GlobalUpdateWallet();
                
                //PlayerPrefs.SetInt("money", money);
                
                return true;
            }
            Debug.Log("Not enough money. Current balance: " + money);
            return false;            
        }

        // Metodo per verificare se il giocatore può permettersi un certo costo
        private bool OnTryToBuyItem(int cost)
        {
            if (isPrevented) return false;
            return SpendMoney(cost);
        }

        #region PrivateMethods

        private void WinLoseLevelListener(GlobalEventArgs message)
        {
            GlobalEventArgsFactory.WinLoseLevelParser(message, out bool hasWin, out int rewards);
            AddMoney(rewards);
        }

        private void GlobalUpdateWallet()
        {
            GlobalEventManager.CastEvent(GlobalEventIndex.UpdatePlayerWallet, GlobalEventArgsFactory.UpdatePlayerWalletFactory(money));
        }
        #endregion

    }
}
