using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Events;

class UpgradeButtonInternalSignals
{
    public UnityAction<int> onButtonClicked = delegate { };
    public UnityAction<bool, bool> onAffordabilityChanged = delegate { };
    public UnityAction onUnaffordableClicked = delegate { };
    public UnityAction onUpgradeSucceeded = delegate { };
}