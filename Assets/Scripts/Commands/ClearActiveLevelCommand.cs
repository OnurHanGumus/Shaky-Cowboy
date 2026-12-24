using UnityEngine;

namespace Controllers
{
    public class ClearActiveLevelCommand : MonoBehaviour
    {
        public void ClearActiveLevel(Transform levelHolder)
        {
            for (int i = 0; i < levelHolder.childCount; i++)
            {
                var previous = levelHolder.GetChild(i).gameObject;
                previous.SetActive(false);
                Destroy(previous);
            }
        }
    }
}
