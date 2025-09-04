using UnityEngine;

namespace Player
{
    public class PlayerCurrency : PlayerAbilityBase
    {
        // Bleh!
        private static int money = 1000;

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
            GlobalUpdateWallet();
            Debug.Log("Player money: " + money);
        }

        #endregion

        public void AddMoney(int amount)
        {
            money += amount;
            GlobalUpdateWallet();
            Debug.Log("Added money: " + amount + ". New balance: " + money);
        }

        public bool SpendMoney(int amount)
        {
            if (money >= amount)
            {
                money -= amount;
                Debug.Log("Spent money: " + amount + ". New balance: " + money);
                GlobalUpdateWallet();

                return true;
            }

            Debug.Log("Not enough money. Current balance: " + money);
            return false;
        }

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