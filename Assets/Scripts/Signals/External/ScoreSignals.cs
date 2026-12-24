using Enums;
using System;
using UnityEngine.Events;

public class ScoreSignals
{
    public Func<int> onGetMoney = delegate { return 0; };
    //public Func<int> onGetGem = delegate { return 0; };
    //public Func<int> onGetScore = delegate { return 0; };

    //public UnityAction<ScoreTypeEnums, int> onScoreIncrease = delegate { };
    //public UnityAction<ScoreTypeEnums, int> onScoreDecrease = delegate { };
    //public UnityAction<int> onHighScoreChanged = delegate { };


    public UnityAction<int> onAmountChanged = delegate { };
    public UnityAction<int> onBalanceSaved = delegate { };

}
