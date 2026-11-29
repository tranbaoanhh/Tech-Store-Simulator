using System.Text;
using TMPro;
using UnityEngine;
namespace TechStoreSimulator
{
    /// <summary>Displays validation feedback; it does not change inventory or finances.</summary>
    public class AssemblyUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text resultText;

        public void ShowResult(AssemblyValidationResult result)
        {
            if (resultText == null || result == null)
                return;

            if (result.isValid)
            {
                resultText.text = "Cau hinh hop le! Tong gia: " + result.totalPrice.ToString("N0") + " VND";
                return;
            }

            var message = new StringBuilder("Cau hinh chua hop le:");
            foreach (string error in result.errors)
                message.AppendLine().Append("- ").Append(error);

            resultText.text = message.ToString();
        }
    }
}
