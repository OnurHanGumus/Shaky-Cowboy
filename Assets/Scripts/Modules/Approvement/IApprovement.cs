using UnityEngine.Events;

interface IApprovement
{
    void SetApprovementCondition(int price, UnityAction action);
}
